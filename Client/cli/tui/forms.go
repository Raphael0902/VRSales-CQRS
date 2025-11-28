package tui

import (
	"encoding/json"
	"fmt"
	"net/mail"
	"os"
	"path/filepath"
	"regexp"
	"strings"
	tea "github.com/charmbracelet/bubbletea"
	"github.com/spf13/cobra"
	"github.com/spf13/pflag"
	"github.com/charmbracelet/bubbles/textinput"
	"github.com/charmbracelet/lipgloss"
)

// --- (Struct AppSettings remains the same) ---
type AppSettings struct {
	ConnectionStrings struct {
		DefaultConnection string `json:"DefaultConnection"`
	} `json:"ConnectionStrings"`
	JwtSettings struct {
		Issuer   string `json:"Issuer"`
		Audience string `json:"Audience"`
		Secret   string `json:"Secret"`
	} `json:"JwtSettings"`
	Logging struct {
		LogLevel struct {
			Default           string `json:"Default"`
			MicrosoftAspNetCore string `json:"Microsoft.AspNetCore"`
		} `json:"LogLevel"`
	} `json:"Logging"`
	AllowedHosts string `json:"AllowedHosts"`
}
// --- New: Validation Logic ---
type Validator func(string) error

var validators = map[string]Validator{
	"required": func(val string) error {
		if val == "" {
			return fmt.Errorf("this field is required")
		}
		return nil
	},
	"email": func(val string) error {
		if val == "" { return nil } // 'required' validator handles empty
		_, err := mail.ParseAddress(val)
		if err != nil {
			return fmt.Errorf("invalid email format")
		}
		return nil
	},
}


// --- Form Field Interface ---
type FormField interface {
	Focus() tea.Cmd
	Blur()
	Update(tea.Msg) (FormField, tea.Cmd)
	View() string
	GetValue() string
	GetFlag() string
	IsFocused() bool
	Validate() error
	SetError(err error)
}

// --- Text Input Field (with validation) ---
type TextInputField struct {
	input      textinput.Model
	title      string
	flag       string
	validators []Validator
	err        error
}

func NewTextInput(title, placeholder, flag string) *TextInputField {
	ti := textinput.New()
	ti.Placeholder = placeholder
	ti.Focus()
	return &TextInputField{input: ti, title: title, flag: flag}
}

func (f *TextInputField) Focus() tea.Cmd { return f.input.Focus() }
func (f *TextInputField) Blur()          { f.input.Blur() }
func (f *TextInputField) GetValue() string { return f.input.Value() }
func (f *TextInputField) GetFlag() string  { return f.flag }
func (f *TextInputField) IsFocused() bool  { return f.input.Focused() }
func (f *TextInputField) SetError(err error) { f.err = err }

func (f *TextInputField) Validate() error {
	for _, v := range f.validators {
		if err := v(f.GetValue()); err != nil {
			return err
		}
	}
	return nil
}

func (f *TextInputField) View() string {
	var b strings.Builder
	b.WriteString(f.title)
	if f.IsFocused() {
		f.input.PromptStyle = lipgloss.NewStyle().Foreground(lipgloss.Color("205"))
	} else {
		f.input.PromptStyle = lipgloss.NewStyle()
	}

	if f.err != nil {
		f.input.TextStyle = lipgloss.NewStyle().Foreground(lipgloss.Color("9")) // Red text for error
		b.WriteString("\n" + f.input.View())
		b.WriteString("\n" + lipgloss.NewStyle().Foreground(lipgloss.Color("9")).Render(f.err.Error()))
	} else {
		f.input.TextStyle = lipgloss.NewStyle()
		b.WriteString("\n" + f.input.View())
	}
	return b.String()
}

func (f *TextInputField) Update(msg tea.Msg) (FormField, tea.Cmd) {
	var cmd tea.Cmd
	f.input, cmd = f.input.Update(msg)
	f.err = f.Validate() // Validate on every update
	return f, cmd
}

// --- (PasswordField remains the same, inherits validation) ---
type PasswordField struct {
	TextInputField
}

func NewPasswordField(title, flag string) *PasswordField {
	ti := textinput.New()
	ti.Placeholder = "********"
	ti.EchoMode = textinput.EchoPassword
	ti.Focus()
	return &PasswordField{TextInputField{input: ti, title: title, flag: flag}}
}
// --- (BooleanField remains mostly the same) ---
type BooleanField struct {
	title   string
	flag    string
	value   bool
	focused bool
	err     error // Not used yet, but for interface conformity
}

func NewBooleanField(title, flag string, defaultValue bool) *BooleanField {
	return &BooleanField{title: title, flag: flag, value: defaultValue}
}
func (f *BooleanField) Focus() tea.Cmd       { f.focused = true; return nil }
func (f *BooleanField) Blur()                { f.focused = false }
func (f *BooleanField) GetValue() string       { return fmt.Sprintf("%t", f.value) }
func (f *BooleanField) GetFlag() string        { return f.flag }
func (f *BooleanField) IsFocused() bool      { return f.focused }
func (f *BooleanField) Validate() error      { return nil } // Booleans are always valid
func (f *BooleanField) SetError(err error)   { f.err = err }
func (f *BooleanField) View() string {
	check := "[ ]"
	if f.value {
		check = "[X]"
	}
	view := fmt.Sprintf("%s (%s)\n%s", f.title, f.flag, check)
	if f.focused {
		return lipgloss.NewStyle().Foreground(lipgloss.Color("205")).Render(view)
	}
	return view
}
func (f *BooleanField) Update(msg tea.Msg) (FormField, tea.Cmd) {
	if msg, ok := msg.(tea.KeyMsg); ok {
		if msg.String() == " " || msg.String() == "enter" {
			f.value = !f.value
		}
	}
	return f, nil
}


// --- (formModel now handles validation on submit) ---
type formState int
const (
	fillingOut formState = iota
	confirming
)

type formModel struct {
	state      formState
	needsConfirm bool
	fields    []FormField
	focusIndex int
	submitted  bool
	Command    string
	Args       []string
	OnSubmit   func(m formModel) tea.Msg
}

func (m formModel) Update(msg tea.Msg) (tea.Model, tea.Cmd) {
	if msg, ok := msg.(tea.KeyMsg); ok && msg.String() == "enter" {
		// Don't submit if the current field is invalid
		if m.fields[m.focusIndex].Validate() != nil {
			return m, nil
		}

		// Check all fields before submitting
		allValid := true
		for _, field := range m.fields {
			if err := field.Validate(); err != nil {
				allValid = false
				field.SetError(err) // Ensure error is visible
			}
		}
		if !allValid {
			return m, nil
		}

		// If valid, proceed with submission logic...
		m.submitted = true
		// (rest of the submission logic...)
		positionalArgs, flagArgs := []string{}, []string{}
		for _, field := range m.fields {
			val, flag := field.GetValue(), field.GetFlag()
			if val == "" && flag != "" { continue }
			if b, ok := field.(*BooleanField); ok && !b.value { continue }
			if flag == "" { positionalArgs = append(positionalArgs, val) } else { flagArgs = append(flagArgs, flag, val) }
		}
		m.Args = append(positionalArgs, flagArgs...)

		if m.needsConfirm {
			m.state = confirming
			return m, nil
		}
		if m.OnSubmit != nil {
			return m, func() tea.Msg { return m.OnSubmit(m) }
		}
		return m, nil
	}
	// ... (rest of update logic is the same)
	if m.state == confirming {
		if msg, ok := msg.(tea.KeyMsg); ok {
			switch strings.ToLower(msg.String()) {
			case "y", "s":
				m.submitted = true
				if m.OnSubmit != nil {
					return m, func() tea.Msg { return m.OnSubmit(m) }
				}
				return m, nil
			case "n":
				m.state = fillingOut
				return m, nil
			}
		}
		return m, nil
	}

	if msg, ok := msg.(tea.KeyMsg); ok {
		switch msg.String() {
		case "tab", "shift+tab":
			if len(m.fields) > 0 {
				m.fields[m.focusIndex].Blur()
				if msg.String() == "tab" {
					m.focusIndex = (m.focusIndex + 1) % len(m.fields)
				} else {
					m.focusIndex--
					if m.focusIndex < 0 {
						m.focusIndex = len(m.fields) - 1
					}
				}
				cmd := m.fields[m.focusIndex].Focus()
				return m, cmd
			}
		}
	}

	var cmd tea.Cmd
	if len(m.fields) > 0 {
		focusedField, updateCmd := m.fields[m.focusIndex].Update(msg)
		m.fields[m.focusIndex] = focusedField
		cmd = updateCmd
	}

	return m, cmd
}
// --- (newFormFromCommand now reads validation annotations) ---
func newFormFromCommand(cmd *cobra.Command) formModel {
	fields := []FormField{}
	posArgs := parsePositionalArgs(cmd.Use)
	for _, argName := range posArgs {
		fields = append(fields, NewTextInput(fmt.Sprintf("%s (Required Argument)", strings.Title(argName)), "", ""))
	}

	cmd.Flags().VisitAll(func(flag *pflag.Flag) {
		if flag.Name == "api-url" { return }
		title := flag.Usage
		if flag.Shorthand != "" { title = fmt.Sprintf("%s (-%s)", title, flag.Shorthand) }

		var field FormField
		switch flag.Value.Type() {
		case "string":
			if flag.Name == "password" {
				field = NewPasswordField(title, "--"+flag.Name)
			} else {
				field = NewTextInput(title, flag.DefValue, "--"+flag.Name)
			}
		case "bool":
			defaultValue := flag.DefValue == "true"
			field = NewBooleanField(title, "--"+flag.Name, defaultValue)
		default:
			return // Skip unsupported flag types
		}

		// Attach validators from annotations
		if rules, ok := flag.Annotations["validation"]; ok {
			if tf, ok := field.(*TextInputField); ok {
				for _, rule := range rules {
					if v, ok := validators[rule]; ok {
						tf.validators = append(tf.validators, v)
					}
				}
			}
		}
		fields = append(fields, field)
	})

	return formModel{
		Command: cmd.CommandPath(),
		fields:  fields,
	}
}
// --- (Init, View, IsSubmitted, arg parsing, custom forms remain the same) ---
func (m formModel) Init() tea.Cmd {
	if len(m.fields) > 0 {
		return m.fields[0].Focus()
	}
	return nil
}
func (m formModel) View() string {
	var b strings.Builder
	if m.state == confirming {
		b.WriteString(fmt.Sprintf("Are you sure you want to execute '%s'? (y/n)", m.Command))
	} else {
		for _, field := range m.fields {
			b.WriteString(field.View() + "\n\n")
		}
		b.WriteString(lipgloss.NewStyle().Foreground(lipgloss.Color("205")).Render("[ Submit ] (Press Enter on a text field)"))
	}
	return lipgloss.NewStyle().Padding(1, 2).Render(b.String())
}

func (m formModel) IsSubmitted() bool {
	return m.submitted
}
var argRegex = regexp.MustCompile(`[\[<](.+?)[\]>]`)

func parsePositionalArgs(use string) []string {
	parts := strings.Split(use, " ")
	args := []string{}
	for _, part := range parts {
		matches := argRegex.FindStringSubmatch(part)
		if len(matches) > 1 {
			argName := strings.Trim(matches[1], ". ")
			args = append(args, argName)
		}
	}
	return args
}
func newAppConfigGenerateForm(cfg Config) formModel {
	return formModel{
		Command: "storia-cli app-config generate",
		fields: []FormField{
			NewTextInput("Database Connection String", "Host=localhost;...", ""),
			NewTextInput("JWT Issuer", "StorIA-LITE", ""),
			NewTextInput("JWT Audience", "StorIA-LITE-Users", ""),
			NewPasswordField("JWT Secret", ""),
		},
		OnSubmit: func(m formModel) tea.Msg {
			settings := AppSettings{ AllowedHosts: "*" }
			settings.ConnectionStrings.DefaultConnection = m.fields[0].GetValue()
			settings.JwtSettings.Issuer = m.fields[1].GetValue()
			settings.JwtSettings.Audience = m.fields[2].GetValue()
			settings.JwtSettings.Secret = m.fields[3].GetValue()
			settings.Logging.LogLevel.Default = "Information"
			settings.Logging.LogLevel.MicrosoftAspNetCore = "Warning"

			outputPath := filepath.Join("src", "API", "appsettings.json")
			outputDir := filepath.Dir(outputPath)
			if err := os.MkdirAll(outputDir, os.ModePerm); err != nil {
				return commandOutputMsg{stderr: fmt.Sprintf("Failed to create directory: %v", err)}
			}
			settingsJSON, err := json.MarshalIndent(settings, "", "  ")
			if err != nil {
				return commandOutputMsg{stderr: fmt.Sprintf("Failed to serialize settings: %v", err)}
			}
			if err := os.WriteFile(outputPath, settingsJSON, 0644); err != nil {
				return commandOutputMsg{stderr: fmt.Sprintf("Failed to write file: %v", err)}
			}

			return commandOutputMsg{stdout: fmt.Sprintf("Success! appsettings.json generated at %s", outputPath)}
		},
	}
}

func newSettingsForm(cfg Config) formModel {
	return formModel{
		Command: "Settings",
		fields: []FormField{
			NewTextInput("API Base URL", cfg.APIBaseURL, "--api-url"),
		},
		OnSubmit: func(m formModel) tea.Msg {
			newURL := m.fields[0].GetValue()
			newCfg := Config{APIBaseURL: newURL}
			if err := saveConfig(newCfg); err != nil {
				return commandOutputMsg{stderr: fmt.Sprintf("Failed to save config: %v", err)}
			}
			return commandOutputMsg{stdout: fmt.Sprintf("Settings saved successfully. API URL is now: %s", newURL)}
		},
	}
}

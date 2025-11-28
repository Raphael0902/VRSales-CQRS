package tui

import (
	"bytes"
	"fmt"
	"io"
	"os"
	"storia-cli/cmd"
	"strings"

	"github.com/charmbracelet/bubbles/list"
	"github.com/charmbracelet/bubbles/spinner"
	"github.com/charmbracelet/bubbles/viewport"
	tea "github.com/charmbracelet/bubbletea"
	"github.com/charmbracelet/lipgloss"
	"github.com/spf13/cobra"
)

// ... (Styles, Msgs, viewState, model struct remain the same)
// Styles
var (
	titleStyle = lipgloss.NewStyle().
			Foreground(lipgloss.Color("#FFFDF5")).
			Background(lipgloss.Color("#25A065")).
			Padding(0, 1)

	helpStyle = lipgloss.NewStyle().Foreground(lipgloss.Color("240"))
)

// Msgs
type commandOutputMsg struct{ stdout, stderr string; failed bool } // Added failed status
type commandsLoadedMsg struct{ items []list.Item }

// Represents the state of the TUI
type viewState int

const (
	loading viewState = iota
	viewingMenu
	viewingForm
	viewingOutput
	viewingError // New state for errors
)
type model struct {
	state          viewState
	config         Config
	lists          []list.Model
	activeList     int
	viewport       viewport.Model
	spinner        spinner.Model
	form           formModel
	executing      bool
	terminalWidth  int
	terminalHeight int
	lastError      string
}

func initialModel() model {
	cfg, err := loadConfig()
	if err != nil {
		fmt.Printf("Warning: could not load config: %v\n", err)
	}
	return model{
		state:      loading,
		config:     cfg,
		lists:      []list.Model{newList("StorIA-LITE TUI")},
		activeList: 0,
		viewport:   newViewport(),
		spinner:    newSpinner(),
	}
}

// ... (newList, newViewport, newSpinner remain the same)
func newList(title string) list.Model {
	l := list.New(nil, itemDelegate{}, 0, 0)
	l.Title = title
	l.SetShowHelp(false)
	l.SetShowStatusBar(false)
	l.SetFilteringEnabled(false)
	return l
}

func newViewport() viewport.Model {
	vp := viewport.New(0, 0)
	vp.Style = lipgloss.NewStyle().Padding(1, 2)
	return vp
}

func newSpinner() spinner.Model {
	s := spinner.New()
	s.Spinner = spinner.Dot
	s.Style = lipgloss.NewStyle().Foreground(lipgloss.Color("205"))
	return s
}
func (m model) Init() tea.Cmd {
	return tea.Batch(loadCommandsCmd(cmd.GetRootCmd()), m.spinner.Tick)
}

func (m model) Update(msg tea.Msg) (tea.Model, tea.Cmd) {
	var cmds []tea.Cmd
	var cmd tea.Cmd

	if m.state == viewingForm {
		updatedFormModel, formCmd := m.form.Update(msg)
		m.form = updatedFormModel.(formModel)
		if m.form.IsSubmitted() {
			if m.form.OnSubmit != nil {
				return m, func() tea.Msg { return m.form.OnSubmit(m.form) }
			}
			m.state = viewingOutput
			m.executing = true
			commandParts := strings.Split(m.form.Command, " ")[1:]
			finalArgs := append(m.form.Args, "--api-url", m.config.APIBaseURL)
			return m, tea.Batch(m.spinner.Tick, executeCommand(commandParts, finalArgs...))
		}
		return m, formCmd
	}


	switch msg := msg.(type) {
	case tea.WindowSizeMsg:
		m.terminalWidth = msg.Width
		m.terminalHeight = msg.Height
		for i := range m.lists {
			m.lists[i].SetSize(msg.Width, msg.Height-10)
		}
		m.viewport.Width = msg.Width
		m.viewport.Height = msg.Height - 5
		return m, nil

	case commandsLoadedMsg:
		m.state = viewingMenu
		items := msg.items
		if m.activeList == 0 {
			settingsItem := item{staticTitle: "Settings", staticDesc: "Configure the CLI settings"}
			items = append([]list.Item{settingsItem}, items...)
		}
		m.lists[m.activeList].SetItems(items)
		return m, nil

	case tea.KeyMsg:
		if msg.String() == "q" || msg.String() == "esc" {
			if m.state == viewingOutput || m.state == viewingForm || m.state == viewingError {
				m.state = viewingMenu
				m.viewport.SetContent("")
				m.lastError = ""
				return m, nil
			}
			if m.activeList > 0 {
				m.activeList--
				m.lists = m.lists[:len(m.lists)-1]
				return m, nil
			}
		}
		if msg.String() == "ctrl+c" {
			return m, tea.Quit
		}

		if m.state == viewingMenu {
			if keypress := msg.String(); keypress == "enter" {
				if len(m.lists[m.activeList].Items()) > 0 {
					selectedItem := m.lists[m.activeList].SelectedItem().(item)

					// Handle special, non-command items
					if selectedItem.staticTitle == "Settings" {
						m.state = viewingForm
						m.form = newSettingsForm(m.config)
						return m, m.form.Init()
					}

					selectedCmd := selectedItem.cmd

					// Handle special custom forms
					if selectedCmd.CommandPath() == "storia-cli app-config generate" {
						m.state = viewingForm
						m.form = newAppConfigGenerateForm(m.config)
						return m, m.form.Init()
					}

					if selectedCmd.HasSubCommands() {
						m.activeList++
						newList := newList(selectedCmd.Use)
						m.lists = append(m.lists, newList)
						return m, loadCommandsCmd(selectedCmd)
					}

					// If command has flags OR positional args, generate a form
					hasPositionalArgs := len(parsePositionalArgs(selectedCmd.Use)) > 0
					if selectedCmd.HasFlags() || hasPositionalArgs {
						m.state = viewingForm
						m.form = newFormFromCommand(selectedCmd)
						return m, m.form.Init()
					}

					// Otherwise, execute directly
					m.state = viewingOutput
					m.executing = true
					commandParts := strings.Split(selectedCmd.CommandPath(), " ")[1:]
					finalArgs := append([]string{}, "--api-url", m.config.APIBaseURL)
					return m, tea.Batch(m.spinner.Tick, executeCommand(commandParts, finalArgs...))
				}
			}
		}

	case commandOutputMsg:
		m.executing = false
		if msg.failed {
			m.state = viewingError
			m.lastError = msg.stderr
		} else {
			m.state = viewingOutput // Ensure correct state
			header := "Command Output"
			if m.form.Command != "" {
				header = fmt.Sprintf("Output of '%s'", m.form.Command)
				if m.form.Command == "Settings" {
					newCfg, _ := loadConfig()
					m.config = newCfg
					m.state = viewingMenu
				}
				m.form.Command = ""
			} else if len(m.lists[m.activeList].Items()) > 0 {
				selectedItem := m.lists[m.activeList].SelectedItem().(item)
				header = fmt.Sprintf("Output of '%s'", selectedItem.cmd.CommandPath())
			}
			m.viewport.SetContent(header + "\n\n" + msg.stdout)
		}
		return m, nil

	case spinner.TickMsg:
		m.spinner, cmd = m.spinner.Update(msg)
		return m, cmd
	}

	if m.state == loading {
		m.spinner, cmd = m.spinner.Update(msg)
		return m, cmd
	}
	if m.state == viewingMenu {
		m.lists[m.activeList], cmd = m.lists[m.activeList].Update(msg)
	} else if m.state == viewingOutput && !m.executing {
		m.viewport, cmd = m.viewport.Update(msg)
	}
	cmds = append(cmds, cmd)
	return m, tea.Batch(cmds...)
}

func (m model) View() string {
	var s strings.Builder
	headerText := "StorIA-LITE Command Center"
	if m.activeList > 0 && len(m.lists) > m.activeList {
		headerText = m.lists[m.activeList].Title
	}
	header := lipgloss.PlaceHorizontal(m.terminalWidth, lipgloss.Center, titleStyle.Render(headerText))
	s.WriteString(header + "\n\n")

	if m.state == loading {
		content := fmt.Sprintf("%s Loading commands...", m.spinner.View())
		s.WriteString(lipgloss.Place(m.terminalWidth, m.terminalHeight-5, lipgloss.Center, lipgloss.Center, content))
	} else if m.executing {
		content := fmt.Sprintf("%s Executing command...", m.spinner.View())
		s.WriteString(lipgloss.Place(m.terminalWidth, m.terminalHeight-5, lipgloss.Center, lipgloss.Center, content))
	} else {
		switch m.state {
		case viewingError:
			errorTitle := lipgloss.NewStyle().Foreground(lipgloss.Color("9")).Bold(true).Render("OPERATION FAILED")
			errorBody := lipgloss.NewStyle().Width(m.terminalWidth - 4).Padding(1, 2).Render(m.lastError)
			s.WriteString(errorTitle + "\n" + errorBody)
		case viewingForm:
			s.WriteString(m.form.View())
		case viewingOutput:
			s.WriteString(m.viewport.View())
		default:
			s.WriteString(m.lists[m.activeList].View())
		}
	}

	help := helpStyle.Render("Use ↑/↓, Tab, Enter, q/esc, ctrl+c")
	footer := lipgloss.PlaceHorizontal(m.terminalWidth, lipgloss.Center, help)
	s.WriteString("\n\n" + footer)

	return s.String()
}
// ... (item struct and other functions remain the same)
type item struct {
	cmd         *cobra.Command
	staticTitle string
	staticDesc  string
}

func (i item) Title() string {
	if i.cmd != nil {
		return i.cmd.Name()
	}
	return i.staticTitle
}
func (i item) Description() string {
	if i.cmd != nil {
		return i.cmd.Short
	}
	return i.staticDesc
}
func (i item) FilterValue() string { return i.Title() }


func loadCommandsCmd(parentCmd *cobra.Command) tea.Cmd {
	return func() tea.Msg {
		commands := parentCmd.Commands()
		items := make([]list.Item, 0, len(commands))
		for _, command := range commands {
			if !command.Hidden {
				items = append(items, item{cmd: command})
			}
		}
		return commandsLoadedMsg{items: items}
	}
}

func executeCommand(commandParts []string, args ...string) tea.Cmd {
	return func() tea.Msg {
		fullCommand := append(commandParts, args...)

		oldOut := os.Stdout
		rOut, wOut, _ := os.Pipe()
		os.Stdout = wOut

		oldErr := os.Stderr
		rErr, wErr, _ := os.Pipe()
		os.Stderr = wErr

		rootCmd := cmd.GetRootCmd()
		rootCmd.SetArgs(fullCommand)
		_, err := rootCmd.ExecuteC()

		wOut.Close()
		os.Stdout = oldOut
		var outBuf bytes.Buffer
		io.Copy(&outBuf, rOut)

		wErr.Close()
		os.Stderr = oldErr
		var errBuf bytes.Buffer
		io.Copy(&errBuf, rErr)

		if err != nil {
			errBuf.WriteString(err.Error() + "\n")
		}

		return commandOutputMsg{
			stdout: outBuf.String(),
			stderr: errBuf.String(),
			failed: err != nil || errBuf.Len() > 0,
		}
	}
}

func Start() {
	if _, err := tea.NewProgram(initialModel(), tea.WithAltScreen()).Run(); err != nil {
		fmt.Println("Error running program:", err)
	}
}

type itemDelegate struct{}

func (d itemDelegate) Height() int                             { return 2 }
func (d itemDelegate) Spacing() int                            { return 1 }
func (d itemDelegate) Update(msg tea.Msg, m *list.Model) tea.Cmd { return nil }
func (d itemDelegate) Render(w io.Writer, m list.Model, index int, listItem list.Item) {
	i, ok := listItem.(item)
	if !ok {
		return
	}

	titleStr := i.Title()
	descStr := i.Description()

	title := lipgloss.NewStyle().Foreground(lipgloss.Color("252")).Padding(0, 0, 0, 2)
	desc := lipgloss.NewStyle().Foreground(lipgloss.Color("245")).Padding(0, 0, 0, 2)

	if index == m.Index() {
		title = lipgloss.NewStyle().Foreground(lipgloss.Color("#25A065")).BorderLeft(true).BorderForeground(lipgloss.Color("#25A065")).Padding(0, 0, 0, 1).SetString(titleStr)
		desc = desc.Foreground(lipgloss.Color("250"))
	}

	fmt.Fprint(w, title.Render()+"\n"+desc.Render(descStr))
}

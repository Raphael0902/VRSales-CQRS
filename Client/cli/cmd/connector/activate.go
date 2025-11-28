package connector

import (
	"bufio"
	"fmt"
	"os"
	"storia-cli/internal/client"
	"strings"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var pluginActivateCmd = &cobra.Command{
	Use:   "activate [pluginId]",
	Short: "Activates a specific plugin by its ID.",
	Long:  `Fetches the plugin's required permissions, prompts the user for confirmation, and then activates the plugin.`,
	Args:  cobra.ExactArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		pluginId := args[0]

		apiBaseURL, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("http://localhost:5000").
			Show("Enter the API base URL")
		if err != nil {
			return fmt.Errorf("failed to get API base URL: %w", err)
		}

		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		// Fetch permissions first
		spinner, _ := pterm.DefaultSpinner.Start(fmt.Sprintf("Fetching permissions for plugin %s...", pluginId))
		permissions, err := c.GetPluginPermissions(pluginId)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to get plugin permissions: %v", err))
			return nil
		}
		spinner.Success(fmt.Sprintf("Fetched permissions for %s.", pluginId))

		// Display permissions and ask for confirmation
		pterm.DefaultSection.Println("Plugin Permission Request")
		pterm.Warning.Printf("The plugin '%s' requests the following permissions:\n", pluginId)

		if len(permissions.Commands) > 0 {
			pterm.DefaultBulletList.WithItems(
				toPtermBulletListItems(permissions.Commands),
			).Render()
		}
		if len(permissions.Queries) > 0 {
			pterm.DefaultHeader.Println("Allowed Queries:")
			pterm.DefaultBulletList.WithItems(
				toPtermBulletListItems(permissions.Queries),
			).Render()
		}
		if len(permissions.Egress) > 0 {
			pterm.DefaultHeader.Println("Network Access (Egress):")
			pterm.DefaultBulletList.WithItems(
				toPtermBulletListItems(permissions.Egress),
			).Render()
		}

		fmt.Print(pterm.LightYellow("Do you approve these permissions and want to activate the plugin? [y/N]: "))
		reader := bufio.NewReader(os.Stdin)
		response, _ := reader.ReadString('\n')
		if strings.TrimSpace(strings.ToLower(response)) != "y" {
			pterm.Info.Println("Activation cancelled by user.")
			return nil
		}

		// Proceed with activation
		spinner, _ = pterm.DefaultSpinner.Start(fmt.Sprintf("Activating plugin %s...", pluginId))
		err = c.ActivatePlugin(pluginId)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to activate plugin: %v", err))
			return nil
		}
		spinner.Success("Successfully activated plugin.")

		return nil
	},
}

func toPtermBulletListItems(items []string) []pterm.BulletListItem {
	var ptermItems []pterm.BulletListItem
	for _, item := range items {
		ptermItems = append(ptermItems, pterm.BulletListItem{Level: 0, Text: item})
	}
	return ptermItems
}


func init() {
	// Renaming ConnectorCmd to PluginCmd will be handled in a separate step if needed.
	// For now, we add the command to the existing command group.
	ConnectorCmd.AddCommand(pluginActivateCmd)
}

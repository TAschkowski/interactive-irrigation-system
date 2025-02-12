using Desktop_App.GUI.SettingControls;
using Desktop_App.Storage;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Desktop_App.GUI
{
    public partial class SettingsScreen : Form
    {
        /// <summary>
        /// An EventHandler to pass all confirmed settings' changes.
        /// </summary>
        public event EventHandler<SettingsArgs> SettingsChanged;

        public SettingsScreen() { InitializeComponent(); }

        #region Buttons' Click Events

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            // Preparing list of changes
            Dictionary<SettingsKeys, object> changes =
                new Dictionary<SettingsKeys, object>();

            try
            {
                // Getting new IPAddress
                Uri newUri = this.GetNewUri();
                if (!newUri.Equals(Connector._httpClient.BaseAddress))
                    changes.Add(SettingsKeys.ControllerAddress, newUri);
                
                // Getting new AutoCare statement
                bool isAutoCaring = this.GetAutoCareState();
                if (isAutoCaring != Connector.IsAutoCaring)
                    changes.Add(SettingsKeys.AutoCareMode, isAutoCaring);
            }
            catch (FormatException fe)
            {
                MessageBox.Show("Error:" + fe.Message);
                return;
            }

            // Summarizing all made changes
            SettingsArgs args = new SettingsArgs();
            foreach (SettingsKeys key in changes.Keys)
                args.Changes.Add(key, changes[key]);

            // Triggering the application's event
            // to pass the changes to the MainScreen
            this.SettingsChanged?.Invoke(this, args);

            this.Close();
        }
        private void DiscardButton_Click(object sender, EventArgs e)
        {
            // Source to this dialog window:
            // https://stackoverflow.com/a/14160150/23515071
            // Asking user to confirm reset
            DialogResult resetConfirm =
                MessageBox.Show(
                    "Are you sure you want to discard all changes?\n" +
                    "This action cannot be undone.",
                    "Confirm reset",
                    MessageBoxButtons.YesNo);
            // If refused, do nothing
            if (resetConfirm == DialogResult.No)
                return;

            // Remove all controls otherwise
            TableLayoutPanel controlsPanel = this.ControlsTable;
            controlsPanel.Controls.Clear();
            // and add new ones (◐‿◑)
            this.SetConnectionControl();
            this.SetAutoCareControl();
        }

        #endregion
        #region Input Access Methods

        private Uri GetNewUri()
        {
            // Accessing connection's control
            ConnectionControl connectionControl =
                this.ControlsTable.Controls.Find("ConnectionControl", false)[0]
                as ConnectionControl;

            // and getting it's input data
            string newAddress = connectionControl.GetAddressInput();

            return new Uri(newAddress);
        }
        private bool GetAutoCareState()
        {
            // Accessing auto-care control
            AutoCareControl autoCareControl =
                this.ControlsTable.Controls.Find("AutoCareControl", false)[0]
                as AutoCareControl;

            // and getting it's input data
            return autoCareControl.IsAutoCareChecked();
        }

        #endregion
        #region Reset Methods

        /// <summary>
        /// Adds a connection control to change controller's base address (IP).
        /// </summary>
        private void SetConnectionControl()
        {
            ConnectionControl connectionControl = new ConnectionControl();
            connectionControl.Name = "ConnectionControl";

            this.ControlsTable.Controls.Add(connectionControl);
        }
        /// <summary>
        /// Adds a check box to switch auto-care mode.
        /// </summary>
        private void SetAutoCareControl()
        {
            AutoCareControl autoCareControl = new AutoCareControl();
            autoCareControl.Name = "AutoCareControl";
            
            this.ControlsTable.Controls.Add(autoCareControl);
        }

        #endregion
    }

    /// <summary>
    /// An EventArgs derived class that is supposed to
    /// be used by Settings- and MainScreen only
    /// to transfer changed settings' parameters.
    /// </summary>
    public class SettingsArgs : EventArgs
    {
        /// <summary>
        /// A dictionary with all changed settings.
        /// </summary>
        public Dictionary<SettingsKeys, object> Changes { get; set; }

        public SettingsArgs()
        {
            this.Changes = new Dictionary<SettingsKeys, object>();
        }
    }
}
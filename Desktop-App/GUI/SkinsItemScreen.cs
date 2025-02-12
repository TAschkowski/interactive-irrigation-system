using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Desktop_App.GUI
{
    public partial class SkinsItemScreen : Form
    {
        /// <summary>
        /// The item this screen is called for.
        /// </summary>
        private Item ReferencedItem;
        /// <summary>
        /// Initially assigned skins to each item's state.
        /// </summary>
        private Dictionary<string, string> InitialSkins;
        /// <summary>
        /// User's custom skins.
        /// </summary>
        private Dictionary<string, string?> NewSkins;

        /// <summary>
        /// An EventHandler to pass all confirmed skins' changes.
        /// </summary>
        public event EventHandler<SkinsArgs> SkinsChanged;

        public SkinsItemScreen(Dictionary<string, string> assignedSkins, Item reference)
        {
            InitializeComponent();
            this.ReferencedItem = reference;
            this.InitialSkins = assignedSkins;
            this.NewSkins = new Dictionary<string, string?>();

            this.CustomLabel.Text = $"Customize your {reference.Name}";
            // Centering label horizontally
            // (client size works more accurate than raw width)
            this.CustomLabel.Left =
                (this.ClientSize.Width - this.CustomLabel.Width) / 2;

            foreach (string state in assignedSkins.Keys)
            {
                // Adding related keys to the cache dictionary
                this.NewSkins.Add(state, null);
                // and to selections' combo box
                this.StatesComboBox.Items.Add(state);
            }
            
            // Showing assigned skins (also default ones)
            this.UpdateSelectionTextBox();
        }

        #region Buttons' Click Events

        private void FileSelectionButton_Click(object sender, EventArgs e)
        {
            // Checking, if an option was selected
            string? selectedState = this.StatesComboBox.SelectedItem?.ToString();
            if (selectedState is null)
            {
                MessageBox.Show("You must select a state first ಠ_ಠ");
                return;
            }

            // Preparing file selection window
            OpenFileDialog skinDialog = new OpenFileDialog();
            skinDialog.Title =
                $"Please select an image for your {this.ReferencedItem.GetType().ToString()}";
            skinDialog.Multiselect = false;

            // Setting the (recommended) root directory to save skins at
            string skinsRoot =
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string skinsDirectory = Path.Combine(skinsRoot, "IBS - Planties");

            Directory.CreateDirectory(skinsDirectory);
            skinDialog.InitialDirectory = skinsDirectory;

            // Limiting selection to image extensions
            skinDialog.AddExtension = true;
            skinDialog.Filter =
                "Image Files (*.png;*.bmp;*.jpg;*.jpeg;*.gif)|.png;*.bmp;*.jpg;*.jpeg;*.gif";

            // Letting user to choose a file
            DialogResult selectionResult = skinDialog.ShowDialog();
            // If window was closed w/o confirmation, do nothing
            if (selectionResult != DialogResult.OK)
                return;

            // Caching new skin
            this.CacheSelection(skinDialog.FileName);

            // Updating selection text box ʘ‿ʘ
            this.UpdateSelectionTextBox();
            // and disabling reset button, if asset was set to default
            this.UpdateResetButton();
        }
        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            SkinsArgs skins = new SkinsArgs();

            // Packing new skins
            foreach (string state in this.NewSkins.Keys)
            {
                string? skin = this.NewSkins[state];
                // Skipping unchanged ones
                if (skin is null)
                    continue;

                string skinKey = $"{this.ReferencedItem.Name}_{state}";
                skins.CustomSkins.Add(skinKey, skin);
            }

            // If at least one new skin was added
            if (skins.CustomSkins.Count != 0)
                // Triggering the application's event
                // to pass the changes to the PropertiesButtonsHolder
                this.SkinsChanged?.Invoke(this, skins);
            
            this.Close();
        }
        private void FileResetButton_Click(object sender, EventArgs e)
        {
            // Checking, if an option was selected
            string? selectedState = this.StatesComboBox.SelectedItem?.ToString();
            if (selectedState is null)
            {
                MessageBox.Show("You must select a state first ಠ_ಠ");
                return;
            }

            // Source to this dialog window:
            // https://stackoverflow.com/a/14160150/23515071
            // Asking user to confirm reset
            DialogResult deleteConfirm =
                MessageBox.Show(
                    "Are you sure you want to reset this asset to default?",
                    "Confirm action",
                    MessageBoxButtons.YesNo);
            // If refused, do nothing
            if (deleteConfirm == DialogResult.No)
                return;

            // Set change to "default" otherwise
            this.NewSkins[selectedState] = "default";

            // Updating the selection text box
            this.UpdateSelectionTextBox();
            // and disabling reset button, if asset was set to default
            this.UpdateResetButton();
        }
        private void DiscardButton_Click(object sender, EventArgs e)
        {
            // Checking, if any changes were made
            int sameSkins = 0;
            foreach (string? skin in this.NewSkins.Values)
            {
                if (!(skin is null))
                    break;

                sameSkins++;
            }
            if (sameSkins == this.InitialSkins.Count)
            {
                MessageBox.Show("You must make some changes first ಠ_ಠ");
                return;
            }

            // Source to this dialog window:
            // https://stackoverflow.com/a/14160150/23515071
            // Asking user to confirm discard
            DialogResult resetConfirm =
                MessageBox.Show(
                    "Are you sure you want to discard all changes?",
                    "Confirm action",
                    MessageBoxButtons.YesNo);
            // If refused, do nothing
            if (resetConfirm == DialogResult.No)
                return;

            // Reset all changes otherwise
            // * Note: (both Initial- and NewSkins have same keys)
            foreach (string state in this.InitialSkins.Keys)
                // * so you can change a dictionary with foreach loop (⊙ヮ⊙)
                this.NewSkins[state] = null;

            // Resetting the selection text box as well ʘ‿ʘ
            this.UpdateSelectionTextBox();
            // and disabling reset button if asset is set to default
            this.UpdateResetButton();
        }

        #endregion
        #region Assets' Selection Methods

        private void StatesCheckBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Disabling reset button if asset is set to default
            this.UpdateResetButton();
        }
        /// <summary>
        /// Caches selected custom asset into NewSkins dict.
        /// </summary>
        /// <param name="assetPath">The path of selected asset to cache.</param>
        private void CacheSelection(string assetPath)
        {
            bool isSingleAsset = this.SingleSkinCheckBox.Checked;
            string assetKey = "";

            // Changing asset either of only selected state
            if (!isSingleAsset)
            {
                assetKey = $"{this.StatesComboBox.SelectedItem}";
                this.NewSkins[assetKey] = assetPath;

                return;
            }

            // or of every state, if an option was selected
            foreach (ItemState state in this.ReferencedItem.AllowedStates)
            {
                assetKey = $"{state}";
                this.NewSkins[assetKey] = assetPath;
            }
        }

        #endregion
        #region Miscellaneous Methods

        /// <summary>
        /// Shows all assigned assets' paths including default ones.
        /// </summary>
        private void UpdateSelectionTextBox()
        {
            // Clearing existing text
            this.SelectionTextBox.Text = "";

            // and adding cached/initial assets
            foreach (string state in this.NewSkins.Keys)
            {
                string assetPath = this.NewSkins[state] ?? this.InitialSkins[state];
                string prefix = this.NewSkins[state] is null ?
                    $"Old: {state}" : $"New: {state}";

                this.SelectionTextBox.Text += $"{prefix} -> {assetPath}\n";
            }
        }
        /// <summary>
        /// Enables or disables the reset button depending on whether
        /// a selected or initial asset were set to default or not.
        /// </summary>
        private void UpdateResetButton()
        {
            string selectedState = this.StatesComboBox.SelectedItem.ToString();

            // Enabling reset button, if
            this.FileResetButton.Enabled =
                // a new asset was selected
                !(this.NewSkins[selectedState] is null ||
                // or it has been already reset
                this.NewSkins[selectedState] == "default") ||
                // or it wasn't set to default initially
                this.InitialSkins[selectedState] != "default";
        }

        #endregion
    }

    /// <summary>
    /// An EventArgs derived class that is supposed to
    /// be used by SkinsItem- and PropertiesButtonsHolder
    /// only to transfer new assets' paths.
    /// </summary>
    public class SkinsArgs : EventArgs
    {
        /// <summary>
        /// A dict<assetKey, assetPath> with all changed skins,
        /// with assetKey as "itemName_state".
        /// </summary>
        public Dictionary<string, string> CustomSkins { get; set; }

        public SkinsArgs(Dictionary<string, string> skins = null)
        {
            this.CustomSkins = skins ?? new Dictionary<string, string>();
        }
    }
}
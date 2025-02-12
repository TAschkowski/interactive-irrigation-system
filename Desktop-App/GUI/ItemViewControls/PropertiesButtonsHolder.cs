using Desktop_App.Logic;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Desktop_App.GUI.ItemControls
{
    /// <summary>
    /// A WF's UserControl element that contains
    /// buttons to modify Items' properties and item list.
    /// </summary>
    public partial class PropertiesButtonsHolder : UserControl
    {
        /// <summary>
        /// General ListManager provided by MainScreen.
        /// </summary>
        private readonly ListManager ReferencedListManager;
        /// <summary>
        /// The item this buttons' holder is called for.
        /// </summary>
        private readonly Item ReferencedItem;

        /// <summary>
        /// An EventHandler to pass all confirmed modifications of an item.
        /// </summary>
        public event EventHandler<ItemChangeArgs> ItemChanged;
        /// <summary>
        /// A delegate to unify modification processes.
        /// </summary>
        /// <param name="e">The changes made by user.</param>
        private delegate void ChangeProcessor(ItemChangeArgs e);

        internal PropertiesButtonsHolder(ListManager manager, Item reference)
        {
            InitializeComponent();
            this.ReferencedListManager = manager;
            this.ReferencedItem = reference;
        }

        private void PropertiesButton_Click(object sender, EventArgs e)
        {
            List<Item> items = this.ReferencedListManager.ProvideCache(ListFilter.None);

            PropertiesItemScreen propertiesItemScreen =
                new PropertiesItemScreen(items, this.ReferencedItem);
            // After modifications were confirmed
            propertiesItemScreen.ItemModified += (s, e) =>
            {
                // Applying them
                Dictionary<ChangeStatus, ChangeProcessor> changeToProcessor =
                    new Dictionary<ChangeStatus, ChangeProcessor>()
                    {
                        { ChangeStatus.None, (e) => { return; }  },
                        { ChangeStatus.Deleted, DeleteItem },
                        { ChangeStatus.Modified, ModifyItem },
                        { ChangeStatus.Cleared, ClearItem }
                    };
                ChangeProcessor applyChanges = changeToProcessor[e.Status];
                applyChanges(e);

                // and notifying MainScreen to update it's controls
                this.ItemChanged?.Invoke(this, e);
            };

            // Showing NewItemScreen as dialog window
            // to prevent interactions with MainScreen
            propertiesItemScreen.ShowDialog();

            void ModifyItem(ItemChangeArgs e)
            {
                // If item was renamed, update it's assets
                if (!(e.OldName is null))
                    this.ReferencedListManager.RenameAssets(e.OldName, this.ReferencedItem.Name);
                // If device's port was changed, notify controller
                if (!(e.NewPort is null))
                    this.ReferencedListManager.SyncDevicePort((int)e.NewPort);
            }
            void DeleteItem(ItemChangeArgs e)
            {
                // Disabling MainScreen to avoid any interactions
                this.ParentForm.Enabled = !(this.ReferencedItem is Plant);
                // while removing a plant
                this.ReferencedListManager.RemoveItem(this.ReferencedItem);
            }
            void ClearItem(ItemChangeArgs e)
            {
                this.ReferencedListManager.ClearAssignments(this.ReferencedItem);
            }
        }
        private void SkinsButton_Click(object sender, EventArgs e)
        {
            Dictionary<string, string> assignedSkins =
                this.ReferencedListManager.GetItemAssetsPaths(this.ReferencedItem);

            SkinsItemScreen skinsItemScreen =
                new SkinsItemScreen(assignedSkins, this.ReferencedItem);
            // After skins were changed
            skinsItemScreen.SkinsChanged += (s, e) =>
            {
                // applying changes via ListManager
                this.ReferencedListManager.ChangeAssets(e.CustomSkins);
                // and notifying MainScreen to update it's controls
                this.ItemChanged?.Invoke(this, new ItemChangeArgs(ChangeStatus.Modified));
            };

            // Showing NewItemScreen as dialog window
            // to prevent interactions with MainScreen
            skinsItemScreen.ShowDialog();
        }
    }

    /// <summary>
    /// These EventArgs are supposed to be used by PropertiesItem- and
    /// MainScreen/PropertiesButtonsHolder only
    /// to transfer change/deletion information.
    /// </summary>
    public class ItemChangeArgs : EventArgs
    {
        /// <summary>
        /// The old name of an item to rename existing assets
        /// after item was modified.
        /// </summary>
        public string OldName { get; set; }
        /// <summary>
        /// The new port of a device to pass to the controller
        /// via ListManager after a device was modified.
        /// </summary>
        public int? NewPort { get; set; }
        /// <summary>
        /// The status enum to specialize
        /// the type of a modification.
        /// </summary>
        public ChangeStatus Status { get; set; }

        public ItemChangeArgs(ChangeStatus status = ChangeStatus.None)
        {
            this.Status = status;
        }
    }
    /// <summary>
    /// An enum to specify change's information.
    /// </summary>
    public enum ChangeStatus
    {
        None,
        Deleted,
        Modified,
        Cleared
    }
}
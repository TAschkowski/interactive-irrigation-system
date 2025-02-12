using Desktop_App.GUI;
using Desktop_App.GUI.ItemControls;
using Desktop_App.Logic;
using Desktop_App.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Desktop_App
{
    public partial class MainScreen : Form
    {
        /// <summary>
        /// A delegate to thread-safely update items' list.
        /// </summary>
        private delegate void SafeListUpdater(ListFilter? filter);

        private ListManager ListManager;

        public MainScreen()
        {
            InitializeComponent();
            // Locking the screen while loading
            this.Enabled = false;

            // Defining ListManager with loaded items
            this.ListManager = new ListManager();
            // After ListManager's connection request was closed
            this.ListManager.RequestResolved += (s, e) => {
                // Turning screen back on
                this.Enabled = e.Measurement is null;
                // Showing result message
                this.SetStatusMessage(e.Response);
                // and refreshing item list with applied filter
                this.UpdateItemList();
            };

            // Calculating overall state of plants
            ItemState gardenState =
                this.ListManager.UpdateGardenState(isOfflineUpdate: true).Result;
            // After controller's contacted, showing ping's response
            this.SystemInfoPanel.ControllerContacted += (s, e) => {
                this.SetStatusMessage(e.Response);
            };
            // Getting newest (initial) info about the controller
            // and showing garden's state
            this.SystemInfoPanel.UpdateInfo(gardenState);

            // Preparing filter options
            string[] filterNames =
            {
                ListFilter.None.ToString(),
                ListFilter.Plant.ToString(),
                ListFilter.Actor.ToString(),
                ListFilter.Sensor.ToString()
            };
            this.FilterComboBox.Items.AddRange(filterNames);
            // Selecting "no filter" and showing app logo
            // by calling FilterComboBox_SelectedIndexChanged event
            this.FilterComboBox.SelectedIndex = 0;

            // Showing a start-up hint
            this.ShowStarupHint();
        }

        #region Buttons' Click Events

        private void AddItemButton_Click(object sender, EventArgs e)
        {
            List<Item> items = this.ListManager.ProvideCache(ListFilter.None);

            NewItemScreen newItemScreen = new NewItemScreen(items);
            // After an item is created
            newItemScreen.ItemCreated += (s, e) =>
            {
                // Adding it to the list and refreshing it
                // by triggering ListManager.RequestResolved event
                this.ListManager.AddItem(e.CreatedItem);

                string statusMessage = $"{e.CreatedItem.Name} was added to the list.";
                this.SetStatusMessage(statusMessage);

                // Resetting applied list filter and refreshing the list
                // by calling FilterComboBox_SelectedIndexChanged event
                this.FilterComboBox.SelectedIndex = 0;

                // also removing properties' button to avoid shadow linking
                // to previously selected item
                this.ShowAppLogo();
            };

            // Showing NewItemScreen as dialog window
            // to prevent interactions with MainScreen
            newItemScreen.ShowDialog();
        }
        private async void DataUpdateButton_Click(object sender, EventArgs e)
        {
            // Disabling screen to avoid any items' modifications
            this.Enabled = false;

            // Uploading all plants and calculating overall state of them.
            await this.ListManager.UploadPlants();
            ItemState gardenState = await this.ListManager.UpdateGardenState();

            // and updating the system info
            await this.SystemInfoPanel.UpdateInfo(gardenState);

            // If an ItemView was added, update it
            if (this.ItemViewPanel.Controls?[0] is ItemView)
                (this.ItemViewPanel.Controls[0] as ItemView).UpdatePreviewInfo();
        }
        private void OpenSettingsButton_Click(object sender, EventArgs e)
        {
            SettingsScreen settingsScreen = new SettingsScreen();
            // After settings were changed
            settingsScreen.SettingsChanged += async (s, e) =>
            {
                // Applying settings' changes
                Dictionary<Storage.SettingsKeys, object> changes = e.Changes;
                this.ListManager.ChangeSettings(changes);

                // If controller IP was changed
                bool hasNewIp =
                    changes.Keys.Contains(Storage.SettingsKeys.ControllerAddress);
                if (hasNewIp)
                {
                    // Update garden state and ping the controller
                    ItemState gardenState = await this.ListManager.UpdateGardenState();
                    this.SystemInfoPanel.UpdateInfo(gardenState);
                }
                // If auto-care was enabled
                if (Connector.IsAutoCaring)
                {
                    // refresh item list
                    this.ListManager.SaveItems();
                    this.UpdateItemList(ListFilter.None);
                }

                // If an ItemView was added, update it
                if (this.ItemViewPanel.Controls?[0] is ItemView)
                    (this.ItemViewPanel.Controls[0] as ItemView).UpdatePreviewInfo();

            };

            // Showing SettingsScreen as dialog window
            // to prevent interactions with MainScreen
            settingsScreen.ShowDialog();
        }

        #endregion
        #region Filter/Item Selection Events

        private void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Showing item list with applied filter
            this.UpdateItemList();

            // Removing properties' buttons since selected object
            // might not be on the screen
            this.ShowAppLogo();
        }
        /// <summary>
        /// Sets control buttons in ItemControlPanel (placeholder)
        /// upon selected item in the list to open item's modification screens
        /// (PropertiesItemScreen/SkinsItemScreen).
        /// </summary>
        /// <param name="sender">The ListView an item was selected in.</param>
        /// <param name="e">The selected item and it's current state.</param>
        private void ItemList_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            // Clearing existing buttons' placeholder
            this.ItemControlPanel.Controls.Clear();

            // If user clicked on empty space,
            // leave the placeholder with the banner
            if (!e.IsSelected)
            {
                this.ShowAppLogo();
                return;
            }

            // Creating a new buttons' panel
            Item selectedItem = this.ConvertToItem(e.Item);
            PropertiesButtonsHolder buttonsHolder =
                new PropertiesButtonsHolder(this.ListManager, selectedItem);
            // After an item was changed
            buttonsHolder.ItemChanged += (s, e) =>
            {
                // Updating item list w/o changing applied filter
                this.ListManager.SaveItems();
                this.UpdateItemList();

                if (e.Status == ChangeStatus.Deleted)
                {
                    // Removing properties' buttons to avoid shadow linking
                    this.ShowAppLogo();
                    // and item's preview since it's item no longer exists
                    this.ShowStarupHint();
                    return;
                }
                if (e.Status == ChangeStatus.Modified)
                {
                    // Updating item's preview, if one is shown
                    if ((this.ItemViewPanel.Controls?[0] is ItemView))
                        (this.ItemViewPanel.Controls[0] as ItemView).UpdatePreviewInfo();
                }
            };

            // Adding buttons to the main screen
            this.ItemControlPanel.Controls.Add(buttonsHolder);
        }
        /// <summary>
        /// Adds item's preview with detailed information about it.
        /// </summary>
        /// <param name="sender">The ListView an item was selected in.</param>
        /// <param name="e">Click event's arguments.</param>
        private void ItemList_DoubleClick(object sender, EventArgs e)
        {
            // Accessing selected item as Item object
            ListView listView = sender as ListView;
            ListViewItem selectedListViewItem = listView.SelectedItems[0];
            Item selectedItem = this.ConvertToItem(selectedListViewItem);

            // Preparing plants' list for Sensors and Actors
            List<Item> itemCache = this.ListManager.ProvideCache(ListFilter.Plant);
            IEnumerable<Plant> plantsSelection =
                from item in itemCache
                select item as Plant;
            List<Plant> plantsCache = plantsSelection.ToList();

            ItemView itemView = new ItemView(this.ListManager,
                                             selectedItem,
                                             plantsCache);
            // When the state of selected item changes
            itemView.StateChanged += (s, e) =>
            {
                // Refreshing the list w/o changing applied filter
                this.ListManager.SaveItems();
                this.UpdateItemList();
                // and showing provided message
                this.SetStatusMessage(e.Response);
            };

            // Adding item's preview to the screen
            this.ItemViewPanel.Controls.Clear();
            this.ItemViewPanel.Controls.Add(itemView);
        }

        #endregion
        #region ListView Interaction Methods

        /// <summary>
        /// Refreshes showed list of items of the type
        /// specified by <paramref name="filter"/>.
        /// </summary>
        /// <param name="filter">The type of items to show on the screen.
        /// If no filter is specified, the applied one will be used.
        /// If no filter was applied, ListFilter.None will be used.</param>
        private void UpdateItemList(ListFilter? filter = null)
        {
            // This thread-safe approach was taken from MS' guide. Source:
            // https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls-to-windows-forms-controls?view=netframeworkdesktop-4.8&redirectedfrom=MSDN#example-use-the-invoke-method-with-a-delegate
            // If this method is called from external thread
            if (this.FilterComboBox.InvokeRequired)
            {
                // Executing the method on control's parent thread
                SafeListUpdater manageControl =
                    new SafeListUpdater(this.UpdateItemList);
                this.FilterComboBox.Invoke(manageControl, new object[] { null });

                return;
            }

            // Getting applied filter
            int selectedFilterIndex = this.FilterComboBox.SelectedIndex;
            ListFilter appliedFilter = selectedFilterIndex < 0 ?
                ListFilter.None : (ListFilter)selectedFilterIndex;

            // Getting filtered saved cache
            List<Item> filteredCache = this.ListManager.ProvideCache(filter ?? appliedFilter);

            // Showing filtering option if there's at least one item on the list
            bool hasItems = filteredCache.Count > 0;
            // or if a filter was applied
            bool isFiltered = filter != ListFilter.None;
            this.FilterLabel.Visible = hasItems || isFiltered;
            this.FilterComboBox.Visible = hasItems || isFiltered;

            // Preparing ListViewItem creators
            Dictionary<Type, Func<Item, ListViewItem>> typeToCreator =
                new Dictionary<Type, Func<Item, ListViewItem>>()
                {
                    { typeof(Plant), CreatePlantViewItem },
                    { typeof(Actor), CreateActorViewItem },
                    { typeof(Sensor), CreateSensorViewItem }
                };
            Func<Item, ListViewItem> createListViewItem;

            // Accessing ListView on the screen
            ListView itemList = this.ItemList;
            itemList.Clear();

            // Adding cached items to the ListView
            foreach (Item item in filteredCache)
            {
                createListViewItem = typeToCreator[item.GetType()];
                itemList.Items.Add(createListViewItem(item));
            }

            // Setting up the ListView
            itemList.Columns.Add("Name / ID", 75, HorizontalAlignment.Left);
            itemList.Columns.Add("State", 75, HorizontalAlignment.Left);
            if (filter != ListFilter.Plant)
            {
                itemList.Columns.Add("Port", 75, HorizontalAlignment.Left);
                itemList.AutoResizeColumn(2, ColumnHeaderAutoResizeStyle.HeaderSize);
            }

            itemList.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.HeaderSize);
            itemList.AutoResizeColumn(1, ColumnHeaderAutoResizeStyle.HeaderSize);

            ListViewItem CreatePlantViewItem(Item item)
            {
                Plant plant = item as Plant;

                ListViewItem listViewItem = new ListViewItem();
                listViewItem.Text = plant.Name;
                listViewItem.SubItems.Add(plant.State.ToString());
                // Skipping port column by adding an empty string
                listViewItem.SubItems.Add("");
                // Adding a type- and id-string to distinguish objects (hidden)
                listViewItem.SubItems.Add(typeof(Plant).ToString());
                listViewItem.SubItems.Add(plant.Id.ToString());

                return listViewItem;
            }
            ListViewItem CreateActorViewItem(Item item)
            {
                Actor actor = item as Actor;

                ListViewItem listViewItem = new ListViewItem();
                listViewItem = new ListViewItem();
                listViewItem.Text = $"{item.Name} / {actor.Id}";
                listViewItem.SubItems.Add(actor.State.ToString());
                listViewItem.SubItems.Add(actor.Port.ToString());
                // Adding a type- and id-string to distinguish objects (hidden)
                listViewItem.SubItems.Add(typeof(Actor).ToString());
                listViewItem.SubItems.Add(actor.Id.ToString());

                return listViewItem;
            }
            ListViewItem CreateSensorViewItem(Item item)
            {
                Sensor sensor = item as Sensor;

                ListViewItem listViewItem = new ListViewItem();
                listViewItem = new ListViewItem();
                listViewItem.Text = $"{item.Name} / {sensor.Id}";
                listViewItem.SubItems.Add(sensor.State.ToString());
                listViewItem.SubItems.Add(sensor.Port.ToString());
                // Adding a type- and id-string to distinguish objects (hidden)
                listViewItem.SubItems.Add(typeof(Sensor).ToString());
                listViewItem.SubItems.Add(sensor.Id.ToString());

                return listViewItem;
            }
        }
        /// <summary>
        /// Converts a selected <paramref name="listViewItem"/>
        /// into an Item by searching it in the list of ListManager.
        /// </summary>
        /// <param name="listViewItem">The ListViewItem to convert
        /// into Item object</param>
        /// <returns>The Item that is represented
        /// by the given <paramref name="listViewItem"/></returns>
        private Item ConvertToItem(ListViewItem listViewItem)
        {
            // Getting selected item's properties
            // * Note:  properties' order is defined in
            // Create""ViewItem() methods of UpdateItemList() above
            int itemId = int.Parse(listViewItem.SubItems[4].Text);
            string itemName = listViewItem.SubItems[0].Text.Split('/')[0].Trim();
            string itemType = listViewItem.SubItems[3].Text;

            // and searching for it in the list
            List<Item> itemCache = this.ListManager.ProvideCache(ListFilter.None);
            IEnumerable<Item> itemQuery =
                from item in itemCache
                where item.Id == itemId &&
                      item.Name == itemName &&
                      item.GetType().ToString() == itemType
                select item;

            return itemQuery.First();
        }

        #endregion
        #region Cosmetic/Miscellaneous Methods

        /// <summary>
        /// Replaces ItemControlPanel's properties' buttons
        /// with app logo.
        /// </summary>
        private void ShowAppLogo()
        {
            // Removing buttons
            this.ItemControlPanel.Controls.Clear();

            // Creating a banner with app logo
            PictureBox banner = new PictureBox();
            banner.SizeMode = PictureBoxSizeMode.StretchImage;
            banner.Size = this.ItemControlPanel.Size;
            banner.Image = Resources.app_logo;

            // and showing it on the screen
            this.ItemControlPanel.Controls.Add(banner);
        }
        /// <summary>
        /// Replaces ItemViewPanel's preview control
        /// with a start-up hint.
        /// </summary>
        private void ShowStarupHint()
        {
            // Removing ItemView element
            this.ItemViewPanel.Controls.Clear();

            // Creating a banner with little how-to guide
            PictureBox banner = new PictureBox();
            banner.SizeMode = PictureBoxSizeMode.StretchImage;
            banner.Size = this.ItemViewPanel.Size;
            banner.BorderStyle = BorderStyle.FixedSingle;
            banner.Image = Resources.startup_hint;

            // and showing it on the screen
            this.ItemViewPanel.Controls.Add(banner);
        }
        /// <summary>
        /// Shows given <paramref name="message"/>
        /// on the status bar on the bottom of the screen.
        /// </summary>
        /// <param name="message">The message to show.</param>
        private void SetStatusMessage(string message)
        {
            this.StatusBarLabel.Text = message;
        }

        #endregion
    }
}
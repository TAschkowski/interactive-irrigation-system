using Desktop_App.GUI.ItemControls.AttributeViews;
using Desktop_App.GUI.ItemViewControls.DeviceButtons;
using Desktop_App.Logic;
using Desktop_App.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Desktop_App.GUI.ItemControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// preview functionality of selected items.
    /// </summary>
    public partial class ItemView : UserControl
    {
        /// <summary>
        /// A delegate to thread-safely change controls' properties.
        /// </summary>
        private delegate void SafeControlManager();
        /// <summary>
        /// General ListManager provided by MainScreen.
        /// </summary>
        private readonly ListManager ReferencedListManager;
        /// <summary>
        /// The item this preview control is created for.
        /// </summary>
        private Item ReferencedItem;
        private List<Plant> PlantsCache;

        /// <summary>
        /// An EventHandler to notify MainScreen about
        /// changed states of the referenced item.
        /// </summary>
        public event EventHandler<Connector.ResponseArgs> StateChanged;

        #region Setup

        internal ItemView(ListManager manager, Item reference, List<Plant> plantsCache)
        {
            InitializeComponent();
            this.ReferencedListManager = manager;
            this.ReferencedItem = reference;
            this.PlantsCache = plantsCache;

            // Showing item's type banner
            Dictionary<Type, Bitmap> typeToBanner = new Dictionary<Type, Bitmap>()
            {
                { typeof(Plant), Resources.plant_banner },
                { typeof(Sensor), Resources.sensor_banner },
                { typeof(Actor), Resources.actor_banner }
            };
            this.ItemTypeBanner.Image = typeToBanner[reference.GetType()];

            // Disabling horizontal scrollbar (with enabled auto size)
            // Source: https://stackoverflow.com/a/6555682/23515071
            this.ItemInfoTable.Padding = new Padding(
                0,
                0,
                SystemInformation.VerticalScrollBarWidth,
                0);

            // Setting appropriate panels' size
            int tableContentWidth =
                this.ItemInfoTable.MaximumSize.Width - SystemInformation.VerticalScrollBarWidth;
            this.DescriptionPanel.Width = tableContentWidth;
            this.StatsPanel.Width = tableContentWidth;

            // Showing item's information
            this.UpdatePreviewInfo();
        }
        /// <summary>
        /// Reloads current ItemView to show actual data of referenced item.
        /// </summary>
        public void UpdatePreviewInfo()
        {
            this.NameTextBox.Text = this.ReferencedItem.Name;
            this.SetDescriptionBox();
            this.SetStatsBox();
            
            this.SetDeviceButtons();
            
            this.SetPreviewImage();
        }

        #endregion
        #region Buttons' Click Events

        private void DescriptionCollapseButton_Click(object sender, EventArgs e)
        {
            Button collapseButton = sender as Button;
            // Switching related panel's visibility
            this.DescriptionPanel.Visible = !this.DescriptionPanel.Visible;
            // and button's text for collapse's indication
            collapseButton.Text = this.DescriptionPanel.Visible ? "∨" : "<";

            // Depending on visibility either "collapse" the panel
            if (!this.DescriptionPanel.Visible)
            {
                // Scrollbars don't shrink with the table (T⌓T)
                this.ItemInfoTable.AutoScroll = false;
                this.DescriptionPanel.Controls.Clear();
                // so you have to turn it on and off to update it's length
                this.ItemInfoTable.AutoScroll = true;
                return;
            }

            // or "expand" it
            this.SetDescriptionBox();
        }
        private void StatsCollapseButton_Click(object sender, EventArgs e)
        {
            Button collapseButton = sender as Button;
            // Switching related panel's visibility
            this.StatsPanel.Visible = !this.StatsPanel.Visible;
            // and button's text for collapse's indication
            collapseButton.Text = this.StatsPanel.Visible ? "∨" : "<";

            // Depending on visibility either "collapse" the panel
            if (!this.StatsPanel.Visible)
            {
                // Scrollbars don't shrink with the table (T⌓T)
                this.ItemInfoTable.AutoScroll = false;
                this.StatsPanel.Controls.Clear();
                // so you have to turn it on and off to update it's length
                this.ItemInfoTable.AutoScroll = true;
                return;
            }

            // or "expand" it
            this.SetStatsBox();
        }

        #endregion
        #region Preview's Setting Methods

        private void SetDescriptionBox()
        {
            // Removing old description box in case of possible updates
            this.DescriptionPanel.Controls.Clear();

            // Creating a new one
            RichTextBox descriptionBox = new RichTextBox();
            descriptionBox.Text = this.ReferencedItem.Description;
            descriptionBox.Width = this.DescriptionPanel.Width;
            descriptionBox.ReadOnly = true;

            // and adding it to the preview
            this.DescriptionPanel.Controls.Add(descriptionBox);
        }
        private void SetStatsBox()
        {
            // This thread-safe approach was taken from MS' guide. Source:
            // https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls-to-windows-forms-controls?view=netframeworkdesktop-4.8&redirectedfrom=MSDN#example-use-the-invoke-method-with-a-delegate
            // If this method is called from external thread
            if (this.StatsPanel.InvokeRequired)
            {
                // Executing the method on panel's parent thread
                SafeControlManager manageControl =
                    new SafeControlManager(this.SetStatsBox);
                this.StatsPanel.Invoke(manageControl);

                return;
            }
            
            // Removing old stats box in case of possible updates
            this.StatsPanel.Controls.Clear();

            // Creating an appropriate stats box
            Dictionary<Type, Func <UserControl>> typeToControl =
                new Dictionary<Type, Func<UserControl>>()
                {
                    { typeof(Plant), CreatePlantsView },
                    { typeof(Sensor), CreateSensorsView },
                    { typeof(Actor), CreateActorsView }
                };
            UserControl statsBox =
                typeToControl[this.ReferencedItem.GetType()]();
            
            // and adding it to the preview
            this.StatsPanel.Controls.Add(statsBox);

            UserControl CreatePlantsView()
            {
                return new PlantsView(this.ReferencedItem as Plant);
            }
            UserControl CreateSensorsView()
            {
                return new SensorsView(this.ReferencedItem as Sensor,
                                       this.PlantsCache);
            }
            UserControl CreateActorsView()
            {
                return new ActorsView(this.ReferencedItem as Actor,
                                      this.PlantsCache);
            }
        }
        private void SetDeviceButtons()
        {
            // Removing old buttons in case of possible updates
            this.DeviceButtonsPanel.Controls.Clear();

            // Creating device buttons
            Dictionary<Type, Func<UserControl>> typeToControl =
                new Dictionary<Type, Func<UserControl>>()
                {
                    { typeof(Plant), CreateAttributesButtons },
                    { typeof(Sensor), CreateSensorButtons },
                    { typeof(Actor), CreateActorButtons }
                };
            UserControl deviceButtons =
                typeToControl[this.ReferencedItem.GetType()]();

            // and adding them to the preview
            deviceButtons.Width = this.DeviceButtonsPanel.Width;
            this.DeviceButtonsPanel.Controls.Add(deviceButtons);

            UserControl CreateAttributesButtons()
            {
                AttributeActivateButtons attributeButtons =
                    new AttributeActivateButtons(this.ReferencedItem as Plant);
                // After plant's state was changed
                attributeButtons.ActorDriven += (s, e) =>
                {
                    // Updating this preview
                    this.SetStatsBox();
                    this.SetPreviewImage();
                    // and notifying MainScreen to update it's controls
                    this.StateChanged?.Invoke(this, e);
                };

                return attributeButtons;
            }
            UserControl CreateSensorButtons()
            {
                DeviceActivateButtons sensorButtons =
                    new DeviceActivateButtons(this.ReferencedItem as Sensor);
                // After sensor's state was changed
                sensorButtons.DeviceStateChanged += (s, e) =>
                {
                    // Updating this preview's image
                    this.SetPreviewImage();
                    // and notifying MainScreen to update it's controls
                    this.StateChanged?.Invoke(this, e);
                };
            
                return sensorButtons;
            }
            UserControl CreateActorButtons()
            {
                DeviceActivateButtons actorButtons =
                    new DeviceActivateButtons(this.ReferencedItem as Actor);
                // After actor's state was changed
                actorButtons.DeviceStateChanged += (s, e) =>
                {
                    // Updating this preview's image
                    this.SetPreviewImage();
                    // and notifying MainScreen to update it's controls
                    this.StateChanged?.Invoke(this, e);
                };

                return actorButtons;
            }
        }
        private void SetPreviewImage()
        {
            // This thread-safe approach was taken from MS' guide. Source:
            // https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls-to-windows-forms-controls?view=netframeworkdesktop-4.8&redirectedfrom=MSDN#example-use-the-invoke-method-with-a-delegate
            // If this method is called from external thread
            if (this.PictureBox.InvokeRequired)
            {
                // Executing the method on picture box's parent thread
                SafeControlManager manageControl =
                    new SafeControlManager(this.SetPreviewImage);
                this.PictureBox.Invoke(manageControl);

                return;
            }

            // Showing an appropriate asset according to item's type
            Dictionary<Type, Func<Item, Bitmap>> itemToPreview =
                new Dictionary<Type, Func<Item, Bitmap>>()
                {
                    { typeof(Plant), GetPlantPreview },
                    { typeof(Sensor), GetSensorPreview },
                    { typeof(Actor), GetActorPreview }
                };
            this.PictureBox.Image =
                itemToPreview[this.ReferencedItem.GetType()](this.ReferencedItem);
            
            Bitmap GetPlantPreview(Item plant)
            {
                // Preparing default plant's assets
                Dictionary<ItemState, Bitmap> stateToDefaultAsset =
                    new Dictionary<ItemState, Bitmap>()
                    {
                        { ItemState.Dead, Resources.plant_dead_preview },
                        { ItemState.Sick, Resources.plant_sick_preview },
                        { ItemState.Ok, Resources.plant_ok_preview },
                        { ItemState.Good, Resources.plant_good_preview }
                    };
                // Preparing custom asset
                Dictionary<string, string> stateToCustomAsset =
                    this.ReferencedListManager.GetItemAssetsPaths(plant);
                string customPreviewPath =
                    stateToCustomAsset[plant.State.ToString()];

                // If no custom asset was set, select a default one
                Bitmap preview = customPreviewPath != "default" ?
                    Image.FromFile(customPreviewPath) as Bitmap :
                    stateToDefaultAsset[plant.State];

                return preview;
            }
            Bitmap GetSensorPreview(Item sensor)
            {
                // Preparing default sensor's assets
                Dictionary<ItemState, Bitmap> stateToDefaultAsset =
                    new Dictionary<ItemState, Bitmap>()
                    {
                        { ItemState.Off, Resources.sensor_off_preview },
                        { ItemState.On, Resources.sensor_on_preview }
                    };
                // Preparing custom asset
                Dictionary<string, string> stateToCustomAsset =
                    this.ReferencedListManager.GetItemAssetsPaths(sensor);
                string customPreviewPath =
                    stateToCustomAsset[sensor.State.ToString()];

                // If no custom asset was set, select a default one
                Bitmap preview = customPreviewPath != "default" ?
                    Image.FromFile(customPreviewPath) as Bitmap :
                    stateToDefaultAsset[sensor.State];

                return preview;
            }
            Bitmap GetActorPreview(Item actor)
            {
                // Preparing default assets
                Dictionary<ItemState, Bitmap> stateToDefaultAsset =
                    new Dictionary<ItemState, Bitmap>()
                    {
                        { ItemState.Off, Resources.actor_off_preview },
                        { ItemState.On, Resources.actor_on_preview }
                    };
                // Preparing custom asset
                Dictionary<string, string> stateToCustomAsset =
                    this.ReferencedListManager.GetItemAssetsPaths(actor);
                string customPreviewPath =
                    stateToCustomAsset[actor.State.ToString()];

                // If no custom asset was set, select a default one
                Bitmap preview = customPreviewPath != "default" ?
                    Image.FromFile(customPreviewPath) as Bitmap :
                    stateToDefaultAsset[actor.State];

                return preview;
            }
        }

        #endregion
    }
}
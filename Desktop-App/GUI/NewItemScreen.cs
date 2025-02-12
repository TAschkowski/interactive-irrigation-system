using Desktop_App.GUI.AttributeControls;
using Desktop_App.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Desktop_App.GUI
{
    public partial class NewItemScreen : Form
    {
        /// <summary>
        /// An ItemManager to create new items.
        /// </summary>
        private ItemManager ItemManager;
        /// <summary>
        /// List of all registered items.
        /// </summary>
        private List<Item> ItemCache;

        /// <summary>
        /// An EventHandler to pass created items to MainScreen.
        /// </summary>
        internal event EventHandler<ItemCreateArgs> ItemCreated;

        public NewItemScreen(List<Item> itemCache)
        {
            InitializeComponent();
            this.ItemManager = new ItemManager();
            this.ItemCache = itemCache;
        }

        #region Buttons' Click Events

        private void PlantTypeButton_Click(object sender, EventArgs e)
        {
            // Setting screen's title
            this.Text = "Add new plant";

            // Resetting attributes' panel and screen size
            this.AttributesPanel.Controls.Clear();
            this.Size = this.MinimumSize;

            // Filtering Sensors and Actors out of cache for PlantsControl
            IEnumerable<Item> deviceSelection =
                from device in this.ItemCache
                where device.GetType() == typeof(Sensor) ||
                      device.GetType() == typeof(Actor)
                select device;
            List<Item> deviceCache = deviceSelection.ToList();

            // Creating plants' attributes' control
            PlantsControl plantsControl = new PlantsControl(deviceCache);
            plantsControl.Width =
                Math.Max(plantsControl.Width, this.AttributesPanel.Width);

            // Resizing the screen since WF's AutoSize property
            // doesn't work properly ಠ╭╮ಠ
            this.AdjustFormSize(plantsControl);

            // Adding plants' control to the screen
            this.AttributesPanel.Controls.Add(plantsControl);
        }
        private void ActorTypeButton_Click(object sender, EventArgs e)
        {
            // Setting screen's title
            this.Text = "Add new actor";

            // Resetting attributes' panel and screen size
            this.AttributesPanel.Controls.Clear();
            this.Size = this.MinimumSize;

            // Creating actors' attributes' control
            ActorsControl actorsControl = new ActorsControl();
            actorsControl.Width = Math.Max(actorsControl.Width, this.AttributesPanel.Width);

            // Resizing the screen since WF's AutoSize property
            // doesn't work properly ಠ╭╮ಠ
            this.AdjustFormSize(actorsControl);

            // Adding actors' control to the screen
            this.AttributesPanel.Controls.Add(actorsControl);
        }
        private void SensorTypeButton_Click(object sender, EventArgs e)
        {
            // Setting screen's title
            this.Text = "Add new sensor";

            // Resetting attributes' panel and screen size
            this.AttributesPanel.Controls.Clear();
            this.Size = this.MinimumSize;

            // Creating sensors' attributes' control
            SensorsControl sensorsControl = new SensorsControl();
            sensorsControl.Width = Math.Max(sensorsControl.Width, this.AttributesPanel.Width);

            // Resizing the screen since WF's AutoSize property
            // doesn't work properly ಠ╭╮ಠ
            this.AdjustFormSize(sensorsControl);

            // Adding sensors' control to the screen
            this.AttributesPanel.Controls.Add(sensorsControl);
        }

        private void ItemConfirmButton_Click(object sender, EventArgs e)
        {
            // If no attributes' control was added, notify the user
            if (this.AttributesPanel.Controls.Count == 0)
            {
                MessageBox.Show("You must select a type of your item first ಠ╭╮ಠ");
                return;
            }

            // Access added attributes' control otherwise
            UserControl attributesControl = this.AttributesPanel.Controls[0] as UserControl;
            
            // Checking what type was selected
            Dictionary<Type, Func<Item>> panelToItemProvider =
                new Dictionary<Type, Func<Item>>()
                {
                    { typeof(PlantsControl), ProvidePlant },
                    { typeof(ActorsControl), ProvideActor },
                    { typeof(SensorsControl), ProvideSensor }
                };
            // and defining a creation method
            Func<Item> ProvideItem =
                panelToItemProvider[attributesControl.GetType()];

            Item newItem;
            try
            {
                // Setting item's basic properties
                this.ItemManager.ManagedName = this.ItemNameBox.Text.Trim() != "" ?
                    this.ItemNameBox.Text.Trim() : null;
                this.ItemManager.ManagedDescription = this.ItemDescriptionBox.Text != "" ?
                    this.ItemDescriptionBox.Text : null;

                // and unique too to complete the item (=^ω^=)
                newItem = ProvideItem();

                // Checking, if item with the same name already exists
                foreach (Item item in this.ItemCache)
                {
                    if (item.Name != newItem.Name)
                        continue;
                    // Notifying the user upon match
                    string errorMessage = "An item with this name already exists(◑︵◐)";
                    throw new ArgumentException(errorMessage);
                }
            }
            catch (FormatException fe)
            {
                MessageBox.Show("Something's wrong, I can feel it (✖╭╮✖)\n" +
                    $"Error: {fe.Message}");
                return;
            }
            catch (NullReferenceException nre)
            {
                MessageBox.Show("Check your inputs once again ಠ_ಠ\n" +
                    $"Error: {nre.Message}");
                return;
            }
            catch (ArgumentException ae)
            {
                MessageBox.Show("Check your inputs once again ಠ_ಠ\n" +
                    $"Error: {ae.Message}");
                return;
            }

            // Packaging item
            ItemCreateArgs itemArgs = new ItemCreateArgs(newItem);

            // Triggering the creation event
            // to pass the item to the MainScreen
            this.ItemCreated?.Invoke(this, itemArgs);

            this.Close();
        }

        #endregion
        #region Items' Creation Methods

        /// <summary>
        /// Creates a plant with properties defined by user.
        /// </summary>
        /// <returns>A new plant out of user inputs.</returns>
        private Item ProvidePlant()
        {
            // Accessing selected attributes' panel
            PlantsControl attributePanel =
                this.AttributesPanel.Controls[0] as PlantsControl;

            // Getting new attributes out of user's inputs
            Attribute[] attributes = new Attribute[3];
            AttributeType[] attributeNames =
            {
                AttributeType.Moisture,
                AttributeType.Temperature,
                AttributeType.Lighting
            };
            int definedAttributes = 0;
            for (int i = 0; i < 3; i++)
            {
                attributes[i] = attributePanel.GetAttribute(attributeNames[i]);
                // Counting defined attributes
                definedAttributes += attributes[i].Range[0] is null ? 0 : 1;
            }
            // Ensuring the plant has at least one defined
            if (definedAttributes == 0)
            {
                string errorMessage = "A plant must have at least one attribute " +
                    "to look after (◑︵◐)";
                throw new NullReferenceException(errorMessage);
            }

            // and creating a plant (name and description are set in
            // ItemConfirmButton_Click() listener)
            Plant newPlant = this.ItemManager.CreatePlant(attributes);
            return newPlant;
        }
        /// <summary>
        /// Creates an actor with properties defined by user.
        /// </summary>
        /// <returns>A new actor out of user inputs.</returns>
        private Item ProvideActor()
        {
            // Accessing selected attributes' panel
            ActorsControl attributePanel =
                this.AttributesPanel.Controls[0] as ActorsControl;

            // Getting port number
            int actorPort = attributePanel.GetModifiedPort();

            // Checking, if device with the same port already exists
            Dictionary<Type, Func<Item, int>> itemToPortGetter =
                new Dictionary<Type, Func<Item, int>>()
                {
                    { typeof(Sensor), GetSensorPort },
                    { typeof(Actor), GetActorPort }
                };
            foreach (Item item in this.ItemCache)
            {
                // Skipping plants
                if (item is Plant)
                    continue;

                // If device's port doesn't match, skip
                int devicePort = itemToPortGetter[item.GetType()](item);
                if (devicePort != actorPort)
                    continue;
                // notify the user otherwise
                string errorMessage = "An item with this port already exists (◑︵◐)";
                throw new ArgumentException(errorMessage);
            }

            // and creating an actor (name and description are set in
            // ItemConfirmButton_Click() listener)
            Actor newActor = this.ItemManager.CreateActor(actorPort);
            return newActor;
        }
        /// <summary>
        /// Creates a sensor with properties defined by user.
        /// </summary>
        /// <returns>A new sensor out of user inputs.</returns>
        private Item ProvideSensor()
        {
            // Accessing selected attributes' panel
            SensorsControl attributePanel =
                this.AttributesPanel.Controls[0] as SensorsControl;

            // Getting port number
            int sensorPort = attributePanel.GetModifiedPort();

            // Checking, if device with the same port already exists
            Dictionary<Type, Func<Item, int>> itemToPortGetter =
                new Dictionary<Type, Func<Item, int>>()
                {
                    { typeof(Sensor), GetSensorPort },
                    { typeof(Actor), GetActorPort }
                };
            foreach (Item item in this.ItemCache)
            {
                // Skipping plants
                if (item is Plant)
                    continue;

                // If device's port don't match, skip
                int devicePort = itemToPortGetter[item.GetType()](item);
                if (devicePort != sensorPort)
                    continue;
                // notify the user otherwise
                string errorMessage = "An item with this port already exists(◑︵◐)";
                throw new ArgumentException(errorMessage);
            }

            // and creating a sensor (name and description are set in
            // ItemConfirmButton_Click() listener)
            Sensor newSensor = this.ItemManager.CreateSensor(sensorPort);
            return newSensor;
        }
        private int GetSensorPort(Item item) { return (item as Sensor).Port; }
        private int GetActorPort(Item item) { return (item as Actor).Port; }

        #endregion
        #region Miscellaneous Methods

        /// <summary>
        /// Sets height and width of the screen to fit added controls.
        /// (Has to be used because WF's AutoSize property
        /// cannot shrink the screen for no reason ಠ╭╮ಠ).
        /// </summary>
        /// <param name="addedControl">The control to adjust
        /// screen's size to.</param>
        private void AdjustFormSize(UserControl addedControl)
        {
            int additionalHeight = addedControl.Height - this.AttributesPanel.Height;
            int additionalWidth = addedControl.Width - this.AttributesPanel.Width;

            this.Height += Math.Max(additionalHeight, 0);
            this.Width += Math.Max(additionalWidth, 0);
        }

        #endregion
    }

    /// <summary>
    /// An EventArgs derived class that is supposed to
    /// be used by NewItem- and MainScreen only
    /// to transfer newly created objects.
    /// </summary>
    public class ItemCreateArgs : EventArgs
    {
        /// <summary>
        /// A new created item to pass between screens.
        /// </summary>
        public Item CreatedItem { get; set; }

        public ItemCreateArgs(Item createdItem)
        {
            this.CreatedItem = createdItem;
        }
    }
}
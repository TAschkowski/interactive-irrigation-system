using Desktop_App.Storage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Connector;

namespace Desktop_App.Logic
{
    /// <summary>
    /// A class that specializes in list management
    /// and providing specific items' cache.
    /// </summary>
    internal class ListManager
    {
        /// <summary>
        /// An event handler to notify about closed connection's requests.
        /// </summary>
        public event EventHandler<ResponseArgs> RequestResolved;

        /// <summary>
        /// A delegate to pass updated attributes' devices to controller.
        /// </summary>
        /// <param name="plantId">The id of a plant devices that were modified.</param>
        /// <param name="newPort">The new port to set.</param>
        /// <param name="attributeType">The attribute of a plant to change port of.</param>
        private delegate Task<ResponseArgs> PortUpdater(int plantId,
                                                        int? newPort,
                                                        AttributeType attributeType);

        /// <summary>
        /// A list of all items in the system.
        /// </summary>
        private List<Item> ItemCache;

        private WareHouse WareHouse;

        public ListManager()
        {
            // Loading saved items
            this.ItemCache = new List<Item>();
            this.WareHouse = new WareHouse(out this.ItemCache);
        }

        /// <summary>
        /// Provides a list of items of specific type.
        /// </summary>
        /// <param name="filter">The type of items to provide list of.</param>
        /// <returns>A List<Item> with objects of type specified
        /// by <paramref name="filter"/>. If ListFilter.None is given,
        /// a whole cache will be returned.</returns>
        public List<Item> ProvideCache(ListFilter filter)
        {
            if (filter == ListFilter.None) return this.ItemCache;

            // Processing given filter
            Dictionary<ListFilter, Type> filterToType =
                new Dictionary<ListFilter, Type>
                {
                    { ListFilter.Plant, typeof(Plant) },
                    { ListFilter.Actor, typeof(Actor) },
                    { ListFilter.Sensor, typeof(Sensor) }
                };
            Type cacheType = filterToType[filter];
            // and selecting items of specific type
            IEnumerable<Item> filteredCache =
                           from item in this.ItemCache
                           where item.GetType() == cacheType
                           select item;

            return filteredCache.ToList();
        }

        #region Controller's Connection Methods

        /// <summary>
        /// Proves, if given <paramref name="plant"/> has
        /// at least one attribute with defined range
        /// and assigned actor and sensor.
        /// </summary>
        /// <param name="plant">The plant to check attributes of.</param>
        /// <returns>True if at least one attribute has both devices assigned,
        /// false otherwise.</returns>
        private bool IsValidPlant(Plant plant)
        {
            // Accessing plant's attributes
            Attribute[] attributes =
            {
                plant.Moisture,
                plant.Temperature,
                plant.Lighting
            };

            // and counting any defined
            int definedAttributes = 0;
            foreach (Attribute attribute in attributes)
            {
                if (attribute.Range[0] is null) continue;

                bool hasSensor = !(attribute.Sensor is null);
                bool hasActor = !(attribute.Actor is null);

                if (hasActor && hasSensor)
                    definedAttributes++;
            }

            return definedAttributes != 0;
        }

        /// <summary>
        /// Sends all stored plants to ESP32.
        /// </summary>
        public async Task<bool> UploadPlants()
        {
            // Default response
            ResponseArgs uploadResult =
                new ResponseArgs("Upload completed (◕‿◕✿)", RequestStatus.Success);
            
            foreach (Item item in this.ItemCache)
            {
                if (!(item is Plant))
                    continue;

                // If plant doesn't have at least one defined attribute
                Plant plant = item as Plant;
                if (!this.IsValidPlant(plant))
                {
                    // Notifying the user and going to the next one
                    MessageBox.Show($"{plant.Name} must have " +
                        $"at least one attribute to look after (◑︵◐)");
                    continue;
                }
                // Sending add request otherwise
                uploadResult =
                    await Connector.AddPlantToESP32(plant);
                // Keeping MainScreen disabled for uploading period
                uploadResult.Measurement = 1;
                // and notifying MainScreen about single upload
                this.RequestResolved?.Invoke(this, uploadResult);

                // If upload failed, notify the user
                if (uploadResult.Status == RequestStatus.Error)
                    MessageBox.Show(uploadResult.Response + "\n" +
                        "Check the connection to your ESP32 and try again later " +
                        "by pressing \"Upload Changes\" once again (◕‿◕✿)");
            }
            // Enabling MainScreen again after all plants are uploaded
            uploadResult.Measurement = null;
            this.RequestResolved?.Invoke(this, uploadResult);
            // and saving items
            this.SaveItems();

            return true;
        }
        /// <summary>
        /// Updates states of all registered plants.
        /// </summary>
        /// <param name="isOfflineUpdate">A flag to determine
        /// whether the update should request data from ESP32 or not.</param>
        /// <returns>An ItemState enum that represents the average
        /// state of the garden.</returns>
        public async Task<ItemState> UpdateGardenState(bool isOfflineUpdate = false)
        {
            // Default answer
            ItemState gardenState = ItemState.Off;

            // Preparing for the calculation
            ItemManager itemManager = new ItemManager();
            List<Item> plants = this.ProvideCache(ListFilter.Plant);

            int stateSum = 0;
            foreach (Item item in plants)
            {
                // If connection requested, update plant
                if (!isOfflineUpdate)
                    await itemManager.UpdatePlantState(item as Plant);
                // and saving it's new state
                stateSum += (int)item.State;
            }

            // Notifying MainScreen
            ResponseArgs updateResult =
                new ResponseArgs(response: "Finished garden's update (✿◠‿◠)",
                                 status: RequestStatus.Success,
                                 measurement: null);
            this.RequestResolved?.Invoke(this, updateResult);

            // and returning average/default state
            gardenState = stateSum == 0 ?
                gardenState : (ItemState)(stateSum / plants.Count);
            return gardenState;
        }
        /// <summary>
        /// Sends change requests to the controller
        /// in order to update assigned devices' ports.
        /// </summary>
        /// <param name="newPort">The new port of a device.</param>
        public async void SyncDevicePort(int newPort)
        {
            // Looking through items' cache for plants
            foreach (Item item in this.ItemCache)
            {
                // Skipping all devices
                if (!(item is Plant))
                    continue;

                // If a plant doesn't have at least one defined attribute, skip
                Plant plant = item as Plant;
                if (!this.IsValidPlant(plant))
                    continue;

                // Accessing plant's attributes otherwise
                Attribute?[] attributes =
                {
                    plant.Moisture,
                    plant.Temperature,
                    plant.Lighting
                };
                foreach (Attribute attribute in attributes)
                {
                    // Defining update request's method
                    PortUpdater? updatePort =
                        this.GetPortUpdater(attribute, newPort);
                    // If no devices' ports were changed, skip
                    if (updatePort is null)
                        continue;

                    // Sending an update request otherwise
                    ResponseArgs updateResult =
                        await updatePort(plant.Id, newPort, attribute.Type);
                    // and notifying MainScreen
                    this.RequestResolved?.Invoke(this, updateResult);
                }
            }
        }
        /// <summary>
        /// Defines a method to update device's port in ESP32.
        /// </summary>
        /// <param name="attribute">The attribute to check device's assignment of.</param>
        /// <param name="newPort">The port of modified device.</param>
        /// <returns>A delegate PortUpdater to change device's port in ESP32.</returns>
        private PortUpdater? GetPortUpdater(Attribute attribute, int newPort)
        {
            // Default method (do nothing ¯\_(ツ)_/¯)
            PortUpdater updatePort = null;

            // Since port has been already modified (by reference),
            // check, if attribute's device has the new port
            if (attribute?.Sensor?.Port == newPort)
                updatePort = Connector.ChangeSensorPin;
            if (attribute?.Actor?.Port == newPort)
                updatePort = Connector.ChangeActorPin;

            return updatePort;
        }

        #endregion
        #region Items' Management Methods

        /// <summary>
        /// Adds a new created <paramref name="item"/> to cache,
        /// uploads new plants and saves initial measurements of new sensors.
        /// </summary>
        /// <param name="item">The new item to save.</param>
        public async void AddItem (Item item)
        {
            ResponseArgs requestResult = null;

            // Uploading plant to controller
            if (item is Plant)
                requestResult = await Connector.AddPlantToESP32(item as Plant);
            // Saving first measurement of sensor
            if (item is Sensor)
            {
                Sensor sensor = item as Sensor;

                requestResult = await Connector.GetCurrentSensorValue(sensor.Port);
                sensor.LastMeasurement = new Measurement()
                {
                    Date = DateTime.Now,
                    Value = requestResult.Measurement
                };
            }
            
            // Adding item into cache
            this.ItemCache.Add(item);
            // and from saved file
            this.SaveItems();

            // If any request was sent
            if (!(requestResult is null))
            {
                // Notifying MainScreen
                this.RequestResolved?.Invoke(this, requestResult);

                // If request failed, notify the user
                if (requestResult.Status != RequestStatus.Success)
                {
                    MessageBox.Show(requestResult.Response + "\n" +
                        "Check the connection to your ESP32 and try again later " +
                        "by pressing \"Upload Changes\" on the main screen (◕‿◕✿)");
                }
            }
        }
        /// <summary>
        /// Removes an <paramref name="item"/> from cache,
        /// removes plants from ESP32 and clears all device's assignments.
        /// All assets related to given <paramref name="item"/>
        /// will be set to default as well.
        /// </summary>
        /// <param name="item">The item to remove.</param>
        public async void RemoveItem(Item item)
        {
            ResponseArgs requestResult = null;
            // Removing plant from controller
            if (item is Plant)
                requestResult = await Connector.DeletePlantFromESP32(item as Plant);
            // or clearing all assignments of the device
            else
                this.ClearAssignments(item);

            // Resetting all assigned assets by setting them to default
            Dictionary<string, string> defaultAssets = new Dictionary<string, string>();
            foreach (ItemState state in item.AllowedStates)
            {
                string assetKey = $"{item.Name}_{state}";
                defaultAssets.Add(assetKey, "default");
            }
            this.ChangeAssets(defaultAssets);

            // and finally removing item from cache
            this.ItemCache.Remove(item);
            // and from saved file as well (´・ω・`)
            this.SaveItems();

            // If any request was sent, notify MainScreen
            if (!(requestResult is null))
            {
                // Notifying MainScreen
                this.RequestResolved?.Invoke(this, requestResult);

                // If failed, aborting to keep list synchronized with the controller
                if (requestResult.Status != RequestStatus.Success)
                {
                    MessageBox.Show(requestResult.Response +
                        "Check the connection to your ESP32 and try again later " +
                        "by pressing \"Upload Changes\" on the main screen (◕‿◕✿)");
                    return;
                }
            }
        }
        /// <summary>
        /// Removes given <paramref name="device"/> from all attributes
        /// of all plants it's assigned to.
        /// </summary>
        /// <param name="item">The device to unassign.</param>
        public void ClearAssignments(Item device)
        {
            // Preparing plants' list for given device
            List<Item> plantItems = this.ProvideCache(ListFilter.Plant);
            IEnumerable<Plant> plantSelection =
                from plant in plantItems
                select plant as Plant;
            // and casting super class to inherited (=^ω^=)
            List<Plant> plants = plantSelection.ToList();

            // Looking at every created plant
            foreach (Plant plant in plants)
                // and unassign given device from their attributes
                this.UnassignDevice(device, plant);
        }
        /// <summary>
        /// Removes given <paramref name="device"/> from all attributes
        /// of given <paramref name="plant"/>.
        /// </summary>
        /// <param name="device">The device to unassign.</param>
        /// <param name="plant">The plant to clean attributes of.</param>
        private void UnassignDevice(Item device, Plant plant)
        {
            // Accessing plant's attributes
            Attribute?[] attributes =
            {
                plant.Moisture,
                plant.Temperature,
                plant.Lighting
            };

            // and looping through them to remove given device
            foreach (Attribute attribute in attributes)
            {
                // Skipping undefined attributes
                if (attribute is null)
                    continue;

                // Equals operations with nullable types:
                // 1) null.Equals(not null) -> null
                // 2) null.Equals(null)		-> true
                // 3) not null.Equals(null) -> false

                // * Note: A device can be either a Sensor or an Actor
                // * at the same time

                // Resetting attribute's sensor
                // if one is assigned and equal given device
                bool? isAssignedSensor = attribute.Sensor?.Equals(device);
                if (!(isAssignedSensor is null) && (bool)isAssignedSensor)
                {
                    attribute.Sensor = null;
                    continue;
                }

                // Resetting attribute's actor
                // if one is assigned and equal given device
                bool? isAssignedActor = attribute.Actor?.Equals(device);
                if (!(isAssignedActor is null) && (bool)isAssignedActor)
                {
                    attribute.Actor = null;
                    continue;
                }
            }
        }

        #endregion
        #region Settings' Management Methods

        /// <summary>
        /// Conducts changed settings to the WareHouse (Storage layer).
        /// </summary>
        /// <param name="changes">Parameters that were changed.</param>
        public void ChangeSettings(Dictionary<SettingsKeys, object> changes)
        {
            // Changing settings one by one
            foreach (SettingsKeys key in changes.Keys)
                this.WareHouse.UpdateSettings(key, changes[key]);

            // If auto-care is on, turn on all devices
            if (Connector.IsAutoCaring)
                foreach (Item item in this.ItemCache)
                {
                    if (item is Plant)
                        continue;

                    item.State = ItemState.On;
                }
        }
        /// <summary>
        /// Makes a request to WareHouse to assign new assets to an item.
        /// </summary>
        /// <param name="newAssets">A dict<assetKey, assetPath> with
        /// new assets to assign to an item that are specified by
        /// an assetKey  as "itemName_state".</param>
        public void ChangeAssets(Dictionary<string, string> newAssets)
        {
            foreach (string assetKey in newAssets.Keys)
                this.WareHouse.UpdateAssetPath(assetKey, newAssets[assetKey]);
            this.WareHouse.SaveAssets();
        }
        /// <summary>
        /// Makes a request to WareHouse to rename assigned item's assets.
        /// </summary>
        /// <param name="oldName">The old name of an item.</param>
        /// <param name="newName">The new name of an item.</param>
        public void RenameAssets(string oldName, string newName)
        {
            this.WareHouse.UpdateAssetKeys(oldName, newName);
            this.WareHouse.SaveAssets();
        }
        /// <summary>
        /// Makes a request to WareHouse to provide all assets' paths
        /// to given <paramref name="item"/>.
        /// </summary>
        /// <param name="item">The item to provide assets' paths for.</param>
        /// <returns>A dict<state, path> of paths related to each state
        /// of given <paramref name="item"/>.</returns>
        public Dictionary<string, string> GetItemAssetsPaths(Item item)
        {
            Dictionary<string, string> assetPaths = new Dictionary<string, string>();
            // Requesting assets for each allowed state on an item
            foreach (ItemState state in item.AllowedStates)
            {
                string assetKey = $"{item.Name}_{state}";
                string assetPath = this.WareHouse.ProvideAssetPath(assetKey);
                // If asset was deleted at runtime
                if (!File.Exists(assetPath))
                {
                    // then removing it from WareHouse
                    assetPath = "default";
                    this.WareHouse.UpdateAssetPath(assetKey, assetPath);
                }

                assetPaths.Add(state.ToString(), assetPath);
            }

            return assetPaths;
        }

        /// <summary>
        /// Makes a request to WareHouse to save current list of items.
        /// </summary>
        public void SaveItems() { this.WareHouse.SaveItems(this.ItemCache); }

        #endregion
    }

    public enum ListFilter
    {
        None,
        Plant,
        Actor,
        Sensor
    }
}
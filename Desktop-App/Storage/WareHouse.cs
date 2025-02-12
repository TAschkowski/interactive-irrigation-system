using Desktop_App.Storage.Serializers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;

namespace Desktop_App.Storage
{
    /// <summary>
    /// The WareHouse class loads and saves in Desktop App
    /// required data such as settings, items (Plants/Actors/Sensors)
    /// and custom assets' paths.
    /// </summary>
    internal class WareHouse
    {
        private readonly string SETTINGS_PATH;
        private readonly string ITEMS_PATH;
        private readonly string ASSETS_PATH;

        // Assets dictionary with key = name_state | value = path
        private Dictionary<string, string> Assets;
        // Settings dictionary with key = (int)enum| value = related object
        private Dictionary<int, object> Settings; 

        public WareHouse(out List<Item> loadedItems)
        {
            // The path to save files to
            string savingRoot =
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string savingDirectory = Path.Combine(savingRoot, "IBS - Planties");
            // Ensuring the setting directory exists
            Directory.CreateDirectory(savingDirectory);
            
            string settingsFileName = "plantSettings.json";
            this.SETTINGS_PATH = 
                Path.Combine(savingDirectory, settingsFileName);

            string itemsFileName = "itemList.json";
            this.ITEMS_PATH = Path.Combine(savingDirectory, itemsFileName);

            string assetsFileName = "itemAssets.json";
            this.ASSETS_PATH = Path.Combine(savingDirectory, assetsFileName);

            this.Assets = new Dictionary<string, string>();
            this.Settings = new Dictionary<int, object>()
            {
                { (int)SettingsKeys.ControllerAddress, new Uri("http://127.0.0.1:8000") },
                { (int)SettingsKeys.AutoCareMode, false }
            };

            // Ensuring the saving files exist
            if (!File.Exists(this.SETTINGS_PATH)) this.SaveSettings();
            if (!File.Exists(this.ITEMS_PATH)) this.SaveItems(new List<Item>());
            if (!File.Exists(this.ASSETS_PATH)) this.SaveAssets();

            loadedItems = new List<Item>();

            List<Exception> exceptions = new List<Exception>();
            // Loading saved settings,
            try { this.LoadSettings(); }
            catch (Exception e) { exceptions.Add(e); }
            // items
            try { loadedItems = this.LoadItems(); }
            catch (Exception e) { exceptions.Add(e); }
            // and assets for loaded items,
            try { this.LoadAssets(loadedItems); }
            catch (Exception e) { exceptions.Add(e); }
            // also updating them in case of corruptions
            try { this.SaveAssets(); } 
            catch (Exception e) { exceptions.Add(e); }

            // Debugging message box in case loading fails (´・ω・`)
            int exceptionsCounter = 0;
            foreach (Exception e in exceptions)
            {
                exceptionsCounter++;
                MessageBox.Show(
                    $"You'd better not mess up with settings files ಠ_ಠ " +
                    $"[{exceptionsCounter}/{exceptions.Count}]\n" +
                    $"{e.Message}\n\n" +
                    $"\n {e.StackTrace}");
            }

            // Applying loaded settings
            Connector._httpClient.BaseAddress =
                this.ProvideSetting(SettingsKeys.ControllerAddress) as Uri;
            Connector.IsAutoCaring =
                (bool)this.ProvideSetting(SettingsKeys.AutoCareMode);
        }

        #region Settings' Management Methods

        /// <summary>
        /// Loads settings from a .json file saved at the SETTINGS_PATH.
        /// </summary>
        private void LoadSettings()
        {
            // Default error message
            string errorMessage = "It seems that saved data was corrupted ＞﹏＜.\n";
            // Settings dictionary to access fault values, if something goes wrong
            Dictionary<int, object> loadedSettings = new Dictionary<int, object>();

            try
            {
                // Accessing file via reading stream
                using StreamReader settingsFile = new StreamReader(this.SETTINGS_PATH);

                // Getting saved JSON sting
                string jsonData = settingsFile.ReadToEnd();
                // And converting it to a dictionary
                loadedSettings = JsonSerializer.Deserialize<Dictionary<int, object>>(jsonData);

                // All parameters need to be re-casted manually (╯︵╰,)
                // * Note: If any setting gets corrupted,
                // all next settings will remain their default values
                this.Settings[(int)SettingsKeys.ControllerAddress] =
                    new Uri(loadedSettings[0].ToString());
                this.Settings[(int) SettingsKeys.AutoCareMode] =
                    bool.Parse(loadedSettings[1].ToString());
            }
            catch (JsonException je)
            {
                errorMessage += $"Failed to load settings from:\n" +
                    $"{this.SETTINGS_PATH}\n" +
                    $"Line: [{je.LineNumber}]";
                throw new Exception(errorMessage);
            }
            catch (ArgumentNullException ane)
            {
                errorMessage += $"Unable to load a property: {ane.ParamName}";
                throw new Exception(errorMessage);
            }
            catch (UriFormatException)
            {
                errorMessage += $"Unable to load controller's IPAddress: {loadedSettings[0]}";
                throw new Exception(errorMessage);
            }
            catch (FormatException)
            {
                errorMessage += $"Unable to load Auto-Care property: {loadedSettings[1]}";
                throw new Exception(errorMessage);
            }
        }
        /// <summary>
        /// Saves settings to a .json-file stored at the SETTINGS_PATH.
        /// </summary>
        private void SaveSettings()
        {
            // Writing a file via stream
            using (StreamWriter settingsFile = new StreamWriter(this.SETTINGS_PATH))
            {
                // Serializing saved data (!all to string!)
                string serializedSettings = JsonSerializer.Serialize(this.Settings);
                settingsFile.Write(serializedSettings);
            }
        }
        /// <summary>
        /// Provides information about saved settings' property.
        /// </summary>
        /// <param name="key">A property name to access.</param>
        /// <returns>An object associated with the given key.</returns>
        public object ProvideSetting(SettingsKeys key) { return this.Settings[(int)key]; }
        /// <summary>
        /// Rewrites the setting specified by <paramref name="key"/>
        /// with given <paramref name="argument"/>.
        /// </summary>
        /// <param name="key">The key of a setting specified by SettingsKeys enum.</param>
        /// <param name="argument">The object to rewrite the parameter's value with.</param>
        public void UpdateSettings(SettingsKeys key, object argument)
        {
            object parameter = this.Settings[(int)key];
            // Checking, if given argument is valid
            if (!parameter.GetType().Equals(argument.GetType()))
            {
                MessageBox.Show($"Failed to save a new parameter " +
                    $"\"{key}: {argument.GetType().ToString()}\" " +
                    $"because of failed type cast to \"{parameter.GetType().ToString()}\"");

                return;
            }

            // All parameters need to be processed manually (╯︵╰,)
            if (key == SettingsKeys.ControllerAddress)
                Connector._httpClient = new HttpClient() { BaseAddress = argument as Uri };
            if (key == SettingsKeys.AutoCareMode)
            {
                Connector.IsAutoCaring = (bool)argument;

                // Notifying controller to turn on/off the auto-care
                if (Connector.IsAutoCaring)
                    Connector.ActivateAutomaticPlantCare();
                else
                    Connector.DeactivateAutomaticPlantCare();
            }

            // and saving settings at the end
            this.Settings[(int)key] = argument;
            this.SaveSettings();
        }

        #endregion
        #region ItemList Management Methods

        /// <summary>
        /// Loads items from a .json file saved at ITEMS_PATH.
        /// </summary>
        /// <returns>A list of items that were saved lastly.</returns>
        private List<Item> LoadItems()
        {
            List<Item> deserializedDevices = new List<Item>();
            List<string> cachedPlants = new List<string>();

            Dictionary<string, ItemSerializer> typeToSerializer =
                new Dictionary<string, ItemSerializer>()
                {
                    { typeof(Plant).ToString(), new PlantSerializer(deserializedDevices) },
                    { typeof(Sensor).ToString(), new SensorSerializer() },
                    { typeof(Actor).ToString(), new ActorSerializer() }
                };
            ItemSerializer serializer;

            // Reading file by lines as showed in MC guide:
            // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/using
            using (StreamReader itemsFile = new StreamReader(this.ITEMS_PATH))
            {
                // Getting saved items' stings
                string inputLine;
                while (!((inputLine = itemsFile.ReadLine()) is null))
                {
                    if (inputLine == "") continue;

                    string[] serializedEntry = inputLine.Split('|');
                    // If type property or main structure was corrupted,
                    // no deserialization is possible
                    if (serializedEntry.Length != 2) continue;

                    string itemType = serializedEntry[0];
                    string itemProperties = serializedEntry[1];

                    // Skipping plants because their attributes
                    // might have assigned devices that might not
                    // be deserialized yet
                    if (itemType == typeof(Plant).ToString())
                    {
                        cachedPlants.Add(itemProperties);
                        continue;
                    }

                    // Caching devices since all plants are skipped
                    serializer = typeToSerializer[itemType];
                    Item deserializedDevice = serializer.Deserialize(itemProperties);
                    // If deserialization failed, skip
                    if (deserializedDevice is null)
                        continue;
                    // adding the device otherwise
                    deserializedDevices.Add(deserializedDevice);
                }
            }
            // Preparing return list
            List<Item> deserializedItems = new List<Item>();
            deserializedItems.AddRange(deserializedDevices);

            // Deserializing plants in the end,
            // when all created devices are deserialized
            serializer = typeToSerializer[typeof(Plant).ToString()];
            foreach (string serializedPlant in cachedPlants)
                deserializedItems.Add(serializer.Deserialize(serializedPlant));

            return deserializedItems;
        }
        /// <summary>
        /// Saves given <paramref name="items"/> into a .json file stored at ITEMS_PATH.
        /// </summary>
        /// <param name="items">The list of items to save.</param>
        public void SaveItems(List<Item> items)
        {
            Dictionary<Type, ItemSerializer> typeToSerializer =
                new Dictionary<Type, ItemSerializer>()
                {
                    { typeof(Plant), new PlantSerializer() },
                    { typeof(Sensor), new SensorSerializer() },
                    { typeof(Actor), new ActorSerializer() }
                };
            ItemSerializer serializer;

            // Writing a file via stream
            using (StreamWriter itemsFile = new StreamWriter(this.ITEMS_PATH))
            {
                foreach (Item item in items)
                {
                    // Serializing saved data (!all to string!)
                    // Adding type property at the beginning
                    string serializedItem = $"{item.GetType()}|";
                    // and then the object itself
                    serializer = typeToSerializer[item.GetType()];
                    serializedItem += serializer.Serialize(item);

                    itemsFile.WriteLine(serializedItem);
                }
            }
        }

        #endregion
        #region Assets' Management Methods

        /// <summary>
        /// Loads custom assets' files' paths saved at ASSETS_PATH.
        /// </summary>
        private void LoadAssets(List<Item> loadedItems)
        {
            // Default error message
            string errorMessage = "It seems that saved data was corrupted ＞﹏＜.\n";
            // Assets dictionary to access fault values, if something goes wrong
            Dictionary<string, string> loadedAssets = new Dictionary<string, string>();

            try
            {
                // Accessing file via reading stream
                using StreamReader assetsFile = new StreamReader(this.ASSETS_PATH);

                // Getting saved JSON sting
                string jsonData = assetsFile.ReadToEnd();
                // and converting it to a dictionary
                loadedAssets = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonData);

                this.Assets = loadedAssets;

                // Removing non-existing assets or assets
                // that were assigned to corrupted items from cache
                string[] assetKeys = loadedAssets.Keys.ToArray();
                foreach (string key in assetKeys)
                {
                    // Getting item's name saved in asset key
                    string itemName = key.Split('_')[0];

                    // Checking, if it's on the list
                    List<string> loadedNames =
                       (from item in loadedItems
                        where item.Name == itemName
                        select item.Name) as List<string>;

                    // Resetting it's asset if item's not on the list
                    if (loadedItems.Count == 0)
                        this.UpdateAssetPath(key, "default");
                    // or if it's asset is no more present
                    if (!File.Exists(loadedAssets[key]))
                        this.UpdateAssetPath(key, "default");
                }
            }
            catch (JsonException)
            {
                errorMessage += $"Failed to load assets from:\n{this.ASSETS_PATH}";
                throw new Exception(errorMessage);
            }
        }
        /// <summary>
        /// Saves custom assets' files' paths into a .json file stored at ASSETS_PATH.
        /// </summary>
        public void SaveAssets()
        {
            // Writing a file via stream
            using (StreamWriter assetsFile = new StreamWriter(this.ASSETS_PATH))
            {
                // Serializing saved data (!all to string!)
                string serializedData = JsonSerializer.Serialize(this.Assets);
                assetsFile.Write(serializedData);
            }
        }
        /// <summary>
        /// Provides an asset's file path assigned to given <paramref name="key"/>.
        /// </summary>
        /// <param name="key">The key of the asset in form "itemName_state".</param>
        /// <returns>A string path of specified asset
        /// or "default" if no asset was assigned previously.</returns>
        public string ProvideAssetPath(string key)
        {
            try { return this.Assets[key]; }
            catch (KeyNotFoundException) { return "default"; }
        }
        /// <summary>
        /// Replaces existing asset's path for given <paramref name="key"/>
        /// with <paramref name="newAsset"/>.
        /// </summary>
        /// <param name="key">The key of the asset in form "itemName_state".</param>
        /// <param name="newAsset">The path to new asset.
        /// Put "default" to reset to initial one.</param>
        public void UpdateAssetPath(string key, string newAsset)
        {   
            if (newAsset == "default")
                this.Assets.Remove(key);
            else
                this.Assets[key] = newAsset;
        }
        /// <summary>
        /// Renames assets' keys' prefixes of an item from it's
        /// <paramref name="oldName"/> to <paramref name="newName"/>.
        /// </summary>
        /// <param name="oldName">The old name of an item.</param>
        /// <param name="newName">The new name of an item.</param>
        public void UpdateAssetKeys(string oldName, string newName)
        {
            // Getting existing keys to freely modify dictionary
            // while looping through it (´・ω・`)
            string[] oldKeys = this.Assets.Keys.ToArray();
            foreach (string oldAssetKey in oldKeys)
            {
                // Looking for old key
                if (!oldAssetKey.Contains(oldName))
                    continue;
                // Building a new one
                string newAssetkey = $"{newName}_{oldAssetKey.Split('_')[1]}";

                // Copying existing asset to the new key
                string asset = this.Assets[oldAssetKey].Clone().ToString();
                this.Assets.Add(newAssetkey, asset);
                // and removing old one
                this.Assets.Remove(oldAssetKey);
            }
        }

        #endregion
    }

    /// <summary>
    /// An enum that contains existing parameter keys.
    /// Used for accessing and updating settings.
    /// </summary>
    public enum SettingsKeys
    {
        ControllerAddress,
        AutoCareMode
    }
}
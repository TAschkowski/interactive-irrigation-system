using Desktop_App.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static Connector;

namespace Desktop_App.GUI.ItemViewControls.DeviceButtons
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// activation functionality of selected device.
    /// </summary>
    public partial class DeviceActivateButtons : UserControl
    {
        /// <summary>
        /// Flip-Flop's states' assets.
        /// </summary>
        private Dictionary<ItemState, Bitmap> StateToImage =
            new Dictionary<ItemState, Bitmap>()
            {
                { ItemState.Off, Resources.device_off_button },
                { ItemState.On, Resources.device_on_button }
            };

        /// <summary>
        /// The device this buttons' holder is created for.
        /// </summary>
        private Item ReferencedDevice;

        /// <summary>
        /// An EventHandler to notify ItemView about
        /// changed states of the referenced device.
        /// </summary>
        public event EventHandler<Connector.ResponseArgs> DeviceStateChanged;

        public DeviceActivateButtons(Item reference)
        {
            InitializeComponent();
            this.ReferencedDevice = reference;

            // Setting flip-flop's image
            this.DeviceFlipFlop.BackgroundImage =
                this.StateToImage[this.ReferencedDevice.State];
            // and locking it, if auto-care is enabled
            this.DeviceFlipFlop.Enabled = !Connector.IsAutoCaring;
        }

        private void DeviceFlipFlop_Click(object sender, EventArgs e)
        {
            // Swapping actor's state (Off = 0, On = 1)
            this.ReferencedDevice.State =
                (ItemState)Math.Abs(this.ReferencedDevice.State - ItemState.On);
            // and the flip-flop's image as well
            this.DeviceFlipFlop.BackgroundImage =
                this.StateToImage[this.ReferencedDevice.State];

            // Notifying ItemView to update item's preview
            string response =  $"{this.ReferencedDevice.Name} was turned " +
                $"{this.ReferencedDevice.State.ToString().ToLower()}.";
            ResponseArgs switchResult =
                new ResponseArgs(response, RequestStatus.Success);

            this.DeviceStateChanged?.Invoke(this, switchResult);
        }
    }
}
using Desktop_App.Logic;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static Connector;

namespace Desktop_App.GUI.ItemViewControls.DeviceButtons
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// activation functionality of devices assigned to a plant.
    /// </summary>
    public partial class AttributeActivateButtons : UserControl
    {
        /// <summary>
        /// A delegate to thread-safely change buttons' properties.
        /// </summary>
        private delegate void SafeButtonsEnabler();

        /// <summary>
        /// The plant this control is created for.
        /// </summary>
        private Plant ReferencedPlant;

        /// <summary>
        /// An EventHandler to notify ItemView about
        /// changed states of the referenced plant.
        /// </summary>
        public event EventHandler<Connector.ResponseArgs> ActorDriven;

        public AttributeActivateButtons(Plant reference)
        {
            InitializeComponent();
            this.ReferencedPlant = reference;

            // Turning on buttons for attributes with assigned actor
            // and if auto care is disabled
            this.EnableButtons();
        }

        private void MoistureButton_Click(object sender, EventArgs e)
        {
            int actorPort = this.ReferencedPlant.Moisture.Actor.Port;
            this.HandleClick(actorPort, isReversible: true);
        }
        private void TemperatureButton_Click(object sender, EventArgs e)
        {
            int actorPort = this.ReferencedPlant.Temperature.Actor.Port;
            this.HandleClick(actorPort, isReversible: true);
        }
        private void LightingButton_Click(object sender, EventArgs e)
        {
            int actorPort = this.ReferencedPlant.Lighting.Actor.Port;
            this.HandleClick(actorPort, isReversible: false);
        }

        /// <summary>
        /// Disables all buttons on this control,
        /// sends a request to the controller to
        /// activate related actor and
        /// turns buttons back on after 5 seconds.
        /// </summary>
        /// <param name="actorPort">The port to activate assigned actor on.</param>
        /// <param name="isReversible">A flag to deactivate actor after some time.</param>
        private async void HandleClick(int actorPort, bool isReversible)
        {
            // Disabling buttons to avoid request spam （*＾3＾）/～♡
            this.DisableButtons();

            // Sending a request to activate selected actor
            ResponseArgs activationResult = await Connector.ActivateActor(actorPort);
            // and waiting 5 seconds before enabling buttons again
            System.Threading.Timer buttonRecovery =
                new System.Threading.Timer(async (state) =>
                {
                    this.EnableButtons();
                    // If specified, don't send any reverse request
                    if (!isReversible)
                        return;

                    // Deactivating actor, waiting for answer from controller
                    ResponseArgs deactivationResult =
                        await Connector.DeactivateActor(actorPort);

                    // Updating plant's state
                    ItemManager itemManager = new ItemManager();
                    await itemManager.UpdatePlantState(this.ReferencedPlant);

                    // and notifying ItemView to update item's preview
                    this.ActorDriven?.Invoke(this, deactivationResult);
                }, null, 5_000, -1);

            // Notifying ItemView to update item's preview
            this.ActorDriven?.Invoke(this, activationResult);
        }
        /// <summary>
        /// Turns all attributes' activation buttons off.
        /// </summary>
        private void DisableButtons()
        {
            Button[] attributeButtons =
            {
                this.MoistureButton,
                this.TemperatureButton,
                this.LightingButton
            };

            foreach (Button button in attributeButtons)
                button.Enabled = false;
        }
        /// <summary>
        /// Turns on attributes' activation buttons
        /// if an actor is assigned to related plant's attribute and
        /// auto-care option is disabled.
        /// </summary>
        private void EnableButtons()
        {
            Dictionary<Button, Actor?> buttonActors =
                new Dictionary<Button, Actor?>()
                {
                    { this.MoistureButton, this.ReferencedPlant.Moisture?.Actor },
                    { this.TemperatureButton, this.ReferencedPlant.Temperature?.Actor },
                    { this.LightingButton, this.ReferencedPlant.Lighting?.Actor }
                };

            foreach (Button attributeButton in buttonActors.Keys)
            {
                // This thread-safe approach was taken from MS' guide. Source:
                // https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls-to-windows-forms-controls?view=netframeworkdesktop-4.8&redirectedfrom=MSDN#example-use-the-invoke-method-with-a-delegate
                // If this method is called from external thread
                if (attributeButton.InvokeRequired)
                {
                    // Executing the method on button's parent thread
                    SafeButtonsEnabler turnOn =
                        new SafeButtonsEnabler(this.EnableButtons);
                    attributeButton.Invoke(turnOn);

                    continue;
                }

                // Turning off buttons of
                attributeButton.Enabled =
                    // no actor was assigned
                    !(buttonActors[attributeButton] is null) &&
                    // or the actor is turned off
                    buttonActors[attributeButton].State == ItemState.On &&
                    // or auto-care is enabled
                    !Connector.IsAutoCaring;
            }
        }
    }
}
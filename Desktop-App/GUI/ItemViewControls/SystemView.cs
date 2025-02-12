using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Connector;

namespace Desktop_App.GUI.ItemControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// information about system and connection status.
    /// </summary>
    public partial class SystemView : UserControl
    {
        /// <summary>
        /// An event handler to pass connection's results.
        /// </summary>
        public event EventHandler<ResponseArgs> ControllerContacted;

        public SystemView() { InitializeComponent(); }

        /// <summary>
        /// Requests the newest information about the
        /// connection's and controller's status.
        /// </summary>
        /// <param name="gardenState">The calculated state of the whole garden.
        /// If failed to contact controller previously,
        /// triggers the ControllerContacted event
        /// with default error ResponseArgs.</param>
        public async Task<bool> UpdateInfo(ItemState gardenState)
        {
            // Default answer
            string errorMessage = "Your controller seems to be shut down right now (◕╭╮◕✿)";
            ResponseArgs errorPong = new ResponseArgs(errorMessage, RequestStatus.Error);
            
            // Requesting status info from the controller
            ResponseArgs pong = await Connector.Ping();
            // If failed, set a default error ResponseArgs
            pong = pong.Status == RequestStatus.Success ?
                pong : errorPong;

            // Notifying MainScreen about request
            this.ControllerContacted?.Invoke(this, pong);

            // Showing connection's state upon request's status
            Dictionary<RequestStatus, string> statusToConnection =
                new Dictionary<RequestStatus, string>()
                {
                    { RequestStatus.Error, "Disconnected" },
                    { RequestStatus.Fail, "Connected" },
                    { RequestStatus.Success, "Connected" }
                };
            this.ConnectionStatusLabel.Text = statusToConnection[pong.Status];

            int statusIndex = pong.Measurement ?? 0;
            string[] status = { "???", "StandBy", "Auto-Care" };

            // Showing controller's and garden's status
            this.ControllerStatusLabel.Text = status[statusIndex];
            this.PlantsStatusLabel.Text = gardenState.ToString();

            return true;
        }
    }
}
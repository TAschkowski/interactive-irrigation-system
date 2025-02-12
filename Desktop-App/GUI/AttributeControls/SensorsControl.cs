using System;
using System.Windows.Forms;
using static Connector;

namespace Desktop_App.GUI.AttributeControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// modification functionality of Sensor's unique properties.
    /// </summary>
    public partial class SensorsControl : UserControl
    {
        public SensorsControl(Sensor sensor = null)
        {
            InitializeComponent();

            // Showing sensor's information, if some was provided
            string portNumber = sensor?.Port.ToString();
            this.SensorPortText.Text = portNumber;
        }

        /// <summary>
        /// Provides port's number from user input.
        /// </summary>
        /// <returns>A converted int value of sensor's port.</returns>
        /// <exception cref="FormatException">If an input wasn't a
        /// non-negative number, a FormatException will be thrown.</exception>
        public int GetModifiedPort()
        {
            string portText = this.SensorPortText.Text;
            uint port = 0;

            if (!UInt32.TryParse(portText, out port))
                throw new FormatException(
                    "The port number must be a non-negative number!\n" +
                    "(╯°□°）╯︵ ┻━┻");

            return (int)port;
        }

        private async void SensorTestButton_Click(object sender, EventArgs e)
        {
            // Trying to convert user's input to a number
            int port = 0;
            try { port = this.GetModifiedPort(); }
            catch (FormatException fe)
            {
                MessageBox.Show("Something's wrong, I can feel it (✖╭╮✖)\n" +
                    $"Error: {fe.Message}");
                return;
            }

            // Indicating request processing
            Button testButton = sender as Button;
            testButton.Text = "Running";
            // Disabling buttons to avoid request spam （*＾3＾）/～♡
            testButton.Enabled = false;

            // Requesting measurement
            ResponseArgs requestResult =
                await Connector.GetCurrentSensorValue(port);

            int? measurement = requestResult.Measurement;
            string measurementText = measurement is null ?
                "No data" : measurement.ToString();

            // and showing it to the user
            this.SensorTestText.Text = $"Measurement: {measurement}";

            // Finally unlocking the button
            testButton.Text = "Run";
            testButton.Enabled = true;
        }

        private void SensorPortText_TextChanged(object sender, EventArgs e)
        {
            Button testButton = this.SensorTestButton;
            TextBox portBox = sender as TextBox;

            if (portBox.Text == "")
                testButton.Hide();
            else
                testButton.Show();
        }
    }
}
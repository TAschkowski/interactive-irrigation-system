using System;
using System.Windows.Forms;

namespace Desktop_App.GUI.AttributeControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// modification functionality of Actor's unique properties.
    /// </summary>
    public partial class ActorsControl : UserControl
    {
        /// <summary>
        /// A delegate to thread-safely change buttons' properties.
        /// </summary>
        /// <param name="testButton">The button to turn back on.</param>
        private delegate void SafeButtonsEnabler(Button testButton);
        
        public ActorsControl(Actor actor = null)
        {
            InitializeComponent();

            // Showing actor's information, if some was provided
            string portNumber = actor?.Port.ToString();
            this.ActorPortText.Text = portNumber;
        }

        /// <summary>
        /// Provides port's number from user input.
        /// </summary>
        /// <returns>A converted int value of actor's port.</returns>
        /// <exception cref="FormatException">If an input wasn't a
        /// non-negative number, a FormatException will be thrown.</exception>
        public int GetModifiedPort()
        {
            string portText = this.ActorPortText.Text;
            uint port = 0;

            if (!UInt32.TryParse(portText, out port))
                throw new FormatException(
                    "The port number must be a non-negative number!\n" +
                    "(╯°□°）╯︵ ┻━┻");

            return (int)port;
        }

        private async void ActorTestButton_Click(object sender, EventArgs e)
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

            // Driving actor
            await Connector.ActivateActor(port);
            // and waiting 5 seconds before deactivating it
            System.Threading.Timer buttonRecovery =
                new System.Threading.Timer(async (a) =>
                {
                    await Connector.DeactivateActor(port);
                    // Don't forget to enable the button again as well
                    this.EnableTestButton(testButton);
                }, null, 5_000, -1);
        }
        /// <summary>
        /// Turns back on the test button (thread-safely).
        /// </summary>
        /// <param name="testButton">The test button to enable.</param>
        private void EnableTestButton(Button testButton)
        {
            // This thread-safe approach was taken from MS' guide. Source:
            // https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls-to-windows-forms-controls?view=netframeworkdesktop-4.8&redirectedfrom=MSDN#example-use-the-invoke-method-with-a-delegate
            // If this method is called from external thread
            if (testButton.InvokeRequired)
            {
                // Executing the method on button's parent thread
                SafeButtonsEnabler turnOn =
                    new SafeButtonsEnabler(this.EnableTestButton);
                testButton.Invoke(turnOn, new object[] { testButton });

                return;
            }

            testButton.Text = "Run";
            testButton.Enabled = true;
        }

        private void ActorPortText_TextChanged(object sender, EventArgs e)
        {
            Button testButton = this.ActorTestButton;
            TextBox portBox = sender as TextBox;

            if (portBox.Text == "")
                testButton.Hide();
            else
                testButton.Show();
        }
    }
}
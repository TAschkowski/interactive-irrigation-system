using System;
using System.Windows.Forms;

namespace Desktop_App.GUI.SettingControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// modification functionality of related Controller IPAddress.
    /// </summary>
    public partial class ConnectionControl : UserControl
    {
        public ConnectionControl()
        {
            InitializeComponent();

            this.IPAddressTextBox.Text =
                Connector._httpClient.BaseAddress.Host;
            this.IPPortTextBox.Text =
                Connector._httpClient.BaseAddress.Port.ToString();
        }
        public string GetAddressInput()
        {
            // Default message
            string errrorMessage = "IP address must include" +
                        "only numbers and dots (ㆆ_ㆆ)";

            // Getting user's input
            string ipAddressText = this.IPAddressTextBox.Text;
            string ipPortText = this.IPPortTextBox.Text;

            // Checking, if the IP address consists of numbers and dots
            string[] ipAddressParts = ipAddressText.Split('.');
            int ipPart = 0;
            foreach (string ipAddressPart in ipAddressParts)
                if (!int.TryParse(ipAddressPart, out ipPart))
                    throw new FormatException(errrorMessage);

            // and the port as well
            if (!int.TryParse(ipPortText, out ipPart))
                throw new FormatException(errrorMessage);

            return $"http://{ipAddressText}:{ipPortText}/";
        }
    }
}
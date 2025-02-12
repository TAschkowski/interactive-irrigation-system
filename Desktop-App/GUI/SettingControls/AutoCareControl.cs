using System.Windows.Forms;

namespace Desktop_App.GUI.SettingControls
{
    /// <summary>
    /// A WF's UserControl element that provides
    /// a simple check box for switching auto-caring mode :).
    /// </summary>
    public partial class AutoCareControl : UserControl
    {
        public AutoCareControl()
        {
            InitializeComponent();

            this.AutoCareCheckBox.Checked = Connector.IsAutoCaring;
        }

        public bool IsAutoCareChecked() { return this.AutoCareCheckBox.Checked; }
    }
}
using COMP4300Project2.Data;

namespace COMP4300Project2.View
{
    /// <summary>
    /// The form for the main menu
    /// </summary>
    public partial class MainMenuForm : Form
    {
        private VehicleDatabaseForm vDb = new();
        private CustomerInfoForm cusForm = new();
        private RentalForm rentForm = new();
        
        /// <summary>
        /// Default constructor
        /// </summary>
        public MainMenuForm()
        {
            JsonImporter.ImportJsonData();
            this.InitializeComponent();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void RentalBtn_Click(object sender, EventArgs e)
        {
            this.rentForm.ShowDialog();
        }

        private void CustomerInfoBtn_Click(object sender, EventArgs e)
        {
            this.cusForm.ShowDialog();
        }

        private void VehicleDbBtn_Click(object sender, EventArgs e)
        {
            this.vDb.ShowDialog();
        }

        private void InfoBtn_Click(object sender, EventArgs e)
        {
            string errorMessage = "Created By:\n\n\nKyle Meadows, Damian Brown, Amninder Sandhu & Vincente Williams";
            string caption = "Info";
            MessageBoxButtons buttons = MessageBoxButtons.OK;

            MessageBox.Show(errorMessage, caption, buttons);
        }
    }
}

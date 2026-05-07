using COMP4300Project2.Model;

namespace COMP4300Project2.View
{
    /// <summary>
    /// The form for the customer's info
    /// </summary>
    public partial class CustomerInfoForm : Form
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public CustomerInfoForm()
        {
            this.InitializeComponent();
        }

        private void CustomerInfoForm_Load(object sender, EventArgs e)
        {

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CreateNewUserButton_Click(object sender, EventArgs e)
        {

            String firstname = FirstnameTextBox.Text;
            String lastname = LastnameTextBox.Text;
            String phoneNum = PhoneNumTextBox.Text;
            String insurNum = InsNumTextBox.Text;


            if (string.IsNullOrWhiteSpace(firstname))
            {
                MessageBox.Show("Please enter a first name");
                FirstnameTextBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(lastname))
            {
                MessageBox.Show("Please enter a last name");
                LastnameTextBox.Focus();
                return;
            }
            
            if (string.IsNullOrWhiteSpace(phoneNum))
            {
                MessageBox.Show("Please enter a phone number");
                PhoneNumTextBox.Focus();
                return;
            }
            if (!phoneNum.All(char.IsDigit))
            {
                MessageBox.Show("Phone number must contain only numbers (0-9)");
                PhoneNumTextBox.Focus();
                PhoneNumTextBox.SelectAll();
                return;
            }
            if (phoneNum.Length != 10)
            {
                MessageBox.Show("Please enter a valid 10-digit phone number");
                PhoneNumTextBox.Focus();
                PhoneNumTextBox.SelectAll();
                return;
            }

            
            if (string.IsNullOrWhiteSpace(insurNum))
            {
                MessageBox.Show("Please enter an insurance number");
                InsNumTextBox.Focus();
                return;
            }
            if (!insurNum.All(char.IsDigit))
            {
                MessageBox.Show("Insurance number must contain only numbers (0-9)");
                InsNumTextBox.Focus();
                InsNumTextBox.SelectAll();
                return;
            }
            if (insurNum.Length < 5 || insurNum.Length > 12)
            {
                MessageBox.Show("Insurance number must be between 5 and 12 digits");
                InsNumTextBox.Focus();
                InsNumTextBox.SelectAll();
                return;
            }

            if (CustomerList.Customers.Any(c => c.PhoneNum == phoneNum || c.InsuranceNum == insurNum))
            {
                MessageBox.Show("A customer with the same information already exists. Please enter unique information.");
                return;
            }

            Customer cust1 = new Customer(firstname, lastname, phoneNum, insurNum);
            CustomerList.AddToList(cust1);
            ListViewItem singleRow = new ListViewItem(cust1.FirstName);
            singleRow.SubItems.Add(cust1.LastName);
            singleRow.SubItems.Add(cust1.PhoneNum);
            singleRow.SubItems.Add(cust1.InsuranceNum);

            CustomerListView.Items.Add(singleRow);
        }

        private void DeleteUserButton_Click(object sender, EventArgs e)
        {
            if (CustomerListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = CustomerListView.SelectedItems[0];
                string firstName = selectedItem.SubItems[0].Text;
                string lastName = selectedItem.SubItems[1].Text;
                string phoneNum = selectedItem.SubItems[2].Text;
                string insurNum = selectedItem.SubItems[3].Text;
                // Remove from the list
                var customerToRemove = CustomerList.Customers.FirstOrDefault(c => c.FirstName == firstName && c.LastName == lastName && c.PhoneNum == phoneNum && c.InsuranceNum == insurNum);
                if (customerToRemove != null)
                {
                    CustomerList.RemoveFromList(customerToRemove);
                    // Remove from the ListView
                    CustomerListView.Items.Remove(selectedItem);
                }
                else
                {
                    MessageBox.Show("Selected customer not found in the list.");
                }

            }
            else
            {
                MessageBox.Show("Please select a customer to delete.");
            }
        }

        private void CustomerListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CustomerListView_DoubleClick(object sender, EventArgs e)
        {
            ListViewItem selectedItem = CustomerListView.SelectedItems[0];
            string firstName = selectedItem.SubItems[0].Text;
            string lastName = selectedItem.SubItems[1].Text;
            string phoneNum = selectedItem.SubItems[2].Text;
            string insurNum = selectedItem.SubItems[3].Text;
            MessageBox.Show($"First Name: {firstName}\nLast Name: {lastName}\nPhone Number: {phoneNum}\nInsurance Number: {insurNum}", "Customer Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowCustListButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(string.Join("\n", CustomerList.Customers.Select(c => $"{c.FirstName} {c.LastName} - {c.PhoneNum} - {c.InsuranceNum}")), "Customer List", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

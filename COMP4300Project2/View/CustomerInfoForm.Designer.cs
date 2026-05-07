namespace COMP4300Project2.View
{
    partial class CustomerInfoForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            CreateNewUserButton = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            FirstnameTextBox = new TextBox();
            LastnameTextBox = new TextBox();
            PhoneNumTextBox = new TextBox();
            InsNumTextBox = new TextBox();
            CustomerListView = new ListView();
            FirstnameHeader = new ColumnHeader();
            LastnameHeader = new ColumnHeader();
            PhoneNumHeader = new ColumnHeader();
            InsurNumHeader = new ColumnHeader();
            DeleteUserButton = new Button();
            CustomerListViewLabel = new Label();
            ShowCustListButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(131, 374);
            label1.Name = "label1";
            label1.Size = new Size(657, 106);
            label1.TabIndex = 1;
            label1.Text = "To do for Damian";
            // 
            // CreateNewUserButton
            // 
            CreateNewUserButton.Location = new Point(185, 168);
            CreateNewUserButton.Name = "CreateNewUserButton";
            CreateNewUserButton.Size = new Size(127, 69);
            CreateNewUserButton.TabIndex = 3;
            CreateNewUserButton.Text = "Create New Customer";
            CreateNewUserButton.UseVisualStyleBackColor = true;
            CreateNewUserButton.Click += CreateNewUserButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 29);
            label2.Name = "label2";
            label2.Size = new Size(116, 20);
            label2.TabIndex = 4;
            label2.Text = "Insert Firstname:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 101);
            label3.Name = "label3";
            label3.Size = new Size(115, 20);
            label3.TabIndex = 5;
            label3.Text = "Insert Lastname:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 175);
            label4.Name = "label4";
            label4.Size = new Size(111, 20);
            label4.TabIndex = 6;
            label4.Text = "Phone Number:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 245);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 7;
            label5.Text = "Insurance:";
            // 
            // FirstnameTextBox
            // 
            FirstnameTextBox.Location = new Point(26, 52);
            FirstnameTextBox.Name = "FirstnameTextBox";
            FirstnameTextBox.Size = new Size(125, 27);
            FirstnameTextBox.TabIndex = 8;
            // 
            // LastnameTextBox
            // 
            LastnameTextBox.Location = new Point(26, 124);
            LastnameTextBox.Name = "LastnameTextBox";
            LastnameTextBox.Size = new Size(125, 27);
            LastnameTextBox.TabIndex = 9;
            // 
            // PhoneNumTextBox
            // 
            PhoneNumTextBox.Location = new Point(26, 198);
            PhoneNumTextBox.Name = "PhoneNumTextBox";
            PhoneNumTextBox.Size = new Size(125, 27);
            PhoneNumTextBox.TabIndex = 10;
            // 
            // InsNumTextBox
            // 
            InsNumTextBox.Location = new Point(26, 268);
            InsNumTextBox.Name = "InsNumTextBox";
            InsNumTextBox.Size = new Size(125, 27);
            InsNumTextBox.TabIndex = 11;
            // 
            // CustomerListView
            // 
            CustomerListView.Columns.AddRange(new ColumnHeader[] { FirstnameHeader, LastnameHeader, PhoneNumHeader, InsurNumHeader });
            CustomerListView.FullRowSelect = true;
            CustomerListView.Location = new Point(365, 52);
            CustomerListView.Name = "CustomerListView";
            CustomerListView.Size = new Size(520, 266);
            CustomerListView.TabIndex = 12;
            CustomerListView.UseCompatibleStateImageBehavior = false;
            CustomerListView.View = System.Windows.Forms.View.Details;
            CustomerListView.SelectedIndexChanged += CustomerListView_SelectedIndexChanged;
            CustomerListView.DoubleClick += CustomerListView_DoubleClick;
            // 
            // FirstnameHeader
            // 
            FirstnameHeader.Text = "Firstname";
            FirstnameHeader.Width = 150;
            // 
            // LastnameHeader
            // 
            LastnameHeader.Text = "Lastname";
            LastnameHeader.Width = 110;
            // 
            // PhoneNumHeader
            // 
            PhoneNumHeader.Text = "Phone number";
            PhoneNumHeader.Width = 150;
            // 
            // InsurNumHeader
            // 
            InsurNumHeader.Text = "Insurance Number";
            InsurNumHeader.Width = 100;
            // 
            // DeleteUserButton
            // 
            DeleteUserButton.Location = new Point(185, 243);
            DeleteUserButton.Name = "DeleteUserButton";
            DeleteUserButton.Size = new Size(127, 52);
            DeleteUserButton.TabIndex = 14;
            DeleteUserButton.Text = "Delete User";
            DeleteUserButton.UseVisualStyleBackColor = true;
            DeleteUserButton.Click += DeleteUserButton_Click;
            // 
            // CustomerListViewLabel
            // 
            CustomerListViewLabel.AutoSize = true;
            CustomerListViewLabel.Location = new Point(365, 29);
            CustomerListViewLabel.Name = "CustomerListViewLabel";
            CustomerListViewLabel.Size = new Size(81, 20);
            CustomerListViewLabel.TabIndex = 15;
            CustomerListViewLabel.Text = "Customers:";
            // 
            // ShowCustListButton
            // 
            ShowCustListButton.Location = new Point(345, 507);
            ShowCustListButton.Name = "ShowCustListButton";
            ShowCustListButton.Size = new Size(203, 40);
            ShowCustListButton.TabIndex = 16;
            ShowCustListButton.Text = "Show Full Customer List";
            ShowCustListButton.UseVisualStyleBackColor = true;
            ShowCustListButton.Click += ShowCustListButton_Click;
            // 
            // CustomerInfoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(ShowCustListButton);
            Controls.Add(CustomerListViewLabel);
            Controls.Add(DeleteUserButton);
            Controls.Add(CustomerListView);
            Controls.Add(InsNumTextBox);
            Controls.Add(PhoneNumTextBox);
            Controls.Add(LastnameTextBox);
            Controls.Add(FirstnameTextBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(CreateNewUserButton);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CustomerInfoForm";
            Text = "Customer Information";
            Load += CustomerInfoForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button CreateNewUserButton;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox FirstnameTextBox;
        private TextBox LastnameTextBox;
        private TextBox PhoneNumTextBox;
        private TextBox InsNumTextBox;
        private ListView CustomerListView;
        private Button DeleteUserButton;
        private ColumnHeader FirstnameHeader;
        private ColumnHeader LastnameHeader;
        private ColumnHeader PhoneNumHeader;
        private ColumnHeader InsurNumHeader;
        private Label CustomerListViewLabel;
        private Button ShowCustListButton;
    }
}
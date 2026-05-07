namespace COMP4300Project2.View
{
    partial class MainMenuForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            greetingLbl = new Label();
            exitBtn = new Button();
            rentalBtn = new Button();
            customerInfoBtn = new Button();
            vehicleDbBtn = new Button();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            infoMenu = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // greetingLbl
            // 
            greetingLbl.AutoSize = true;
            greetingLbl.Font = new Font("Ebrima", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            greetingLbl.Location = new Point(406, 18);
            greetingLbl.Name = "greetingLbl";
            greetingLbl.Size = new Size(319, 47);
            greetingLbl.TabIndex = 0;
            greetingLbl.Text = "Car Rental Service";
            // 
            // exitBtn
            // 
            exitBtn.Font = new Font("Gadugi", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitBtn.Location = new Point(468, 497);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(193, 67);
            exitBtn.TabIndex = 1;
            exitBtn.Text = "Exit";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Click += ExitBtn_Click;
            // 
            // rentalBtn
            // 
            rentalBtn.Font = new Font("Gadugi", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rentalBtn.Location = new Point(468, 325);
            rentalBtn.Name = "rentalBtn";
            rentalBtn.Size = new Size(193, 67);
            rentalBtn.TabIndex = 2;
            rentalBtn.Text = "Rent a Vehicle Today!";
            rentalBtn.UseVisualStyleBackColor = true;
            rentalBtn.Click += RentalBtn_Click;
            // 
            // customerInfoBtn
            // 
            customerInfoBtn.Font = new Font("Gadugi", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            customerInfoBtn.Location = new Point(289, 208);
            customerInfoBtn.Name = "customerInfoBtn";
            customerInfoBtn.Size = new Size(193, 67);
            customerInfoBtn.TabIndex = 3;
            customerInfoBtn.Text = "Submit Your Information Here";
            customerInfoBtn.UseVisualStyleBackColor = true;
            customerInfoBtn.Click += CustomerInfoBtn_Click;
            // 
            // vehicleDbBtn
            // 
            vehicleDbBtn.Font = new Font("Gadugi", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            vehicleDbBtn.Location = new Point(645, 208);
            vehicleDbBtn.Name = "vehicleDbBtn";
            vehicleDbBtn.Size = new Size(193, 67);
            vehicleDbBtn.TabIndex = 4;
            vehicleDbBtn.Text = "Our Vehicle Database";
            vehicleDbBtn.UseVisualStyleBackColor = true;
            vehicleDbBtn.Click += VehicleDbBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Ebrima", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(501, 71);
            label1.Name = "label1";
            label1.Size = new Size(130, 21);
            label1.TabIndex = 5;
            label1.Text = "(Name Pending?)";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { infoMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1162, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // infoMenu
            // 
            infoMenu.Name = "infoMenu";
            infoMenu.Size = new Size(40, 20);
            infoMenu.Text = "Info";
            infoMenu.Click += InfoBtn_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1162, 614);
            Controls.Add(label1);
            Controls.Add(vehicleDbBtn);
            Controls.Add(customerInfoBtn);
            Controls.Add(rentalBtn);
            Controls.Add(exitBtn);
            Controls.Add(greetingLbl);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainMenuForm";
            Text = "Car Rental Service Main Menu";
            Load += MainMenuForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label greetingLbl;
        private Button exitBtn;
        private Button rentalBtn;
        private Button customerInfoBtn;
        private Button vehicleDbBtn;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem infoMenu;
    }
}

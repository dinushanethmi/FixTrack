namespace FixTrack
{
    partial class Dashboard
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnInvoices = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnRepairs = new System.Windows.Forms.Button();
            this.btnDevices = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblUserFullName = new System.Windows.Forms.Label();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblWelcomeDescription = new System.Windows.Forms.Label();
            this.pnlTotalCustomers = new System.Windows.Forms.Panel();
            this.pnlCustomerIndicator = new System.Windows.Forms.Panel();
            this.lblCustomerCount = new System.Windows.Forms.Label();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.pnlActiveRepairs = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblActiveCount = new System.Windows.Forms.Label();
            this.pnlCompletedRepairs = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCompletedTitle = new System.Windows.Forms.Label();
            this.pnlPendingRepairs = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblPendingTitle = new System.Windows.Forms.Label();
            this.pnlRecentRepairs = new System.Windows.Forms.Panel();
            this.dgvRecentRepairs = new System.Windows.Forms.DataGridView();
            this.colJobID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnNewRepair = new System.Windows.Forms.Button();
            this.lblRecentRepairs = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            this.pnlTotalCustomers.SuspendLayout();
            this.pnlActiveRepairs.SuspendLayout();
            this.pnlCompletedRepairs.SuspendLayout();
            this.pnlPendingRepairs.SuspendLayout();
            this.pnlRecentRepairs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentRepairs)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnInvoices);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnInventory);
            this.pnlSidebar.Controls.Add(this.btnRepairs);
            this.pnlSidebar.Controls.Add(this.btnDevices);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(270, 653);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Red;
            this.btnLogout.Location = new System.Drawing.Point(12, 561);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(220, 45);
            this.btnLogout.TabIndex = 12;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnInvoices
            // 
            this.btnInvoices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInvoices.FlatAppearance.BorderSize = 0;
            this.btnInvoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInvoices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoices.ForeColor = System.Drawing.SystemColors.Control;
            this.btnInvoices.Location = new System.Drawing.Point(12, 459);
            this.btnInvoices.Name = "btnInvoices";
            this.btnInvoices.Size = new System.Drawing.Size(220, 45);
            this.btnInvoices.TabIndex = 11;
            this.btnInvoices.Text = "Invoices";
            this.btnInvoices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInvoices.UseVisualStyleBackColor = true;
            // 
            // btnReports
            // 
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.SystemColors.Control;
            this.btnReports.Location = new System.Drawing.Point(12, 510);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(220, 45);
            this.btnReports.TabIndex = 10;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = true;
            // 
            // btnInventory
            // 
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventory.ForeColor = System.Drawing.SystemColors.Control;
            this.btnInventory.Location = new System.Drawing.Point(12, 408);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(220, 45);
            this.btnInventory.TabIndex = 9;
            this.btnInventory.Text = "Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.UseVisualStyleBackColor = true;
            // 
            // btnRepairs
            // 
            this.btnRepairs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepairs.FlatAppearance.BorderSize = 0;
            this.btnRepairs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepairs.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRepairs.ForeColor = System.Drawing.SystemColors.Control;
            this.btnRepairs.Location = new System.Drawing.Point(12, 350);
            this.btnRepairs.Name = "btnRepairs";
            this.btnRepairs.Size = new System.Drawing.Size(220, 45);
            this.btnRepairs.TabIndex = 8;
            this.btnRepairs.Text = "\tRepair Jobs";
            this.btnRepairs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRepairs.UseVisualStyleBackColor = true;
            this.btnRepairs.Click += new System.EventHandler(this.btnRepairs_Click);
            // 
            // btnDevices
            // 
            this.btnDevices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDevices.FlatAppearance.BorderSize = 0;
            this.btnDevices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDevices.ForeColor = System.Drawing.SystemColors.Control;
            this.btnDevices.Location = new System.Drawing.Point(12, 283);
            this.btnDevices.Name = "btnDevices";
            this.btnDevices.Size = new System.Drawing.Size(220, 45);
            this.btnDevices.TabIndex = 7;
            this.btnDevices.Text = "Devices";
            this.btnDevices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDevices.UseVisualStyleBackColor = true;
            this.btnDevices.Click += new System.EventHandler(this.btnDevices_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomers.ForeColor = System.Drawing.SystemColors.Control;
            this.btnCustomers.Location = new System.Drawing.Point(12, 213);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(220, 45);
            this.btnCustomers.TabIndex = 6;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.SystemColors.Window;
            this.btnDashboard.Location = new System.Drawing.Point(10, 130);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(220, 45);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.SystemColors.Control;
            this.lblBrand.Location = new System.Drawing.Point(48, 31);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(146, 45);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "FixTrack";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.pnlProfile);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.pnlHeader.Location = new System.Drawing.Point(270, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(812, 70);
            this.pnlHeader.TabIndex = 1;
            // 
            // pnlProfile
            // 
            this.pnlProfile.Controls.Add(this.lblUsername);
            this.pnlProfile.Controls.Add(this.lblUserFullName);
            this.pnlProfile.Controls.Add(this.lblAvatar);
            this.pnlProfile.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlProfile.Location = new System.Drawing.Point(562, 0);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Size = new System.Drawing.Size(250, 70);
            this.pnlProfile.TabIndex = 1;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblUsername.Location = new System.Drawing.Point(77, 34);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(87, 20);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "@username";
            // 
            // lblUserFullName
            // 
            this.lblUserFullName.AutoSize = true;
            this.lblUserFullName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserFullName.Location = new System.Drawing.Point(77, 9);
            this.lblUserFullName.Name = "lblUserFullName";
            this.lblUserFullName.Size = new System.Drawing.Size(97, 25);
            this.lblUserFullName.TabIndex = 1;
            this.lblUserFullName.Text = "Full Name";
            // 
            // lblAvatar
            // 
            this.lblAvatar.AutoSize = true;
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblAvatar.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblAvatar.Location = new System.Drawing.Point(10, 12);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(44, 45);
            this.lblAvatar.TabIndex = 0;
            this.lblAvatar.Text = "D";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.lblPageTitle.Location = new System.Drawing.Point(19, 9);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(229, 54);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.lblWelcome.Location = new System.Drawing.Point(291, 109);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(231, 41);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome back!";
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            // 
            // lblWelcomeDescription
            // 
            this.lblWelcomeDescription.AutoSize = true;
            this.lblWelcomeDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblWelcomeDescription.Location = new System.Drawing.Point(294, 152);
            this.lblWelcomeDescription.Name = "lblWelcomeDescription";
            this.lblWelcomeDescription.Size = new System.Drawing.Size(350, 23);
            this.lblWelcomeDescription.TabIndex = 3;
            this.lblWelcomeDescription.Text = "Here\'s what\'s happening in your repair shop.";
            this.lblWelcomeDescription.Click += new System.EventHandler(this.lblWelcomeDescription_Click);
            // 
            // pnlTotalCustomers
            // 
            this.pnlTotalCustomers.BackColor = System.Drawing.Color.White;
            this.pnlTotalCustomers.Controls.Add(this.pnlCustomerIndicator);
            this.pnlTotalCustomers.Controls.Add(this.lblCustomerCount);
            this.pnlTotalCustomers.Controls.Add(this.lblCustomerTitle);
            this.pnlTotalCustomers.Location = new System.Drawing.Point(290, 200);
            this.pnlTotalCustomers.Name = "pnlTotalCustomers";
            this.pnlTotalCustomers.Size = new System.Drawing.Size(180, 130);
            this.pnlTotalCustomers.TabIndex = 4;
            // 
            // pnlCustomerIndicator
            // 
            this.pnlCustomerIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlCustomerIndicator.Location = new System.Drawing.Point(15, 15);
            this.pnlCustomerIndicator.Name = "pnlCustomerIndicator";
            this.pnlCustomerIndicator.Size = new System.Drawing.Size(30, 5);
            this.pnlCustomerIndicator.TabIndex = 2;
            // 
            // lblCustomerCount
            // 
            this.lblCustomerCount.AutoSize = true;
            this.lblCustomerCount.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.lblCustomerCount.Location = new System.Drawing.Point(15, 60);
            this.lblCustomerCount.Name = "lblCustomerCount";
            this.lblCustomerCount.Size = new System.Drawing.Size(58, 67);
            this.lblCustomerCount.TabIndex = 1;
            this.lblCustomerCount.Text = "0";
            // 
            // lblCustomerTitle
            // 
            this.lblCustomerTitle.AutoSize = true;
            this.lblCustomerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustomerTitle.Location = new System.Drawing.Point(15, 35);
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Size = new System.Drawing.Size(132, 23);
            this.lblCustomerTitle.TabIndex = 0;
            this.lblCustomerTitle.Text = "Total Customers";
            // 
            // pnlActiveRepairs
            // 
            this.pnlActiveRepairs.BackColor = System.Drawing.Color.White;
            this.pnlActiveRepairs.Controls.Add(this.panel2);
            this.pnlActiveRepairs.Controls.Add(this.label1);
            this.pnlActiveRepairs.Controls.Add(this.lblActiveCount);
            this.pnlActiveRepairs.Location = new System.Drawing.Point(491, 200);
            this.pnlActiveRepairs.Name = "pnlActiveRepairs";
            this.pnlActiveRepairs.Size = new System.Drawing.Size(180, 130);
            this.pnlActiveRepairs.TabIndex = 5;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.panel2.Location = new System.Drawing.Point(15, 15);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(30, 5);
            this.panel2.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.label1.Location = new System.Drawing.Point(15, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 67);
            this.label1.TabIndex = 1;
            this.label1.Text = "0";
            // 
            // lblActiveCount
            // 
            this.lblActiveCount.AutoSize = true;
            this.lblActiveCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblActiveCount.Location = new System.Drawing.Point(15, 35);
            this.lblActiveCount.Name = "lblActiveCount";
            this.lblActiveCount.Size = new System.Drawing.Size(116, 23);
            this.lblActiveCount.TabIndex = 0;
            this.lblActiveCount.Text = "Active Repairs";
            // 
            // pnlCompletedRepairs
            // 
            this.pnlCompletedRepairs.BackColor = System.Drawing.Color.White;
            this.pnlCompletedRepairs.Controls.Add(this.panel4);
            this.pnlCompletedRepairs.Controls.Add(this.label3);
            this.pnlCompletedRepairs.Controls.Add(this.lblCompletedTitle);
            this.pnlCompletedRepairs.Location = new System.Drawing.Point(691, 200);
            this.pnlCompletedRepairs.Name = "pnlCompletedRepairs";
            this.pnlCompletedRepairs.Size = new System.Drawing.Size(180, 130);
            this.pnlCompletedRepairs.TabIndex = 6;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.panel4.Location = new System.Drawing.Point(15, 15);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(30, 5);
            this.panel4.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.label3.Location = new System.Drawing.Point(15, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 67);
            this.label3.TabIndex = 1;
            this.label3.Text = "0";
            // 
            // lblCompletedTitle
            // 
            this.lblCompletedTitle.AutoSize = true;
            this.lblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCompletedTitle.Location = new System.Drawing.Point(15, 35);
            this.lblCompletedTitle.Name = "lblCompletedTitle";
            this.lblCompletedTitle.Size = new System.Drawing.Size(154, 23);
            this.lblCompletedTitle.TabIndex = 0;
            this.lblCompletedTitle.Text = "Completed Repairs";
            this.lblCompletedTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlPendingRepairs
            // 
            this.pnlPendingRepairs.BackColor = System.Drawing.Color.White;
            this.pnlPendingRepairs.Controls.Add(this.panel6);
            this.pnlPendingRepairs.Controls.Add(this.label5);
            this.pnlPendingRepairs.Controls.Add(this.lblPendingTitle);
            this.pnlPendingRepairs.Location = new System.Drawing.Point(890, 200);
            this.pnlPendingRepairs.Name = "pnlPendingRepairs";
            this.pnlPendingRepairs.Size = new System.Drawing.Size(180, 130);
            this.pnlPendingRepairs.TabIndex = 7;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.panel6.Location = new System.Drawing.Point(15, 15);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(30, 5);
            this.panel6.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.label5.Location = new System.Drawing.Point(15, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 67);
            this.label5.TabIndex = 1;
            this.label5.Text = "0";
            // 
            // lblPendingTitle
            // 
            this.lblPendingTitle.AutoSize = true;
            this.lblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPendingTitle.Location = new System.Drawing.Point(15, 35);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.Size = new System.Drawing.Size(132, 23);
            this.lblPendingTitle.TabIndex = 0;
            this.lblPendingTitle.Text = "Pending Repairs";
            // 
            // pnlRecentRepairs
            // 
            this.pnlRecentRepairs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRecentRepairs.BackColor = System.Drawing.Color.White;
            this.pnlRecentRepairs.Controls.Add(this.dgvRecentRepairs);
            this.pnlRecentRepairs.Controls.Add(this.btnNewRepair);
            this.pnlRecentRepairs.Controls.Add(this.lblRecentRepairs);
            this.pnlRecentRepairs.Location = new System.Drawing.Point(290, 350);
            this.pnlRecentRepairs.Name = "pnlRecentRepairs";
            this.pnlRecentRepairs.Size = new System.Drawing.Size(780, 280);
            this.pnlRecentRepairs.TabIndex = 8;
            // 
            // dgvRecentRepairs
            // 
            this.dgvRecentRepairs.AllowUserToAddRows = false;
            this.dgvRecentRepairs.AllowUserToDeleteRows = false;
            this.dgvRecentRepairs.AllowUserToResizeRows = false;
            this.dgvRecentRepairs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentRepairs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentRepairs.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentRepairs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentRepairs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRecentRepairs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRecentRepairs.ColumnHeadersHeight = 40;
            this.dgvRecentRepairs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecentRepairs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colJobID,
            this.colCustomer,
            this.colDevice,
            this.colDate,
            this.colStatus});
            this.dgvRecentRepairs.EnableHeadersVisualStyles = false;
            this.dgvRecentRepairs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvRecentRepairs.Location = new System.Drawing.Point(15, 65);
            this.dgvRecentRepairs.MultiSelect = false;
            this.dgvRecentRepairs.Name = "dgvRecentRepairs";
            this.dgvRecentRepairs.ReadOnly = true;
            this.dgvRecentRepairs.RowHeadersVisible = false;
            this.dgvRecentRepairs.RowHeadersWidth = 51;
            this.dgvRecentRepairs.RowTemplate.Height = 24;
            this.dgvRecentRepairs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentRepairs.Size = new System.Drawing.Size(750, 200);
            this.dgvRecentRepairs.TabIndex = 2;
            // 
            // colJobID
            // 
            this.colJobID.HeaderText = "Job ID";
            this.colJobID.MinimumWidth = 6;
            this.colJobID.Name = "colJobID";
            this.colJobID.ReadOnly = true;
            // 
            // colCustomer
            // 
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.MinimumWidth = 6;
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            // 
            // colDevice
            // 
            this.colDevice.HeaderText = "Device";
            this.colDevice.MinimumWidth = 6;
            this.colDevice.Name = "colDevice";
            this.colDevice.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // btnNewRepair
            // 
            this.btnNewRepair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewRepair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnNewRepair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewRepair.FlatAppearance.BorderSize = 0;
            this.btnNewRepair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewRepair.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewRepair.ForeColor = System.Drawing.Color.White;
            this.btnNewRepair.Location = new System.Drawing.Point(625, 15);
            this.btnNewRepair.Name = "btnNewRepair";
            this.btnNewRepair.Size = new System.Drawing.Size(140, 35);
            this.btnNewRepair.TabIndex = 1;
            this.btnNewRepair.Text = "+ New Repair";
            this.btnNewRepair.UseVisualStyleBackColor = false;
            // 
            // lblRecentRepairs
            // 
            this.lblRecentRepairs.AutoSize = true;
            this.lblRecentRepairs.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentRepairs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(62)))));
            this.lblRecentRepairs.Location = new System.Drawing.Point(15, 15);
            this.lblRecentRepairs.Name = "lblRecentRepairs";
            this.lblRecentRepairs.Size = new System.Drawing.Size(262, 38);
            this.lblRecentRepairs.TabIndex = 0;
            this.lblRecentRepairs.Text = "Recent Repair Jobs";
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1082, 653);
            this.pnlContent.TabIndex = 9;
            this.pnlContent.Visible = false;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.pnlRecentRepairs);
            this.Controls.Add(this.pnlPendingRepairs);
            this.Controls.Add(this.pnlCompletedRepairs);
            this.Controls.Add(this.pnlActiveRepairs);
            this.Controls.Add(this.pnlTotalCustomers);
            this.Controls.Add(this.lblWelcomeDescription);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Location = new System.Drawing.Point(30, 165);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FixTrack - Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlProfile.ResumeLayout(false);
            this.pnlProfile.PerformLayout();
            this.pnlTotalCustomers.ResumeLayout(false);
            this.pnlTotalCustomers.PerformLayout();
            this.pnlActiveRepairs.ResumeLayout(false);
            this.pnlActiveRepairs.PerformLayout();
            this.pnlCompletedRepairs.ResumeLayout(false);
            this.pnlCompletedRepairs.PerformLayout();
            this.pnlPendingRepairs.ResumeLayout(false);
            this.pnlPendingRepairs.PerformLayout();
            this.pnlRecentRepairs.ResumeLayout(false);
            this.pnlRecentRepairs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentRepairs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnRepairs;
        private System.Windows.Forms.Button btnDevices;
        private System.Windows.Forms.Button btnInvoices;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblUserFullName;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblWelcomeDescription;
        private System.Windows.Forms.Panel pnlTotalCustomers;
        private System.Windows.Forms.Panel pnlCustomerIndicator;
        private System.Windows.Forms.Label lblCustomerCount;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.Panel pnlActiveRepairs;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblActiveCount;
        private System.Windows.Forms.Panel pnlCompletedRepairs;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCompletedTitle;
        private System.Windows.Forms.Panel pnlPendingRepairs;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Panel pnlRecentRepairs;
        private System.Windows.Forms.DataGridView dgvRecentRepairs;
        private System.Windows.Forms.Button btnNewRepair;
        private System.Windows.Forms.Label lblRecentRepairs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJobID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Panel pnlContent;
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace FixTrack
{
    public partial class Dashboard : Form
    {
        // ========================================
        // 01. VARIABLES
        // ========================================

        private int currentUserID;
        private string currentFullName;
        private string currentUsername;

        private readonly Color navy =
            Color.FromArgb(20, 35, 62);

        private readonly Color blue =
            Color.FromArgb(37, 99, 235);


        // ========================================
        // 02. CONSTRUCTORS
        // ========================================

        public Dashboard()
        {
            InitializeComponent();

            RoundButton(btnDashboard, 12);

            // Hide unused modules

            btnInventory.Visible = false;
            btnInvoices.Visible = false;
            btnReports.Visible = false;

            pnlContent.Visible = false;

            SetActiveButton(btnDashboard);

            // Configure Dashboard Table

            StyleRecentRepairs();

            // Connect New Repair Button

            btnNewRepair.Click -= btnNewRepair_Click;
            btnNewRepair.Click += btnNewRepair_Click;
        }

        public Dashboard(int userID, string fullName,
            string username) : this()
        {
            currentUserID = userID;
            currentFullName = fullName;
            currentUsername = username;

            lblWelcome.Text =
                "Welcome back, " + fullName + "!";

            lblUserFullName.Text = fullName;

            lblUsername.Text = "@" + username;

            lblAvatar.Text =
                string.IsNullOrWhiteSpace(fullName)
                ? "?"
                : fullName.Trim()
                    .Substring(0, 1).ToUpper();

            LoadDashboardCounts();
        }


        // ========================================
        // 03. ROUNDED BUTTON DESIGN
        // ========================================

        private void RoundButton(Button btn, int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(
                    0, 0, radius, radius, 180, 90);

                path.AddArc(
                    btn.Width - radius, 0,
                    radius, radius, 270, 90);

                path.AddArc(
                    btn.Width - radius,
                    btn.Height - radius,
                    radius, radius, 0, 90);

                path.AddArc(
                    0, btn.Height - radius,
                    radius, radius, 90, 90);

                path.CloseFigure();

                Region oldRegion = btn.Region;

                btn.Region = new Region(path);

                if (oldRegion != null)
                    oldRegion.Dispose();
            }
        }


        // ========================================
        // 04. LOAD DASHBOARD DATA
        // ========================================

        private void LoadDashboardCounts()
        {
            if (currentUserID <= 0)
                return;

            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    var repairs = db.RepairJobs.Where(
                        r => r.Device.Customer.UserID == currentUserID);

                    lblCustomerCount.Text = db.Customers
                        .Count(c => c.UserID == currentUserID)
                        .ToString();

                    label1.Text = repairs
                        .Count(r => r.Status == "In Progress")
                        .ToString();

                    label3.Text = repairs
                        .Count(r => r.Status == "Completed")
                        .ToString();

                    label5.Text = repairs
                        .Count(r => r.Status == "Pending")
                        .ToString();

                    LoadRecentRepairs(db);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load dashboard: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ========================================
        // 05. RECENT REPAIR JOBS
        // ========================================

        private void LoadRecentRepairs(
            FixTrackDataDataContext db)
        {
            var recentRepairs = db.RepairJobs
                .Where(r =>
                    r.Device.Customer.UserID
                    == currentUserID)
                .OrderByDescending(r => r.ReceivedDate)
                .ThenByDescending(r => r.RepairID)
                .Take(10)
                .Select(r => new
                {
                    r.RepairID,

                    CustomerName =
                        r.Device.Customer.FullName,

                    r.Device.Brand,

                    r.Device.Model,

                    r.ReceivedDate,

                    r.Status
                })
                .ToList();

            dgvRecentRepairs.Rows.Clear();

            foreach (var repair in recentRepairs)
            {
                int rowIndex =
                    dgvRecentRepairs.Rows.Add(
                        "JOB-" +
                        repair.RepairID.ToString("D3"),

                        repair.CustomerName,

                        repair.Brand + " " +
                        repair.Model,

                        repair.ReceivedDate
                            .ToString("dd MMM yyyy"),

                        repair.Status
                    );

                DataGridViewCell statusCell =
                    dgvRecentRepairs.Rows[rowIndex]
                    .Cells["colStatus"];

                // Completed Status

                if (repair.Status == "Completed")
                {
                    statusCell.Style.BackColor =
                        Color.FromArgb(220, 252, 231);

                    statusCell.Style.ForeColor =
                        Color.FromArgb(21, 128, 61);
                }

                // In Progress Status

                else if (repair.Status == "In Progress")
                {
                    statusCell.Style.BackColor =
                        Color.FromArgb(254, 243, 199);

                    statusCell.Style.ForeColor =
                        Color.FromArgb(180, 83, 9);
                }

                // Pending Status

                else
                {
                    statusCell.Style.BackColor =
                        Color.FromArgb(254, 226, 226);

                    statusCell.Style.ForeColor =
                        Color.FromArgb(185, 28, 28);
                }

                statusCell.Style.SelectionBackColor =
                    statusCell.Style.BackColor;

                statusCell.Style.SelectionForeColor =
                    statusCell.Style.ForeColor;

                statusCell.Style.Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold);
            }

            dgvRecentRepairs.ClearSelection();
        }


        // ========================================
        // 06. RECENT REPAIRS TABLE DESIGN
        // ========================================

        private void StyleRecentRepairs()
        {
            dgvRecentRepairs.ReadOnly = true;

            dgvRecentRepairs.AllowUserToAddRows = false;

            dgvRecentRepairs.AllowUserToDeleteRows = false;

            dgvRecentRepairs.AllowUserToResizeRows = false;

            dgvRecentRepairs.RowHeadersVisible = false;

            dgvRecentRepairs.MultiSelect = false;

            dgvRecentRepairs.BackgroundColor =
                Color.White;

            dgvRecentRepairs.BorderStyle =
                BorderStyle.None;

            dgvRecentRepairs.EnableHeadersVisualStyles =
                false;

            dgvRecentRepairs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecentRepairs.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRecentRepairs.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvRecentRepairs.GridColor =
                Color.FromArgb(226, 232, 240);

            // Header Style

            dgvRecentRepairs
                .ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(241, 245, 249);

            dgvRecentRepairs
                .ColumnHeadersDefaultCellStyle.ForeColor =
                navy;

            dgvRecentRepairs
                .ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvRecentRepairs
                .ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                .DisableResizing;

            dgvRecentRepairs.ColumnHeadersHeight = 40;

            // Row Style

            dgvRecentRepairs.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvRecentRepairs.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvRecentRepairs
                .DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvRecentRepairs
                .DefaultCellStyle.SelectionForeColor =
                navy;

            dgvRecentRepairs
                .AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvRecentRepairs.RowTemplate.Height = 42;
        }


        // ========================================
        // 07. ACTIVE SIDEBAR BUTTON
        // ========================================

        private void SetActiveButton(Button activeButton)
        {
            btnDashboard.BackColor = navy;
            btnCustomers.BackColor = navy;
            btnDevices.BackColor = navy;
            btnRepairs.BackColor = navy;

            activeButton.BackColor = blue;
        }


        // ========================================
        // 08. CLEAR PREVIOUS PAGE
        // ========================================

        private void ClearContent()
        {
            while (pnlContent.Controls.Count > 0)
            {
                pnlContent.Controls[0].Dispose();
            }
        }


        // ========================================
        // 09. OPEN MODULE
        // ========================================

        private void OpenModule(
            UserControl control,
            string pageTitle,
            Button activeButton)
        {
            ClearContent();

            control.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(control);

            pnlContent.Visible = true;

            pnlContent.BringToFront();

            lblPageTitle.Text = pageTitle;

            SetActiveButton(activeButton);
        }


        // ========================================
        // 10. DASHBOARD NAVIGATION
        // ========================================

        private void btnDashboard_Click(
            object sender, EventArgs e)
        {
            ClearContent();

            pnlContent.Visible = false;

            lblPageTitle.Text = "Dashboard";

            SetActiveButton(btnDashboard);

            LoadDashboardCounts();
        }


        // ========================================
        // 11. CUSTOMERS NAVIGATION
        // ========================================

        private void btnCustomers_Click(
            object sender, EventArgs e)
        {
            OpenModule(
                new CustomersControl(currentUserID),
                "Customers",
                btnCustomers);
        }


        // ========================================
        // 12. DEVICES NAVIGATION
        // ========================================

        private void btnDevices_Click(
            object sender, EventArgs e)
        {
            OpenModule(
                new DevicesControl(currentUserID),
                "Devices",
                btnDevices);
        }


        // ========================================
        // 13. REPAIR JOBS NAVIGATION
        // ========================================

        private void btnRepairs_Click(
            object sender, EventArgs e)
        {
            OpenModule(
                new RepairJobsControl(currentUserID),
                "Repair Jobs",
                btnRepairs);
        }


        // ========================================
        // 14. NEW REPAIR BUTTON
        // ========================================

        private void btnNewRepair_Click(
            object sender, EventArgs e)
        {
            if (currentUserID <= 0)
                return;

            using (AddRepair form =
                new AddRepair(currentUserID, 0))
            {
                if (form.ShowDialog(this)
                    == DialogResult.OK)
                {
                    LoadDashboardCounts();
                }
            }
        }


        // ========================================
        // 15. LOGOUT BUTTON
        // ========================================

        private void btnLogout_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }


        // ========================================
        // 16. EXISTING DESIGNER EVENTS
        // ========================================

        private void lblWelcome_Click(
            object sender, EventArgs e)
        {

        }

        private void lblWelcomeDescription_Click(
            object sender, EventArgs e)
        {

        }
    }
}

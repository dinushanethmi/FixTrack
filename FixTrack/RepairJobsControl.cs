using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FixTrack
{
    public partial class RepairJobsControl : UserControl
    {
        private int userID;
        private DataGridView grid;
        private TextBox search;
        public RepairJobsControl()
        {
            InitializeComponent();
            Controls.Clear();
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10);
            Size = new Size(810, 580);
            Controls.Add(new Label { Text = "Repair Job Management", AutoSize = true, Location = new Point(20, 15), Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(20, 35, 62) });
            Controls.Add(new Label { Text = "Track repair jobs, status and costs.", AutoSize = true, Location = new Point(20, 55) });
            var panel = new Panel { Location = new Point(20, 90), Size = new Size(770, 470), BackColor = Color.White, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(panel);
            panel.Controls.Add(new Label { Text = "Search customer, device or status:", Location = new Point(15, 8), AutoSize = true });
            search = new TextBox { Location = new Point(15, 30), Width = 300 };
            panel.Controls.Add(search);
            var add = new Button { Text = "+ New Repair", Location = new Point(585, 15), Size = new Size(170, 38), Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            add.FlatAppearance.BorderSize = 0; panel.Controls.Add(add);
            grid = new DataGridView { Location = new Point(15, 75), Size = new Size(740, 380), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 62);
            grid.RowTemplate.Height = 40;
            grid.Columns.Add("ID", "ID"); grid.Columns.Add("Customer", "Customer"); grid.Columns.Add("Device", "Device"); grid.Columns.Add("Status", "Status"); grid.Columns.Add("Cost", "Cost (LKR)"); grid.Columns.Add("Date", "Received");
            foreach (string action in new[] { "Edit", "Delete" }) grid.Columns.Add(new DataGridViewButtonColumn { Name = action, HeaderText = action, Text = action, UseColumnTextForButtonValue = true, FlatStyle = FlatStyle.Flat });
            grid.Columns[0].FillWeight = 35;
            panel.Controls.Add(grid);
            search.TextChanged += (s, e) => LoadRepairs(); add.Click += (s, e) => OpenRepair(0); grid.CellContentClick += GridClick;
        }
        public RepairJobsControl(int userID) : this() { this.userID = userID; LoadRepairs(); }
        private void RepairJobsControl_Load(object sender, EventArgs e) { }
        private void LoadRepairs()
        {
            if (userID <= 0) return;
            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    string q = search.Text.Trim();
                    var rows = db.RepairJobs.Where(r => r.Device.Customer.UserID == userID);
                    if (q != "") rows = rows.Where(r => r.Device.Customer.FullName.Contains(q) || r.Device.Brand.Contains(q) || r.Device.Model.Contains(q) || r.Status.Contains(q) || r.IssueDescription.Contains(q));
                    var data = rows.OrderByDescending(r => r.RepairID).Select(r => new { r.RepairID, r.Device.Customer.FullName, r.Device.Brand, r.Device.Model, r.Status, r.RepairCost, r.ReceivedDate }).ToList();
                    grid.Rows.Clear();
                    foreach (var r in data) grid.Rows.Add(r.RepairID, r.FullName, r.Brand + " " + r.Model, r.Status, r.RepairCost.ToString("N2"), r.ReceivedDate.ToString("dd MMM yyyy"));
                    grid.ClearSelection();
                }
            }
            catch (Exception ex) { MessageBox.Show("Load failed: " + ex.Message); }
        }
        private void OpenRepair(int id)
        {
            if (userID <= 0) return;
            using (var form = new AddRepair(userID, id)) if (form.ShowDialog(this) == DialogResult.OK) LoadRepairs();
        }
        private void GridClick(object sender, DataGridViewCellEventArgs e)
        {
            if (userID <= 0 || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string action = grid.Columns[e.ColumnIndex].Name;
            if (action != "Edit" && action != "Delete") return;
            int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["ID"].Value);
            if (action == "Edit") { OpenRepair(id); return; }
            if (MessageBox.Show("Delete this repair job?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    var job = db.RepairJobs.FirstOrDefault(r => r.RepairID == id && r.Device.Customer.UserID == userID);
                    if (job == null) { MessageBox.Show("Repair not found."); return; }
                    db.RepairJobs.DeleteOnSubmit(job); db.SubmitChanges();
                }
                LoadRepairs();
            }
            catch (Exception ex) { MessageBox.Show("Delete failed: " + ex.Message); }
        }
    }
}

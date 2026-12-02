using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FixTrack
{
    public partial class AddRepair : Form
    {
        private int userID, repairID;
        private ComboBox device, status;
        private TextBox issue;
        private NumericUpDown cost;
        private Button save;
        private Label heading;
        public AddRepair()
        {
            InitializeComponent(); Controls.Clear();
            Text = "FixTrack - Add Repair"; ClientSize = new Size(520, 420);
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; BackColor = Color.White; Font = new Font("Segoe UI", 10);
            heading = new Label { Text = "New Repair Job", Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(20, 35, 62), ForeColor = Color.White, Font = new Font("Segoe UI", 20, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            Controls.Add(heading);
            device = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            issue = new TextBox { Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.Vertical };
            status = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            status.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" }); status.SelectedIndex = 0;
            cost = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = 9999999999.99M, ThousandsSeparator = true };
            AddField("Customer / Device *", device, 78, 30);
            AddField("Issue Description *", issue, 138, 65);
            AddField("Status", status, 233, 30);
            AddField("Repair Cost (LKR)", cost, 293, 30);
            save = new Button { Text = "SAVE REPAIR", Location = new Point(180, 365), Size = new Size(310, 38), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.FlatAppearance.BorderSize = 0; save.Click += SaveRepair;
            var cancel = new Button { Text = "Cancel", Location = new Point(25, 365), Size = new Size(140, 38), DialogResult = DialogResult.Cancel };
            Controls.Add(save); Controls.Add(cancel); CancelButton = cancel;
        }
        public AddRepair(int userID, int repairID = 0) : this()
        {
            this.userID = userID; this.repairID = repairID;
            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    var devices = db.Devices.Where(d => d.Customer.UserID == userID).OrderBy(d => d.Customer.FullName).Select(d => new { d.DeviceID, d.Customer.FullName, d.Brand, d.Model }).ToList().Select(d => new { d.DeviceID, Title = d.FullName + " - " + d.Brand + " " + d.Model + " (#" + d.DeviceID + ")" }).ToList();
                    device.DisplayMember = "Title"; device.ValueMember = "DeviceID"; device.DataSource = devices; device.SelectedIndex = -1;
                    if (devices.Count == 0) { save.Enabled = false; MessageBox.Show("Add a customer and device first."); return; }
                    if (repairID != 0)
                    {
                        var r = db.RepairJobs.FirstOrDefault(x => x.RepairID == repairID && x.Device.Customer.UserID == userID);
                        if (r == null) { save.Enabled = false; MessageBox.Show("Repair not found."); return; }
                        Text = "FixTrack - Edit Repair"; heading.Text = "Edit Repair Job"; save.Text = "UPDATE REPAIR";
                        device.SelectedValue = r.DeviceID; issue.Text = r.IssueDescription; status.SelectedItem = r.Status; cost.Value = r.RepairCost;
                    }
                }
            }
            catch (Exception ex) { save.Enabled = false; MessageBox.Show("Load failed: " + ex.Message); }
        }
        private void AddRepair_Load(object sender, EventArgs e) { }
        private void AddField(string title, Control input, int y, int height)
        {
            Controls.Add(new Label { Text = title, Location = new Point(25, y), AutoSize = true, ForeColor = Color.FromArgb(20, 35, 62) });
            input.Location = new Point(25, y + 23); input.Size = new Size(465, height); Controls.Add(input);
        }
        private void SaveRepair(object sender, EventArgs e)
        {
            if (userID <= 0 || !(device.SelectedValue is int) || status.SelectedItem == null || string.IsNullOrWhiteSpace(issue.Text)) { MessageBox.Show("Complete all required fields."); return; }
            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    int did = (int)device.SelectedValue;
                    if (!db.Devices.Any(d => d.DeviceID == did && d.Customer.UserID == userID)) { MessageBox.Show("Invalid device."); return; }
                    RepairJob job;
                    if (repairID == 0) job = new RepairJob { ReceivedDate = DateTime.Now };
                    else
                    {
                        job = db.RepairJobs.FirstOrDefault(r => r.RepairID == repairID && r.Device.Customer.UserID == userID);
                        if (job == null) { MessageBox.Show("Repair not found."); return; }
                    }
                    job.DeviceID = did; job.IssueDescription = issue.Text.Trim(); job.Status = status.SelectedItem.ToString(); job.RepairCost = cost.Value;
                    job.CompletedDate = job.Status == "Completed" ? (job.CompletedDate ?? DateTime.Now) : (DateTime?)null;
                    if (repairID == 0) db.RepairJobs.InsertOnSubmit(job);
                    db.SubmitChanges();
                }
                MessageBox.Show("Repair saved successfully!"); DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Save failed: " + ex.Message); }
        }
    }
}

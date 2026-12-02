
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace FixTrack
{
    public partial class DevicesControl : UserControl
    {
        // ========================================
        // 01. VARIABLES
        // ========================================

        private int userID;
        private DataGridView grid;
        private TextBox search;

        private readonly Color navy =
            Color.FromArgb(20, 35, 62);

        private readonly Color blue =
            Color.FromArgb(37, 99, 235);

        private readonly Color background =
            Color.FromArgb(241, 245, 249);


        // ========================================
        // 02. CONSTRUCTORS
        // ========================================

        public DevicesControl()
        {
            InitializeComponent();
            InitializeUI();
        }

        public DevicesControl(int userID) : this()
        {
            this.userID = userID;
            LoadDevices();
        }


        // ========================================
        // 03. USER CONTROL LOAD EVENT
        // ========================================

        private void DevicesControl_Load(
            object sender, EventArgs e)
        {

        }


        // ========================================
        // 04. CREATE USER INTERFACE
        // ========================================

        private void InitializeUI()
        {
            Controls.Clear();

            BackColor = background;
            Font = new Font("Segoe UI", 10);
            Size = new Size(810, 580);

            // Heading

            Label heading = new Label
            {
                Text = "Device Management",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            Controls.Add(heading);

            // Description

            Label description = new Label
            {
                Text = "Register and manage customer devices.",
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(20, 55)
            };

            Controls.Add(description);

            // Main Panel

            Panel panel = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(770, 470),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Controls.Add(panel);

            // Search TextBox

            search = new TextBox
            {
                Name = "txtSearch",
                Location = new Point(15, 22),
                Width = 320,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            panel.Controls.Add(search);

            SetPlaceholder(search,
                "Search customer, device or serial no...");

            // Add Device Button

            Button add = new Button
            {
                Name = "btnAddDevice",
                Text = "+ Add Device",
                Location = new Point(585, 15),
                Size = new Size(170, 38),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right,
                BackColor = blue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            add.FlatAppearance.BorderSize = 0;

            panel.Controls.Add(add);

            // DataGridView

            grid = new DataGridView
            {
                Name = "dgvDevices",
                Location = new Point(15, 75),
                Size = new Size(740, 380),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            panel.Controls.Add(grid);

            CreateColumns();
            StyleGrid();

            // Connect Events

            search.TextChanged += (s, e) => LoadDevices();

            add.Click += (s, e) => OpenDevice(0);

            grid.CellContentClick += GridClick;
        }


        // ========================================
        // 05. SEARCH PLACEHOLDER
        // ========================================

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            string lParam);

        private void SetPlaceholder(
            TextBox textBox, string text)
        {
            SendMessage(
                textBox.Handle,
                0x1501,
                IntPtr.Zero,
                text);
        }


        // ========================================
        // 06. CREATE TABLE COLUMNS
        // ========================================

        private void CreateColumns()
        {
            grid.Columns.Add("ID", "ID");
            grid.Columns.Add("Customer", "Customer");
            grid.Columns.Add("Type", "Type");
            grid.Columns.Add("Model", "Brand / Model");
            grid.Columns.Add("Serial", "Serial No.");

            DataGridViewButtonColumn edit =
                new DataGridViewButtonColumn
                {
                    Name = "Edit",
                    HeaderText = "Edit",
                    Text = "Edit",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat
                };

            DataGridViewButtonColumn delete =
                new DataGridViewButtonColumn
                {
                    Name = "Delete",
                    HeaderText = "Delete",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat
                };

            grid.Columns.Add(edit);
            grid.Columns.Add(delete);

            // Column Widths

            grid.Columns["ID"].FillWeight = 35;
            grid.Columns["Customer"].FillWeight = 120;
            grid.Columns["Type"].FillWeight = 90;
            grid.Columns["Model"].FillWeight = 150;
            grid.Columns["Serial"].FillWeight = 100;
            grid.Columns["Edit"].FillWeight = 55;
            grid.Columns["Delete"].FillWeight = 65;
        }


        // ========================================
        // 07. DATAGRIDVIEW STYLING
        // ========================================

        private void StyleGrid()
        {
            grid.EnableHeadersVisualStyles = false;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            grid.GridColor =
                Color.FromArgb(226, 232, 240);

            // Header Style

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                background;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                navy;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                .DisableResizing;

            grid.ColumnHeadersHeight = 40;

            // Row Style

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            grid.DefaultCellStyle.SelectionForeColor = navy;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            grid.RowTemplate.Height = 45;

            // Edit Button Style

            grid.Columns["Edit"].DefaultCellStyle.BackColor =
                Color.FromArgb(219, 234, 254);

            grid.Columns["Edit"].DefaultCellStyle.ForeColor =
                blue;

            grid.Columns["Edit"].DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            grid.Columns["Edit"].DefaultCellStyle
                .SelectionForeColor = blue;

            // Delete Button Style

            grid.Columns["Delete"].DefaultCellStyle.BackColor =
                Color.FromArgb(254, 226, 226);

            grid.Columns["Delete"].DefaultCellStyle.ForeColor =
                Color.FromArgb(220, 38, 38);

            grid.Columns["Delete"].DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(254, 226, 226);

            grid.Columns["Delete"].DefaultCellStyle
                .SelectionForeColor =
                Color.FromArgb(220, 38, 38);
        }


        // ========================================
        // 08. LOAD DEVICES AND LIVE SEARCH
        // ========================================

        private void LoadDevices()
        {
            if (userID <= 0)
                return;

            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    string query = search.Text.Trim();

                    var rows = db.Devices.Where(
                        d => d.Customer.UserID == userID);

                    if (!string.IsNullOrWhiteSpace(query))
                    {
                        rows = rows.Where(d =>
                            d.Customer.FullName.Contains(query) ||
                            d.DeviceType.Contains(query) ||
                            d.Brand.Contains(query) ||
                            d.Model.Contains(query) ||
                            (d.SerialNumber != null &&
                             d.SerialNumber.Contains(query)));
                    }

                    var data = rows
                        .OrderByDescending(d => d.DeviceID)
                        .Select(d => new
                        {
                            d.DeviceID,
                            d.Customer.FullName,
                            d.DeviceType,
                            d.Brand,
                            d.Model,
                            d.SerialNumber
                        })
                        .ToList();

                    grid.Rows.Clear();

                    foreach (var device in data)
                    {
                        grid.Rows.Add(
                            device.DeviceID,
                            device.FullName,
                            device.DeviceType,
                            device.Brand + " " + device.Model,
                            device.SerialNumber
                        );
                    }

                    grid.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load devices: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ========================================
        // 09. ADD / EDIT DEVICE
        // ========================================

        private void OpenDevice(int deviceID)
        {
            if (userID <= 0)
                return;

            using (var form = new AddDevice(userID, deviceID))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDevices();
                }
            }
        }


        // ========================================
        // 10. TABLE BUTTON CLICK
        // ========================================

        private void GridClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (userID <= 0 ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            string action =
                grid.Columns[e.ColumnIndex].Name;

            if (action != "Edit" && action != "Delete")
                return;

            int deviceID = Convert.ToInt32(
                grid.Rows[e.RowIndex].Cells["ID"].Value);

            if (action == "Edit")
            {
                OpenDevice(deviceID);
            }
            else if (action == "Delete")
            {
                DeleteDevice(deviceID);
            }
        }


        // ========================================
        // 11. DELETE DEVICE
        // ========================================

        private void DeleteDevice(int deviceID)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this device?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var db = new FixTrackDataDataContext())
                {
                    var device = db.Devices.FirstOrDefault(d =>
                        d.DeviceID == deviceID &&
                        d.Customer.UserID == userID);

                    if (device == null)
                    {
                        MessageBox.Show("Device not found.");
                        return;
                    }

                    db.Devices.DeleteOnSubmit(device);

                    db.SubmitChanges();

                    MessageBox.Show(
                        "Device deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadDevices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete failed: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}


using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace FixTrack
{
    public partial class AddDevice : Form
    {
        // ========================================
        // 01. VARIABLES
        // ========================================

        private int userID;
        private int deviceID;

        private ComboBox customer;
        private ComboBox type;

        private TextBox brand;
        private TextBox model;
        private TextBox serial;
        private TextBox notes;

        private Button save;
        private Label header;
        private ErrorProvider errors;

        private readonly Color navy =
            Color.FromArgb(20, 35, 62);

        private readonly Color blue =
            Color.FromArgb(37, 99, 235);


        // ========================================
        // 02. CONSTRUCTORS
        // ========================================

        public AddDevice()
        {
            InitializeComponent();
            InitializeUI();
        }

        public AddDevice(int userID, int deviceID = 0)
            : this()
        {
            this.userID = userID;
            this.deviceID = deviceID;

            LoadCustomers();

            if (deviceID != 0 && save.Enabled)
            {
                EnableEditMode();
                LoadDeviceDetails();
            }
        }


        // ========================================
        // 03. FORM LOAD EVENT
        // ========================================

        private void AddDevice_Load(
            object sender, EventArgs e)
        {

        }


        // ========================================
        // 04. CREATE USER INTERFACE
        // ========================================

        private void InitializeUI()
        {
            Controls.Clear();

            Text = "FixTrack - Add Device";
            ClientSize = new Size(520, 570);

            StartPosition =
                FormStartPosition.CenterParent;

            FormBorderStyle =
                FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            // Header

            header = new Label
            {
                Text = "Add New Device",
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = navy,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            Controls.Add(header);

            // Customer ComboBox

            customer = new ComboBox
            {
                Name = "cmbCustomer",
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            // Device Type ComboBox

            type = new ComboBox
            {
                Name = "cmbDeviceType",
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            type.Items.AddRange(new object[]
            {
                "Laptop",
                "Desktop",
                "Printer",
                "Monitor",
                "Tablet",
                "Mobile Phone",
                "Other"
            });

            // TextBoxes

            brand = new TextBox
            {
                Name = "txtBrand",
                MaxLength = 50
            };

            model = new TextBox
            {
                Name = "txtModel",
                MaxLength = 100
            };

            serial = new TextBox
            {
                Name = "txtSerial",
                MaxLength = 100
            };

            notes = new TextBox
            {
                Name = "txtNotes",
                MaxLength = 500,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            // Add Input Fields

            AddField("Customer *", customer, 85, 29);

            AddField("Device Type *", type, 150, 29);

            AddField("Brand *", brand, 215, 29);

            AddField("Model *", model, 280, 29);

            AddField("Serial Number", serial, 345, 29);

            AddField("Notes", notes, 410, 60);


            // ====================================
            // SAVE BUTTON
            // ====================================

            save = new Button
            {
                Name = "btnSave",
                Text = "SAVE DEVICE",
                Location = new Point(180, 510),
                Size = new Size(310, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = blue,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            save.FlatAppearance.BorderSize = 0;
            save.Click += SaveDevice;

            Controls.Add(save);


            // ====================================
            // CANCEL BUTTON
            // ====================================

            Button cancel = new Button
            {
                Name = "btnCancel",
                Text = "Cancel",
                Location = new Point(25, 510),
                Size = new Size(140, 40),
                BackColor =
                    Color.FromArgb(241, 245, 249),
                ForeColor = navy,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };

            cancel.FlatAppearance.BorderSize = 0;

            Controls.Add(cancel);

            CancelButton = cancel;
            AcceptButton = save;


            // ====================================
            // ERROR PROVIDER
            // ====================================

            errors = new ErrorProvider
            {
                ContainerControl = this,
                BlinkStyle = ErrorBlinkStyle.NeverBlink
            };

            if (components != null)
            {
                components.Add(errors);
            }


            // ====================================
            // PLACEHOLDER TEXT
            // ====================================

            SetPlaceholder(brand,
                "Example: Dell, HP, Lenovo");

            SetPlaceholder(model,
                "Example: Inspiron 15");

            SetPlaceholder(serial,
                "Enter device serial number");


            // ====================================
            // LIVE VALIDATION EVENTS
            // ====================================

            brand.TextChanged += (s, e) =>
                ValidateText(brand, "Enter device brand.");

            model.TextChanged += (s, e) =>
                ValidateText(model, "Enter device model.");

            customer.SelectedIndexChanged += (s, e) =>
            {
                if (customer.SelectedIndex >= 0)
                    errors.SetError(customer, "");
            };

            type.SelectedIndexChanged += (s, e) =>
            {
                if (type.SelectedIndex >= 0)
                    errors.SetError(type, "");
            };
        }


        // ========================================
        // 05. CREATE INPUT FIELD
        // ========================================

        private void AddField(
            string title,
            Control input,
            int y,
            int height)
        {
            Label label = new Label
            {
                Text = title,
                Location = new Point(25, y),
                AutoSize = true,
                ForeColor = navy,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold)
            };

            Controls.Add(label);

            input.Location = new Point(25, y + 23);

            input.Size = new Size(465, height);

            input.Font = new Font("Segoe UI", 11);

            Controls.Add(input);
        }


        // ========================================
        // 06. PLACEHOLDER FUNCTION
        // ========================================

        [DllImport("user32.dll",
            CharSet = CharSet.Unicode)]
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
        // 07. LOAD CUSTOMERS
        // ========================================

        private void LoadCustomers()
        {
            if (userID <= 0)
            {
                save.Enabled = false;
                return;
            }

            try
            {
                using (var db =
                    new FixTrackDataDataContext())
                {
                    var customers = db.Customers
                        .Where(c => c.UserID == userID)
                        .OrderBy(c => c.FullName)
                        .Select(c => new
                        {
                            c.CustomerID,
                            c.FullName
                        })
                        .ToList();

                    customer.DisplayMember = "FullName";

                    customer.ValueMember = "CustomerID";

                    customer.DataSource = customers;

                    customer.SelectedIndex = -1;
                    type.SelectedIndex = -1;

                    if (customers.Count == 0)
                    {
                        save.Enabled = false;

                        MessageBox.Show(
                            "Please add a customer first.",
                            "No Customers",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                save.Enabled = false;

                MessageBox.Show(
                    "Failed to load customers: " +
                    ex.Message);
            }
        }


        // ========================================
        // 08. ENABLE EDIT MODE
        // ========================================

        private void EnableEditMode()
        {
            Text = "FixTrack - Edit Device";

            header.Text = "Edit Device";

            save.Text = "UPDATE DEVICE";
        }


        // ========================================
        // 09. LOAD EXISTING DEVICE DETAILS
        // ========================================

        private void LoadDeviceDetails()
        {
            try
            {
                using (var db =
                    new FixTrackDataDataContext())
                {
                    var device = db.Devices
                        .FirstOrDefault(d =>
                            d.DeviceID == deviceID &&
                            d.Customer.UserID == userID);

                    if (device == null)
                    {
                        save.Enabled = false;

                        MessageBox.Show(
                            "Device not found.");

                        return;
                    }

                    customer.SelectedValue =
                        device.CustomerID;

                    if (!type.Items.Contains(
                        device.DeviceType))
                    {
                        type.Items.Add(device.DeviceType);
                    }

                    type.SelectedItem =
                        device.DeviceType;

                    brand.Text = device.Brand;

                    model.Text = device.Model;

                    serial.Text =
                        device.SerialNumber ?? "";

                    notes.Text =
                        device.Notes ?? "";
                }
            }
            catch (Exception ex)
            {
                save.Enabled = false;

                MessageBox.Show(
                    "Failed to load device: " +
                    ex.Message);
            }
        }


        // ========================================
        // 10. LIVE VALIDATION
        // ========================================

        private bool ValidateText(
            TextBox box, string message)
        {
            bool valid =
                !string.IsNullOrWhiteSpace(box.Text);

            errors.SetError(
                box, valid ? "" : message);

            box.BackColor =
                valid
                ? Color.Honeydew
                : Color.MistyRose;

            return valid;
        }

        private bool ValidateForm()
        {
            bool validCustomer =
                customer.SelectedIndex >= 0 &&
                customer.SelectedValue is int;

            bool validType =
                type.SelectedItem != null;

            errors.SetError(
                customer,
                validCustomer
                    ? ""
                    : "Please select a customer.");

            errors.SetError(
                type,
                validType
                    ? ""
                    : "Please select a device type.");

            bool validBrand = ValidateText(
                brand, "Please enter device brand.");

            bool validModel = ValidateText(
                model, "Please enter device model.");

            return validCustomer &&
                   validType &&
                   validBrand &&
                   validModel;
        }


        // ========================================
        // 11. SAVE / UPDATE DEVICE
        // ========================================

        private void SaveDevice(
            object sender, EventArgs e)
        {
            if (userID <= 0)
            {
                MessageBox.Show("Please login first.");
                return;
            }

            if (!ValidateForm())
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var db =
                    new FixTrackDataDataContext())
                {
                    int customerID =
                        (int)customer.SelectedValue;

                    // Verify Customer Ownership

                    bool customerExists =
                        db.Customers.Any(c =>
                            c.CustomerID == customerID &&
                            c.UserID == userID);

                    if (!customerExists)
                    {
                        MessageBox.Show(
                            "Invalid customer.");

                        return;
                    }

                    Device device;

                    // Add New Device

                    if (deviceID == 0)
                    {
                        device = new Device
                        {
                            CreatedAt = DateTime.Now
                        };
                    }

                    // Update Existing Device

                    else
                    {
                        device = db.Devices
                            .FirstOrDefault(d =>
                                d.DeviceID == deviceID &&
                                d.Customer.UserID == userID);

                        if (device == null)
                        {
                            MessageBox.Show(
                                "Device not found.");

                            return;
                        }
                    }

                    // Assign Device Details

                    device.CustomerID = customerID;

                    device.DeviceType =
                        type.SelectedItem.ToString();

                    device.Brand = brand.Text.Trim();

                    device.Model = model.Text.Trim();

                    device.SerialNumber =
                        string.IsNullOrWhiteSpace(
                            serial.Text)
                        ? null
                        : serial.Text.Trim();

                    device.Notes =
                        string.IsNullOrWhiteSpace(
                            notes.Text)
                        ? null
                        : notes.Text.Trim();

                    // Insert New Record

                    if (deviceID == 0)
                    {
                        db.Devices.InsertOnSubmit(device);
                    }

                    // Save Database Changes

                    db.SubmitChanges();
                }

                MessageBox.Show(
                    deviceID == 0
                    ? "Device added successfully!"
                    : "Device updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to save device: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

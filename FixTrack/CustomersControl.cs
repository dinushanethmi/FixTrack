
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace FixTrack
{
    public partial class CustomersControl : UserControl
    {
        // ========================================
        // 01. VARIABLES
        // ========================================

        private int currentUserID;


        // ========================================
        // 02. CONSTRUCTORS
        // ========================================

        public CustomersControl()
        {
            InitializeComponent();

            SetPlaceholder(txtSearch,
                "Search by name, phone or email...");

            StyleCustomerGrid();
        }

        public CustomersControl(int userID) : this()
        {
            currentUserID = userID;

            LoadCustomers();
        }


        // ========================================
        // 03. PLACEHOLDER TEXT
        // ========================================

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            string lParam);

        private void SetPlaceholder(TextBox textBox, string text)
        {
            SendMessage(textBox.Handle, 0x1501,
                IntPtr.Zero, text);
        }


        // ========================================
        // 04. DATAGRIDVIEW STYLING
        // ========================================

        private void StyleCustomerGrid()
        {
            // General Settings

            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.MultiSelect = false;

            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;

            dgvCustomers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCustomers.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvCustomers.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvCustomers.GridColor =
                Color.FromArgb(226, 232, 240);


            // Header Styling

            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(241, 245, 249);

            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(20, 35, 62);

            dgvCustomers.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvCustomers.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvCustomers.ColumnHeadersHeight = 40;


            // Row Styling

            dgvCustomers.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvCustomers.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvCustomers.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvCustomers.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(20, 35, 62);

            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvCustomers.RowTemplate.Height = 45;


            // Edit Button Styling

            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.FlatStyle = FlatStyle.Flat;

            colEdit.DefaultCellStyle.BackColor =
                Color.FromArgb(219, 234, 254);

            colEdit.DefaultCellStyle.ForeColor =
                Color.FromArgb(37, 99, 235);

            colEdit.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            colEdit.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(37, 99, 235);


            // Delete Button Styling

            colDelete.Text = "Delete";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.FlatStyle = FlatStyle.Flat;

            colDelete.DefaultCellStyle.BackColor =
                Color.FromArgb(254, 226, 226);

            colDelete.DefaultCellStyle.ForeColor =
                Color.FromArgb(220, 38, 38);

            colDelete.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(254, 226, 226);

            colDelete.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(220, 38, 38);


            // Column Widths

            colCustomerID.FillWeight = 35;
            colFullName.FillWeight = 115;
            colPhone.FillWeight = 100;
            colEmail.FillWeight = 160;
            colEdit.FillWeight = 55;
            colDelete.FillWeight = 65;

            dgvCustomers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }


        // ========================================
        // 05. LOAD CUSTOMERS FROM DATABASE
        // ========================================

        private void LoadCustomers(string search = "")
        {
            if (currentUserID <= 0)
                return;

            try
            {
                using (FixTrackDataDataContext db =
                    new FixTrackDataDataContext())
                {
                    var customers = db.Customers
                        .Where(c => c.UserID == currentUserID);

                    // Search Filter

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        customers = customers.Where(c =>
                            c.FullName.Contains(search) ||
                            c.Phone.Contains(search) ||
                            (c.Email != null &&
                             c.Email.Contains(search)));
                    }

                    // Clear Existing Rows

                    dgvCustomers.Rows.Clear();

                    // Add Customer Records

                    foreach (var customer in customers
                        .OrderByDescending(c => c.CustomerID))
                    {
                        dgvCustomers.Rows.Add(
                            customer.CustomerID,
                            customer.FullName,
                            customer.Phone,
                            customer.Email
                        );
                    }

                    dgvCustomers.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load customers: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // ========================================
        // 06. ADD CUSTOMER BUTTON
        // ========================================

        private void btnAddCustomer_Click(
            object sender, EventArgs e)
        {
            using (AddCustomer form =
                new AddCustomer(currentUserID))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers(txtSearch.Text.Trim());
                }
            }
        }


        // ========================================
        // 07. LIVE SEARCH
        // ========================================

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text.Trim());
        }


        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (currentUserID <= 0)
                return;

            if (e.ColumnIndex != colEdit.Index &&
                e.ColumnIndex != colDelete.Index)
                return;

            int customerID = Convert.ToInt32(
                dgvCustomers.Rows[e.RowIndex]
                .Cells["colCustomerID"].Value);

            // Edit Customer
            if (e.ColumnIndex == colEdit.Index)
            {
                using (AddCustomer form =
                    new AddCustomer(currentUserID, customerID))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadCustomers(txtSearch.Text.Trim());
                    }
                }
            }

            // Delete Customer
            else if (e.ColumnIndex == colDelete.Index)
            {
                DeleteCustomer(customerID);
            }
        }

        private void DeleteCustomer(int customerID)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (FixTrackDataDataContext db =
                    new FixTrackDataDataContext())
                {
                    var customer = db.Customers.FirstOrDefault(c =>
                        c.CustomerID == customerID &&
                        c.UserID == currentUserID);

                    if (customer == null)
                    {
                        MessageBox.Show("Customer not found.");
                        return;
                    }

                    db.Customers.DeleteOnSubmit(customer);
                    db.SubmitChanges();

                    MessageBox.Show(
                        "Customer deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadCustomers(txtSearch.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}

using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Football_System
{
    public partial class FormReservations : Form
    {
        public FormReservations()
        {
            InitializeComponent();
        }

        private void FormReservations_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;
            InitializeFieldCombo();
            LoadReservationsByDate(DateTime.Today);
        }

        private void InitializeFieldCombo()
        {
            cmbField.DisplayMember = nameof(FieldInfo.Name);
            cmbField.ValueMember = nameof(FieldInfo.Price);
            cmbField.DataSource = FieldRepository.Fields;
            cmbField.SelectedIndex = -1;
        }

        private void LoadReservationsByDate(DateTime date)
        {
            var dt = ReservationService.SearchReservationsByDate(date);
            FieldRepository.AddPriceColumn(dt);
            FieldRepository.AddPhoneColumn(dt);
            dgvReservations.DataSource = dt;
            AutoFormatGrid();
        }

        private void LoadReservationsByField(string field)
        {
            var dt = ReservationService.SearchReservationsByField(field);
            FieldRepository.AddPriceColumn(dt);
            FieldRepository.AddPhoneColumn(dt);
            dgvReservations.DataSource = dt;
            AutoFormatGrid();
        }

        private void LoadReservationsByCustomer(string customer)
        {
            var dt = ReservationService.SearchReservationsByCustomer(customer);
            FieldRepository.AddPriceColumn(dt);
            FieldRepository.AddPhoneColumn(dt);
            dgvReservations.DataSource = dt;
            AutoFormatGrid();
        }

        private void btnSearchByDate_Click(object sender, EventArgs e)
        {
            LoadReservationsByDate(dtpDate.Value.Date);
        }

        private void btnSearchByField_Click(object sender, EventArgs e)
        {
            var selected = cmbField.SelectedItem as FieldInfo;
            var fieldName = selected != null ? selected.Name : string.Empty;
            LoadReservationsByField(fieldName);
        }

        private void btnSearchByCustomer_Click(object sender, EventArgs e)
        {
            LoadReservationsByCustomer(txtCustomerName.Text.Trim());
        }

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            using (var f = new FormAddReservation())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadReservationsByDate(dtpDate.Value.Date);
                }
            }
        }

        private void btnCancelReservation_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null)
            {
                MessageBox.Show("Please select a reservation first.");
                return;
            }

            if (!TryGetReservationId(dgvReservations.CurrentRow, out int id))
            {
                MessageBox.Show("Cannot read ReservationID from the selected row.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to cancel this reservation?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                ReservationService.CancelReservation(id);
                MessageBox.Show("Reservation cancelled successfully.");
                LoadReservationsByDate(dtpDate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling reservation: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReservationsByDate(dtpDate.Value.Date);
        }

        private void AutoFormatGrid()
        {
            dgvReservations.AutoResizeColumns();
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.MultiSelect = false;
            dgvReservations.ReadOnly = true;

            if (dgvReservations.Columns.Contains("Price"))
            {
                dgvReservations.Columns["Price"].DefaultCellStyle.Format = "C2";
            }
        }

        // Try multiple strategies to extract reservation id
        private bool TryGetReservationId(DataGridViewRow dgvRow, out int id)
        {
            id = 0;

            // 1) If bound to DataRowView, check there first
            if (dgvRow.DataBoundItem is DataRowView drv)
            {
                var candidates = new[] { "ReservationID", "ReservationId", "ID", "Id", "Reservation_Id", "ResID" };
                foreach (var name in candidates)
                {
                    if (drv.Row.Table.Columns.Contains(name) && drv.Row[name] != DBNull.Value)
                    {
                        if (int.TryParse(drv.Row[name].ToString(), out id)) return true;
                    }
                }

                // fallback: search any column in DataRow that parses as int
                foreach (DataColumn col in drv.Row.Table.Columns)
                {
                    var val = drv.Row[col];
                    if (val != DBNull.Value && int.TryParse(val.ToString(), out id)) return true;
                }
            }
            else
            {
                // 2) Check named columns in grid
                var candidates = new[] { "ReservationID", "ReservationId", "ID", "Id", "Reservation_Id", "ResID" };
                foreach (var name in candidates)
                {
                    if (dgvRow.DataGridView.Columns.Contains(name))
                    {
                        var val = dgvRow.Cells[name].Value;
                        if (val != null && int.TryParse(val.ToString(), out id)) return true;
                    }
                }

                // 3) fallback: first visible cell parseable as int
                foreach (DataGridViewCell cell in dgvRow.Cells)
                {
                    if (cell.Visible && cell.Value != null && int.TryParse(cell.Value.ToString(), out id)) return true;
                }
            }

            return false;
        }
    }
}
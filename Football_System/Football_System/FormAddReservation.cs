using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Football_System
{
    public partial class FormAddReservation : Form
    {
        public FormAddReservation()
        {
            InitializeComponent();
          
            cmbField.DisplayMember = nameof(FieldInfo.Name);
            cmbField.ValueMember = nameof(FieldInfo.Price);
            cmbField.DataSource = FieldRepository.Fields;
            cmbField.SelectedIndex = -1;
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
         
            return Regex.IsMatch(phone.Trim(), @"^\d{11}$");
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            var customer = txtCustomerName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var selected = cmbField.SelectedItem as FieldInfo;
            var start = dtpStart.Value;
            var end = dtpEnd.Value;

            if (string.IsNullOrEmpty(customer))
            {
                MessageBox.Show("Please enter the customer name.");
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Please enter a valid phone number: exactly 11 digits (examples: 01012345678).");
                return;
            }

            if (selected == null)
            {
                MessageBox.Show("Please select a field.");
                return;
            }

            if (end <= start)
            {
                MessageBox.Show("End time must be later than start time.");
                return;
            }

            try
            {
               
                ReservationService.AddReservation(customer, start, end, selected.Name, phone);
                MessageBox.Show("Reservation added successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding reservation: " + ex.Message);
            }
        }
    }
}
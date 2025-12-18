using System;
using System.Windows.Forms;

namespace Football_System
{
    public partial class FormAddReservation : Form
    {
       
        public string CreatedCustomer => txtCustomerName.Text.Trim();
        public string CreatedPhone => txtPhone.Text.Trim();
        public string CreatedField => (cmbField.SelectedItem as FieldInfo)?.Name;
        public DateTime CreatedStart => dtpStart.Value;
        public DateTime CreatedEnd => dtpEnd.Value;
    }
}
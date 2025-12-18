using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Football_System
{
    public partial class FormReservations : Form
    {
       

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            using (var f = new FormAddReservation())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadReservationsByDate(dtpDate.Value.Date);
                    TryInjectPhoneToGrid(f.CreatedCustomer, f.CreatedField, f.CreatedStart, f.CreatedPhone);
                }
            }
        }

        private void TryInjectPhoneToGrid(string customer, string field, DateTime start, string phone)
        {
            if (dgvReservations.DataSource == null) return;
            var table = dgvReservations.DataSource as DataTable;
            if (table == null) return;

            if (!table.Columns.Contains("Phone"))
                table.Columns.Add("Phone", typeof(string));

            foreach (DataRow r in table.Rows)
            {
                bool sameCustomer = table.Columns.Contains("CustomerName") && r["CustomerName"] != DBNull.Value && string.Equals(r["CustomerName"].ToString(), customer, StringComparison.OrdinalIgnoreCase);
                bool sameField = table.Columns.Contains("FieldName") && r["FieldName"] != DBNull.Value && string.Equals(r["FieldName"].ToString(), field, StringComparison.OrdinalIgnoreCase);
                if (!sameField && table.Columns.Contains("Field") && r["Field"] != DBNull.Value)
                    sameField = string.Equals(r["Field"].ToString(), field, StringComparison.OrdinalIgnoreCase);

                if (sameCustomer && sameField)
                {
                    DateTime rowStart;
                    if (table.Columns.Contains("StartTime") && r["StartTime"] != DBNull.Value && DateTime.TryParse(r["StartTime"].ToString(), out rowStart))
                    {
                        if (Math.Abs((rowStart - start).TotalSeconds) < 10) 
                        {
                            r["Phone"] = phone;
                            dgvReservations.Refresh();
                            return;
                        }
                    }
                }
            }
        }

       .
    }
}
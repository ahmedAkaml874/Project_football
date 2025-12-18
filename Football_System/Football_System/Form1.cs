using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Football_System
{
    public partial class Form1 : Form
    {
        private string connectionString = "YourConnectionStringHere";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnManageReservations_Click(object sender, EventArgs e)
        {
            using (var f = new FormReservations())
            {
                f.ShowDialog();
            }
        }

        private void btnViewFields_Click(object sender, EventArgs e)
        {
            using (var f = new FormFieldSchedule())
            {
                f.ShowDialog();
            }
        }

        private void AddReservation(string customerName, DateTime startTime, DateTime endTime, string fieldName, string phone)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.AddReservation", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerName", customerName);
                    cmd.Parameters.AddWithValue("@StartTime", startTime);
                    cmd.Parameters.AddWithValue("@EndTime", endTime);
                    cmd.Parameters.AddWithValue("@FieldName", fieldName);
                    cmd.Parameters.AddWithValue("@Phone", phone);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

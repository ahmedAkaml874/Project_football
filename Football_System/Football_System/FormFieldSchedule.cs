using System;
using System.Windows.Forms;

namespace Football_System
{
    public partial class FormFieldSchedule : Form
    {
        public FormFieldSchedule()
        {
            InitializeComponent();
        }

        private void FormFieldSchedule_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;
            LoadScheduleForDate(DateTime.Today);
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            LoadScheduleForDate(dtpDate.Value.Date);
        }

        private void LoadScheduleForDate(DateTime date)
        {
            var dt = ReservationService.SearchReservationsByDate(date);
            FieldRepository.AddPriceColumn(dt);
            dgvSchedule.DataSource = dt;
            dgvSchedule.AutoResizeColumns();

            if (dgvSchedule.Columns.Contains("Price"))
            {
                dgvSchedule.Columns["Price"].DefaultCellStyle.Format = "C2";
            }
        }
    }
}
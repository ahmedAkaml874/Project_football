using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Football_System
{
    internal static class ReservationService
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["Football_System.Properties.Settings.FootballDBConnectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string not found.");

        public static DataTable SearchReservationsByDate(DateTime date)
        {
            return ExecuteDataTable("SearchReservationsByDate", cmd =>
            {
                cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = date.Date;
            });
        }

        public static DataTable SearchReservationsByField(string fieldName)
        {
            return ExecuteDataTable("SearchReservationsByField", cmd =>
            {
                cmd.Parameters.Add("@FieldName", SqlDbType.NVarChar, 200).Value = (object)fieldName ?? DBNull.Value;
            });
        }

        public static DataTable SearchReservationsByCustomer(string customerName)
        {
            return ExecuteDataTable("SearchReservationsByCustomer", cmd =>
            {
                cmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 200).Value = (object)customerName ?? DBNull.Value;
            });
        }

        // AddReservation: only include @Phone if the stored procedure actually defines that parameter.
        public static void AddReservation(string customerName, DateTime startTime, DateTime endTime, string fieldName, string phone)
        {
            ExecuteNonQuery("AddReservation", cmd =>
            {
                cmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 200).Value = customerName;
                cmd.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = startTime;
                cmd.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = endTime;
                cmd.Parameters.Add("@FieldName", SqlDbType.NVarChar, 200).Value = fieldName;

                // only add phone parameter when stored procedure actually accepts it
                if (!string.IsNullOrEmpty(phone) && StoredProcHasParameter("AddReservation", "@Phone"))
                {
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 11).Value = phone;
                }
            });
        }

        public static void CancelReservation(int reservationId)
        {
            ExecuteNonQuery("CancelReservation", cmd =>
            {
                cmd.Parameters.Add("@ReservationID", SqlDbType.Int).Value = reservationId;
            });
        }

        private static DataTable ExecuteDataTable(string storedProc, Action<SqlCommand> parameterize)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(storedProc, conn) { CommandType = CommandType.StoredProcedure })
            using (var adapter = new SqlDataAdapter(cmd))
            {
                parameterize?.Invoke(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        private static void ExecuteNonQuery(string storedProc, Action<SqlCommand> parameterize)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(storedProc, conn) { CommandType = CommandType.StoredProcedure })
            {
                parameterize?.Invoke(cmd);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Checks sys.parameters for the existence of a parameter on the stored procedure.
        private static bool StoredProcHasParameter(string storedProcName, string paramName)
        {
            // normalize: storedProcName may be "schema.proc" or "proc"; we check the object name only
            var procOnly = storedProcName?.Contains(".") == true
                ? storedProcName.Substring(storedProcName.LastIndexOf('.') + 1)
                : storedProcName;

            const string sql = @"
SELECT COUNT(*) 
FROM sys.parameters p
JOIN sys.objects o ON p.object_id = o.object_id
WHERE o.type = 'P' AND o.name = @procName AND p.name = @paramName;";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@procName", SqlDbType.NVarChar, 128).Value = procOnly;
                cmd.Parameters.Add("@paramName", SqlDbType.NVarChar, 128).Value = paramName;
                conn.Open();
                var obj = cmd.ExecuteScalar();
                if (obj == null || obj == DBNull.Value) return false;
                return Convert.ToInt32(obj) > 0;
            }
        }
    }
}
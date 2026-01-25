using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Device_Repair_Management_System
{
    public static class ProductDBHelper
    {
        
        private static readonly string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=DeviceRepairDB;Trusted_Connection=True;TrustServerCertificate=True;";

        
        public static SqlConnection GetOpenConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static DataTable ExecuteProcedureToDataTable(string procedureName, params SqlParameter[] parameters)
        {
            var dt = new DataTable();

            try
            {
                using (var conn = GetOpenConnection())
                using (var cmd = new SqlCommand(procedureName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error (SQL {ex.Number}):\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        
        public static int ExecuteNonQueryProcedure(string procedureName, params SqlParameter[] parameters)
        {
            int rowsAffected = 0;

            try
            {
                using (var conn = GetOpenConnection())
                using (var cmd = new SqlCommand(procedureName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error (SQL {ex.Number}):\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return rowsAffected;
        }

        public static DataTable GetParts(string searchText = null)
        {
            SqlParameter[] parameters = null;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                parameters = new[]
                {
                    new SqlParameter("@SearchText", searchText.Trim())
                };
            }

            return ExecuteProcedureToDataTable("sp_SearchParts", parameters);
        }

        public static bool UpdatePartStock(string partCode, int newQuantity)
        {
            var parameters = new[]
            {
                new SqlParameter("@PartCode", partCode),
                new SqlParameter("@NewQuantity", newQuantity)
            };

            int rows = ExecuteNonQueryProcedure("sp_UpdateStock", parameters);
            return rows > 0;
        }

        public static bool DeletePart(string partCode)
        {
            var parameters = new[]
            {
                new SqlParameter("@PartCode", partCode)
            };

            int rows = ExecuteNonQueryProcedure("sp_DeletePart", parameters);
            return rows > 0;
        }

    }
}
using Microsoft.Data.SqlClient;
using System.Data;

namespace App
{
    public class ForecastRepo
    {
        private const string ConnStr =
            @"Server=(localdb)\MSSQLLocalDB;Database=Machine;Trusted_Connection=True;TrustServerCertificate=True;";

        public void saveForecast(string ATM_ID,string Forecast_Date,decimal predicted,decimal load)
        {
            string sql = "INSERT INTO dbo.ATM (ATM_ID, Forecast_Date, Predicted, Load) " +
                         "VALUES (@ATM_ID, @Forecast_Date, @Predicted, @Load)";

            using (SqlConnection con = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@ATM_ID", SqlDbType.VarChar, 4).Value =
                    ATM_ID == "" ? DBNull.Value : ATM_ID;
                cmd.Parameters.Add("@Forecast_Date", SqlDbType.NVarChar, 10).Value =
                    Forecast_Date == "" ? DBNull.Value : Forecast_Date;
                cmd.Parameters.Add("@Predicted", SqlDbType.Decimal).Value = predicted;
                cmd.Parameters.Add("@Load", SqlDbType.Decimal).Value = load;

                con.Open();
                cmd.ExecuteNonQuery();
            }

        }
        public DataTable GetAllForecasts()
        {
            DataTable table = new DataTable();
            string sql = "INSERT INTO dbo.ATM (ATM_ID, Forecast_Date, Predicted, Load) " +
                         "VALUES (@ATM_ID, @Forecast_Date, @Predicted, @Load)";

            using (SqlConnection con = new SqlConnection(ConnStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.Fill(table);
            }
            return table;
        }
    }
}

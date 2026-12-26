using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text.Json.Serialization;

namespace AppointmentBookingDataAccessLayer
{
    public class ProviderTimeOffDTO
    {
        public int TimeOffID { get; set; }

        public int ProviderID { get; set; }

        public DateTime StartDateTime { get; set; }

        public DateTime EndDateTime { get; set; }

        public string Reason { get; set; }


        public ProviderTimeOffDTO(int TimeOffID , int ProviderID , DateTime StartDateTime , DateTime EndDateTime , string Reason)
        {
            this.TimeOffID = TimeOffID;
            this.ProviderID = ProviderID;
            this.StartDateTime = StartDateTime;
            this.EndDateTime = EndDateTime;
            this.Reason = Reason;
        }
    }

    public class ProviderTimeOffData()
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static List<ProviderTimeOffDTO> GetProviderTimeOff()
        {
            var ProviderTimeOffList = new List<ProviderTimeOffDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetProviderTimeOff", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProviderTimeOffList.Add(new ProviderTimeOffDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("TimeOffID")),
                                reader.GetInt32(reader.GetOrdinal("ProviderID")),
                                reader.GetDateTime(reader.GetOrdinal("StartDateTime")),
                                reader.GetDateTime(reader.GetOrdinal("EndDateTime")),
                                reader.GetString(reader.GetOrdinal("Reason"))
                            ));
                        }
                    }
                }
                return ProviderTimeOffList;
            }
        }

        public static ProviderTimeOffDTO GetTimeOffByID(int TimeOffID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetTimeOffByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TimeOffID", TimeOffID);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ProviderTimeOffDTO
                        (
                            reader.GetInt32(reader.GetOrdinal("TimeOffID")),
                            reader.GetInt32(reader.GetOrdinal("ProviderID")),
                            reader.GetDateTime(reader.GetOrdinal("StartDateTime")),
                            reader.GetDateTime(reader.GetOrdinal("EndDateTime")),
                            reader.GetString(reader.GetOrdinal("Reason"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public static int AddTimeOff(ProviderTimeOffDTO ProviderTimeOffDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_AddTimeOff", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ProviderID", ProviderTimeOffDTO.ProviderID);
                command.Parameters.AddWithValue("@StartDateTime", ProviderTimeOffDTO.StartDateTime);
                command.Parameters.AddWithValue("@EndDateTime", ProviderTimeOffDTO.EndDateTime);
                command.Parameters.AddWithValue("@Reason", ProviderTimeOffDTO.Reason);

                var outputIdParam = new SqlParameter("@NewTimeOffID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                connection.Open();
                command.ExecuteNonQuery();

                return outputIdParam.Value == DBNull.Value ? 0 : (int)outputIdParam.Value;
            }
        }

        public static bool UpdateTimeOff(ProviderTimeOffDTO ProviderTimeOffDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_UpdateTimeOff", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@TimeOffID", ProviderTimeOffDTO.TimeOffID);

                command.Parameters.AddWithValue("@ProviderID", ProviderTimeOffDTO.ProviderID);
                command.Parameters.AddWithValue("@StartDateTime", ProviderTimeOffDTO.StartDateTime);
                command.Parameters.AddWithValue("@EndDateTime", ProviderTimeOffDTO.EndDateTime);
                command.Parameters.AddWithValue("@Reason", ProviderTimeOffDTO.Reason);

                connection.Open();
                command.ExecuteNonQuery();
                return true;
            }
        }

        public static bool DeleteTimeOff(int TimeOffID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_DeleteTimeOff", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TimeOffID", TimeOffID);

                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);
            }
        }
    }
}

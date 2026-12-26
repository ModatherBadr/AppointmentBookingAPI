using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text.Json.Serialization;

namespace AppointmentBookingDataAccessLayer
{
    public class AvailabilityDTO
    {
        public int AvailabilityID { get; set; }
        public int ProviderID { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public AvailabilityDTO(int AvailabilityID , int ProviderID , int DayOfWeek, TimeSpan StartTime , TimeSpan EndTime)
        {
            this.AvailabilityID = AvailabilityID;
            this.ProviderID = ProviderID;
            this.DayOfWeek = DayOfWeek;
            this.StartTime = StartTime;
            this.EndTime = EndTime;
        }
    }

    public class AvailabilityData()
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }


        public static List<AvailabilityDTO> GetProviderAvailability(int providerId)
        {
            var AvailabilityList = new List<AvailabilityDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetProviderAvailability", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProviderID", providerId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            AvailabilityList.Add(new AvailabilityDTO(
                                reader.GetInt32(reader.GetOrdinal("AvailabilityID")),
                                reader.GetInt32(reader.GetOrdinal("ProviderID")),
                                reader.GetInt32(reader.GetOrdinal("DayOfWeek")),
                                reader.GetTimeSpan(reader.GetOrdinal("StartTime")),
                                reader.GetTimeSpan(reader.GetOrdinal("EndTime"))
                            ));
                        }
                    }
                }
            }
            return AvailabilityList;
        }

        public static int AddAvailability(AvailabilityDTO AvailabilityDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_AddAvailability", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ProviderID", AvailabilityDTO.ProviderID);
                command.Parameters.AddWithValue("@DayOfWeek", AvailabilityDTO.DayOfWeek);
                command.Parameters.Add("@StartTime", SqlDbType.Time).Value = AvailabilityDTO.StartTime;
                command.Parameters.Add("@EndTime", SqlDbType.Time).Value = AvailabilityDTO.EndTime;

                var outputIdParam = new SqlParameter("@NewAvailabilityID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                connection.Open();
                command.ExecuteNonQuery();
          
                if (outputIdParam.Value != DBNull.Value && outputIdParam.Value != null)
                {
                    return Convert.ToInt32(outputIdParam.Value);
                }
                return 0; 
            }
        }

        public static int UpdateAvailability(AvailabilityDTO AvailabilityDTO)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateAvailability", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@AvailabilityID", AvailabilityDTO.AvailabilityID);
                    command.Parameters.AddWithValue("@ProviderID", AvailabilityDTO.ProviderID);
                    command.Parameters.AddWithValue("@DayOfWeek", AvailabilityDTO.DayOfWeek);
                    command.Parameters.Add("@StartTime", SqlDbType.Time).Value = AvailabilityDTO.StartTime;
                    command.Parameters.Add("@EndTime", SqlDbType.Time).Value = AvailabilityDTO.EndTime;

                    connection.Open();

                    int rowsAffected = command.ExecuteNonQuery();

                    return (rowsAffected > 0) ? 1 : -1;
                }
            }
        }

        public static bool DeleteAvailability(int AvailabilityID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_DeleteAvailability", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@AvailabilityID", AvailabilityID);

                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);
            }
        }
    }
}

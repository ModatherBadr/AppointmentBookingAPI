using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
//https://chatgpt.com/share/6aec7953-42e0-83ec-b142-0159af21bf29

namespace AppointmentBookingDataAccessLayer
{
    public class ProviderServicesDTO
    {
        public int ProviderServiceID { get; set; }
        public int ProviderID { get; set; }
        public int ServiceID { get; set; }
        public string serviceName { get; set; }
        public string description { get; set; }
        public int durationMinutes { get; set; }
        public decimal price { get; set; }

        public ProviderServicesDTO(int ProviderServiceID, int ProviderID , int ServiceID, string serviceName , string description , int durationMinutes , decimal price)
        {
            this.ProviderServiceID = ProviderServiceID;
            this.ProviderID = ProviderID;
            this.ServiceID = ServiceID;
            this.serviceName = serviceName;
            this.description = description;
            this.durationMinutes = durationMinutes;
            this.price = price; 
        }
    }

    public class ProviderServicesData
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static List<ProviderServicesDTO> GetProviderServices(int ProviderID)
        {
            List<ProviderServicesDTO> ProviderService = new List<ProviderServicesDTO>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_GetProviderServices", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProviderID", ProviderID);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProviderService.Add(new ProviderServicesDTO(
                            reader.GetInt32(reader.GetOrdinal("ProviderServiceID")),
                            reader.GetInt32(reader.GetOrdinal("ProviderID")),
                            reader.GetInt32(reader.GetOrdinal("ServiceID")),
                            reader.GetString(reader.GetOrdinal("serviceName")),
                            reader.GetString(reader.GetOrdinal("description")),
                            reader.GetInt32(reader.GetOrdinal("durationMinutes")),
                            reader.GetDecimal(reader.GetOrdinal("price"))
                        ));
                    }
                }
            }
            return ProviderService;
        }

        public static int AddServiceToProvider(int ProviderID, int ServiceID)
        {
            int Result = 0;

            using (SqlConnection connection = new SqlConnection(_connectionString))  {
                using (SqlCommand command = new SqlCommand("SP_AddServiceToProvider", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@ProviderID", SqlDbType.Int).Value = ProviderID;
                    command.Parameters.Add("@ServiceID", SqlDbType.Int).Value = ServiceID;

                    SqlParameter returnParameter = new SqlParameter();
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    returnParameter.SqlDbType = SqlDbType.Int;

                    command.Parameters.Add(returnParameter);

                    connection.Open();

                    command.ExecuteNonQuery();

                    Result = (int)returnParameter.Value;
                }
            }
            return Result;
        }

        public static int DeleteServiceFromProvider(int ProviderID, int ServiceID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteServiceFromProvider", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ProviderID", ProviderID);
                command.Parameters.AddWithValue("@ServiceID", ServiceID);

                SqlParameter returnParameter = new SqlParameter();
                returnParameter.SqlDbType = SqlDbType.Int;
                returnParameter.Direction = ParameterDirection.ReturnValue;

                command.Parameters.Add(returnParameter);

                connection.Open();

                command.ExecuteNonQuery();

                return (int)returnParameter.Value;
            }
        }
    }
}



using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
//https://chatgpt.com/share/6aec7953-42e0-83ec-b142-0159af21bf29

namespace AppointmentBookingDataAccessLayer
{
    public class ServiceProviderDTO
    {
        public int ProviderID { get; set; }

        public int UserID { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Description { get; set; }


        public ServiceProviderDTO(int ProviderID, int UserID, string FullName, string Email, string Phone, string Description)
        {
            this.ProviderID = ProviderID;
            this.UserID = UserID;
            this.FullName = FullName;
            this.Email = Email;
            this.Phone = Phone;
            this.Description = Description;
        }
    }

    public class ServicesProviderData
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static List<ServiceProviderDTO> GetServiceProviders(int ServiceID)
        {
            List<ServiceProviderDTO> ServiceProvider = new List<ServiceProviderDTO>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_GetServiceProviders", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ServiceID", ServiceID);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ServiceProvider.Add(new ServiceProviderDTO(
                            reader.GetInt32(reader.GetOrdinal("ProviderID")),
                            reader.GetInt32(reader.GetOrdinal("UserID")),
                            reader.GetString(reader.GetOrdinal("FullName")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Phone")),
                            reader.GetString(reader.GetOrdinal("Description"))
                        ));
                    }
                }
            }
            return ServiceProvider;
        }
    }
}

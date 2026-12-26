using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AppointmentBookingDataAccessLayer
{
    public class ServiceDTO
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ServiceDTO(int ServiceID, string ServiceName, string Description, int DurationMinutes, decimal Price, bool IsActive)
        {
            this.ServiceID = ServiceID;
            this.ServiceName = ServiceName;
            this.Description = Description;
            this.DurationMinutes = DurationMinutes;
            this.Price = Price;
            this.IsActive = IsActive;
        }
    }

    public class ServiceData
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static List<ServiceDTO> GetAllServices()
        {
            var ServicesList = new List<ServiceDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllServices", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ServicesList.Add(new ServiceDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("ServiceID")),
                                reader.GetString(reader.GetOrdinal("ServiceName")),
                                reader.GetString(reader.GetOrdinal("Description")),
                                reader.GetInt32(reader.GetOrdinal("DurationMinutes")),
                                reader.GetDecimal(reader.GetOrdinal("Price")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive"))
                            ));
                        }
                    }
                }
                return ServicesList;
            }
        }

        public static ServiceDTO GetServiceById(int ServiceID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetServiceById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ServiceID", ServiceID);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ServiceDTO
                        (
                             reader.GetInt32(reader.GetOrdinal("ServiceID")),
                             reader.GetString(reader.GetOrdinal("ServiceName")),
                             reader.GetString(reader.GetOrdinal("Description")),
                             reader.GetInt32(reader.GetOrdinal("DurationMinutes")),
                             reader.GetDecimal(reader.GetOrdinal("Price")),
                             reader.GetBoolean(reader.GetOrdinal("IsActive"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public static int AddService(ServiceDTO ServiceDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_AddServices", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ServiceName", ServiceDTO.ServiceName);
                command.Parameters.AddWithValue("@Description", ServiceDTO.Description);
                command.Parameters.AddWithValue("@DurationMinutes", ServiceDTO.DurationMinutes);
                command.Parameters.AddWithValue("@Price", ServiceDTO.Price);
                command.Parameters.AddWithValue("@IsActive", ServiceDTO.IsActive);

                var outputIdParam = new SqlParameter("@NewServiceID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                connection.Open();
                command.ExecuteNonQuery();

                return (int)outputIdParam.Value;
            }
        }

        public static bool UpdateService(ServiceDTO ServiceDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_UpdateService", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@UserID", ServiceDTO.ServiceID);
                command.Parameters.AddWithValue("@ServiceName", ServiceDTO.ServiceName);
                command.Parameters.AddWithValue("@Description", ServiceDTO.Description);
                command.Parameters.AddWithValue("@DurationMinutes", ServiceDTO.DurationMinutes);
                command.Parameters.AddWithValue("@Price", ServiceDTO.Price);
                command.Parameters.AddWithValue("@IsActive", ServiceDTO.IsActive);

                connection.Open();
                command.ExecuteNonQuery();
                return true;

            }
        }

        public static bool DeleteService(int serviceId)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_DeleteService", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ServiceID", serviceId);

                connection.Open();

                // ✅ تأكد من استخدام ExecuteNonQuery هنا
                int rowsAffected = command.ExecuteNonQuery();

                // إذا تم تحديث صف واحد على الأقل، ترجع true
                return rowsAffected > 0;
            }
        }
    }
}

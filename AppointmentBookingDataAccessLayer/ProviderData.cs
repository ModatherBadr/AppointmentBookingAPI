using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;

namespace AppointmentBookingDataAccessLayer
{
    public class ProviderDTO
    {
        public int ProviderID { get; set; }

        public int UserID { get; set; }

        public string Description { get; set; }

        public ProviderDTO(int providerID, int UserID, string Description)
        {
            this.ProviderID = providerID;
            this.UserID = UserID;
            this.Description = Description;
        }
    }

        public class ProviderData
        {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static List<ProviderDTO> GetAllProviders()
            {
                List<ProviderDTO> providersList = new List<ProviderDTO>();

                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_GetAllProviders", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            providersList.Add(new ProviderDTO(
                                reader.GetInt32(reader.GetOrdinal("ProviderID")),
                                reader.GetInt32(reader.GetOrdinal("UserID")),
                                reader.GetString(reader.GetOrdinal("Description"))
                            ));
                        }
                    }
                }
                return providersList;
            }

            public static ProviderDTO GetProviderByproviderID(int providerID)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_GetProviderByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProviderID", providerID);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ProviderDTO(
                               reader.GetInt32(reader.GetOrdinal("ProviderID")),
                               reader.GetInt32(reader.GetOrdinal("UserID")),
                               reader.GetString(reader.GetOrdinal("Description"))
                            );
                        }
                    }
                }
                return null;
            }

            public static ProviderDTO GetProviderByUserID(int UserID)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_GetProviderByUserID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ProviderDTO(
                               reader.GetInt32(reader.GetOrdinal("ProviderID")),
                               reader.GetInt32(reader.GetOrdinal("UserID")),
                               reader.GetString(reader.GetOrdinal("Description"))
                            );
                        }
                    }
                }
            return null;
        }

            public static int AddProvider(ProviderDTO providerDTO)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_AddProvider", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Description", providerDTO.Description);
                    command.Parameters.AddWithValue("@UserID", providerDTO.UserID);
      
                    SqlParameter newIDParam = new SqlParameter("@NewProviderID", SqlDbType.Int);
                    newIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(newIDParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    return (int)newIDParam.Value;
                }
            }

            public static bool UpdateProvider(ProviderDTO providerDTO)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_UpdateProvider", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@providerID", providerDTO.ProviderID);
                    command.Parameters.AddWithValue("@UserID", providerDTO.UserID);
                    command.Parameters.AddWithValue("@Description", providerDTO.Description);

                connection.Open();

                    int rowsAffected = command.ExecuteNonQuery();
                    return (rowsAffected > 0);
                }
            }

            public static bool DeleteProvider(int providerID)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_DeleteProvider", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProviderID", providerID);

                    connection.Open();

                    int rowsAffected = command.ExecuteNonQuery();
                    return (rowsAffected > 0);
                }
            }
        }
    }

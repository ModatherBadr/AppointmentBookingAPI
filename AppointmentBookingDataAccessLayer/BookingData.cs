using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json.Serialization;

namespace AppointmentBookingDataAccessLayer
{
    public class BookingDTO
    {
        public int BookingID { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerID { get; set; }

        [Range(1, int.MaxValue)]
        public int ProviderID { get; set; }

        [Range(1, int.MaxValue)]
        public int ServiceID { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        [StringLength(50)]
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public BookingDTO(int BookingID, int CustomerID, int ProviderID, int ServiceID, DateTime StartDateTime, DateTime EndDateTime, string Status, DateTime CreatedAt)
        {
            this.BookingID = BookingID;
            this.CustomerID = CustomerID;
            this.ProviderID = ProviderID;
            this.ServiceID = ServiceID;
            this.StartDateTime = StartDateTime;
            this.EndDateTime = EndDateTime;
            this.Status = Status;
            this.CreatedAt = CreatedAt;
        }
    }

    public class BookingData()
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static BookingDTO GetBookingByID(int BookingID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetBookingByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookingID", BookingID);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BookingDTO
                        (
                            reader.GetInt32(reader.GetOrdinal("BookingID")),
                            reader.GetInt32(reader.GetOrdinal("CustomerID")),
                            reader.GetInt32(reader.GetOrdinal("ProviderID")),
                            reader.GetInt32(reader.GetOrdinal("ServiceID")),
                            reader.GetDateTime(reader.GetOrdinal("StartDateTime")),
                            reader.GetDateTime(reader.GetOrdinal("EndDateTime")),
                            reader.GetString(reader.GetOrdinal("Status")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public static BookingDTO GetCustomerBookings(int CustomerID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetCustomerBookings", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CustomerID", CustomerID);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BookingDTO
                        (
                            reader.GetInt32(reader.GetOrdinal("BookingID")),
                            reader.GetInt32(reader.GetOrdinal("CustomerID")),
                            reader.GetInt32(reader.GetOrdinal("ProviderID")),
                            reader.GetInt32(reader.GetOrdinal("ServiceID")),
                            reader.GetDateTime(reader.GetOrdinal("StartDateTime")),
                            reader.GetDateTime(reader.GetOrdinal("EndDateTime")),
                            reader.GetString(reader.GetOrdinal("Status")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public static BookingDTO GetProviderBookings(int ProviderID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetProviderBookings", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProviderID", ProviderID);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BookingDTO
                        (
                            reader.GetInt32(reader.GetOrdinal("BookingID")),
                            reader.GetInt32(reader.GetOrdinal("CustomerID")),
                            reader.GetInt32(reader.GetOrdinal("ProviderID")),
                            reader.GetInt32(reader.GetOrdinal("ServiceID")),
                            reader.GetDateTime(reader.GetOrdinal("StartDateTime")),
                            reader.GetDateTime(reader.GetOrdinal("EndDateTime")),
                            reader.GetString(reader.GetOrdinal("Status")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public static int AddBooking(BookingDTO BookingDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_AddBooking", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CustomerID", BookingDTO.CustomerID);
                command.Parameters.AddWithValue("@ProviderID", BookingDTO.ProviderID);
                command.Parameters.AddWithValue("@ServiceID", BookingDTO.ServiceID);
                command.Parameters.AddWithValue("@StartDateTime", BookingDTO.StartDateTime);
                command.Parameters.AddWithValue("@EndDateTime", (object)BookingDTO.EndDateTime ?? DBNull.Value);
                command.Parameters.AddWithValue("@Status", (object)BookingDTO.Status ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", (object)BookingDTO.CreatedAt ?? DBNull.Value);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }

                return 0;
            }
        }

        public static bool UpdateBookingStatus(BookingDTO BookingDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_UpdateBookingStatus", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookingID", BookingDTO.BookingID);
                command.Parameters.AddWithValue("@Status", BookingDTO.Status);

                connection.Open();
                command.ExecuteNonQuery();
                return true;

            }
        }

        public static bool CancelBooking(int BookingID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_CancelBooking", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookingID", BookingID);

                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);
            }
        }
    }
}

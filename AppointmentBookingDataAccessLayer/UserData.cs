using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text.Json.Serialization;

namespace AppointmentBookingDataAccessLayer
{
    public enum UserRole
    {
        Customer,
        Provider,
        Admin
    }
    public class UserDTO
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]  //we use this line to convert the data in api from 1,2... to (Admin , User...)
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }

        public UserDTO(int UserID, string FullName, string PasswordHash, string Email, string Phone, UserRole Role, bool IsActive)
        {
            this.UserID = UserID;
            this.FullName = FullName;
            this.PasswordHash = PasswordHash;
            this.Email = Email;
            this.Phone = Phone;
            this.Role = Role;
            this.IsActive = IsActive;
        }
    }

    public class UserData()
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public static List<UserDTO> GetAllUsers()
        {
            var UersList = new List<UserDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UersList.Add(new UserDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("UserID")),
                                reader.GetString(reader.GetOrdinal("FullName")),
                                null,
                                reader.GetString(reader.GetOrdinal("Email")),
                                reader.GetString(reader.GetOrdinal("Phone")),
                                (UserRole)Enum.Parse(typeof(UserRole), reader.GetString(reader.GetOrdinal("Role"))),
                                reader.GetBoolean(reader.GetOrdinal("IsActive"))
                            ));
                        }
                    }
                }
                return UersList;
            }
        }

        public static UserDTO GetUserById(int UserID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_GetUserById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserDTO
                        (
                             reader.GetInt32(reader.GetOrdinal("UserID")),
                             reader.GetString(reader.GetOrdinal("FullName")),
                             null,
                             reader.GetString(reader.GetOrdinal("Email")),
                             reader.GetString(reader.GetOrdinal("Phone")),
                             (UserRole)Enum.Parse(typeof(UserRole), reader.GetString(reader.GetOrdinal("Role"))),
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

        public static int AddUser(UserDTO UserDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("usp_AddUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@FullName", UserDTO.FullName);
                command.Parameters.AddWithValue("@Email", UserDTO.Email);
                command.Parameters.AddWithValue("@Phone", UserDTO.Phone);
                command.Parameters.AddWithValue("@Role", UserDTO.Role.ToString());
                command.Parameters.AddWithValue("@IsActive", UserDTO.IsActive);

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(UserDTO.PasswordHash);

                command.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                var outputIdParam = new SqlParameter("@NewUserID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(outputIdParam);

                connection.Open();
                command.ExecuteNonQuery();

                return (int)outputIdParam.Value;
            }
        }

        public static bool UpdateUser(UserDTO UserDTO)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_UpdateUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserDTO.UserID);
                command.Parameters.AddWithValue("@FullName", UserDTO.FullName);
                command.Parameters.AddWithValue("@Email", UserDTO.Email);
                command.Parameters.AddWithValue("@Phone", UserDTO.Phone);
                command.Parameters.AddWithValue("@Role", UserDTO.Role.ToString());
                command.Parameters.AddWithValue("@IsActive", UserDTO.IsActive);

                connection.Open();
                command.ExecuteNonQuery();
                return true;

            }
        }

        public static bool DeleteUser(int UserID)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SP_DeleteUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);

                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);
            }
        }
    }
}

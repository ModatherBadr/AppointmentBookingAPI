using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text.Json.Serialization;

namespace AppointmentBookingDataAccessLayer
{
    public class RefreshTokenRecord
    {
        public int RefreshTokenID { get; set; }

        public int UserID { get; set; }

        public string TokenHash { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string ReplacedByTokenHash { get; set; }
    }

    public class AuthenticatedUserRecord
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }

    public class AuthData
    {
        private static string _connectionString = null!;
        public static void Configure(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }
        public static AuthenticatedUserRecord GetUserForLogin(string email)
        {
            AuthenticatedUserRecord user = null;

            using (SqlConnection connection =
                   new SqlConnection(_connectionString))
            {
                using (SqlCommand command =
                       new SqlCommand("usp_GetUserForLogin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
                        .Value = email;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new AuthenticatedUserRecord
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                PasswordHash = reader["PasswordHash"].ToString(),
                                Role = reader["Role"].ToString(),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                        }
                    }
                }
            }

            return user;
        }


        public static bool AddRefreshToken(int userID, string tokenHash, DateTime expiresAt)
        {
            using (SqlConnection connection =
                new SqlConnection(_connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand("SP_AddRefreshToken", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    command.Parameters.Add("@TokenHash", SqlDbType.Char, 64)
                        .Value = tokenHash;

                    command.Parameters.Add("@ExpiresAt", SqlDbType.DateTime2)
                        .Value = expiresAt;

                    connection.Open();

                    command.ExecuteNonQuery();

                    // If no exception occurred, the operation succeeded.
                    return true;
                }
            }
        }

        public static RefreshTokenRecord GetRefreshTokenByHash(string tokenHash)
        {
            RefreshTokenRecord token = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetRefreshTokenByHash", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@TokenHash", SqlDbType.Char, 64).Value = tokenHash;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            token = new RefreshTokenRecord
                            {
                                RefreshTokenID = Convert.ToInt32(reader["RefreshTokenID"]),

                                UserID = Convert.ToInt32(reader["UserID"]),

                                TokenHash = reader["TokenHash"].ToString(),

                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),

                                ExpiresAt = Convert.ToDateTime(reader["ExpiresAt"]),

                                RevokedAt = reader["RevokedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["RevokedAt"]),

                                ReplacedByTokenHash = reader["ReplacedByTokenHash"] == DBNull.Value ? null : reader["ReplacedByTokenHash"].ToString()
                            };
                        }
                    }
                }
            }

            return token;
        }

        public static bool RotateRefreshToken(string oldTokenHash, string newTokenHash, DateTime newExpiresAt, out int userID)
        {
            userID = 0;

            using (SqlConnection connection =
                new SqlConnection(_connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand("SP_RotateRefreshToken", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@OldTokenHash", SqlDbType.Char, 64)
                        .Value = oldTokenHash;

                    command.Parameters.Add("@NewTokenHash", SqlDbType.Char, 64)
                        .Value = newTokenHash;

                    command.Parameters.Add("@NewExpiresAt", SqlDbType.DateTime2)
                        .Value = newExpiresAt;

                    SqlParameter userIDParameter =
                        command.Parameters.Add("@UserID", SqlDbType.Int);

                    userIDParameter.Direction = ParameterDirection.Output;

                    SqlParameter successParameter =
                        command.Parameters.Add("@Success", SqlDbType.Bit);

                    successParameter.Direction = ParameterDirection.Output;

                    connection.Open();

                    command.ExecuteNonQuery();

                    bool success =
                        successParameter.Value != DBNull.Value &&
                        Convert.ToBoolean(successParameter.Value);

                    if (success)
                    {
                        userID = Convert.ToInt32(userIDParameter.Value);
                    }

                    return success;
                }
            }
        }

        public static bool RevokeRefreshToken(string tokenHash)
        {
            using (SqlConnection connection =
                new SqlConnection(_connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand("SP_RevokeRefreshToken", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@TokenHash", SqlDbType.Char, 64)
                        .Value = tokenHash;

                    SqlParameter successParameter =
                        command.Parameters.Add("@Success", SqlDbType.Bit);

                    successParameter.Direction = ParameterDirection.Output;

                    connection.Open();

                    command.ExecuteNonQuery();

                    return successParameter.Value != DBNull.Value &&
                           Convert.ToBoolean(successParameter.Value);
                }
            }
        }


    }
}


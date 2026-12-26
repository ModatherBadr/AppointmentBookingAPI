using AppointmentBookingDataAccessLayer;
using System.Security.Cryptography;
using System.Text;

namespace AppointmentBookingBusinessLayer
{
    public class AuthBusiness
    {
        public static AuthenticatedUserDTO Login(LoginDTO request)
        {
            // 1. التحقق من المدخلات
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return null;
            }

            // 2. جلب المستخدم من قاعدة البيانات
            var user = AuthData.GetUserForLogin(request.Email);

            // 3. التحقق من وجود المستخدم وصلاحيته
            if (user == null ||
                !user.IsActive ||
                string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return null;
            }

            // 4. التحقق من كلمة المرور (يدعم النص العادي والهاش)
            bool isValid = false;

            // إذا كانت كلمة المرور مشفرة (Hash)
            if (user.PasswordHash.StartsWith("$2a$") ||
                user.PasswordHash.StartsWith("$2b$") ||
                user.PasswordHash.StartsWith("$2y$"))
            {
                isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            }
            else
            {
                // إذا كانت كلمة المرور نصاً عادياً (بيانات قديمة)
                isValid = string.Equals(request.Password, user.PasswordHash, StringComparison.Ordinal);
            }

            if (!isValid)
            {
                return null;
            }

            // 5. إرجاع البيانات
            return new AuthenticatedUserDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        public static string GenerateRefreshToken()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        public static string HashRefreshToken(string refreshToken)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(refreshToken);

            byte[] hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }

        public static bool SaveRefreshToken(int userID, string refreshToken)
        {
            string tokenHash = HashRefreshToken(refreshToken);

            DateTime expiresAt = DateTime.UtcNow.AddDays(7);

            return AuthData.AddRefreshToken(
                userID,
                tokenHash,
                expiresAt
            );
        }

        public static AuthenticatedUserDTO RefreshAccessToken(string refreshToken, out string newRefreshToken)
        {
            newRefreshToken = null;

            // 1. Validate input
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            // 2. Hash received token
            string oldTokenHash = HashRefreshToken(refreshToken);

            // 3. Get token from database
            var storedToken =
                AuthData.GetRefreshTokenByHash(oldTokenHash);

            if (storedToken == null)
                return null;

            // 4. Check expiration and revocation
            if (storedToken.RevokedAt != null || storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                return null;
            }

            // 5. Get user
            var user = UserBusiness.Find(storedToken.UserID);

            if (user == null || !user.IsActive)
                return null;

            // 6. Generate new refresh token
            string generatedToken = GenerateRefreshToken();

            string newTokenHash =
                HashRefreshToken(generatedToken);

            DateTime newExpiresAt =
                DateTime.UtcNow.AddDays(7);

            // 7. Rotate old token with new token
            bool success = AuthData.RotateRefreshToken(
                oldTokenHash,
                newTokenHash,
                newExpiresAt,
                out int rotatedUserID
            );

            if (!success || rotatedUserID != user.UserID)
                return null;

            // 8. Return new refresh token
            newRefreshToken = generatedToken;

            return new AuthenticatedUserDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        public static bool RevokeRefreshToken(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return false;

            string tokenHash = HashRefreshToken(refreshToken);

            return AuthData.RevokeRefreshToken(tokenHash);
        }
    }
}

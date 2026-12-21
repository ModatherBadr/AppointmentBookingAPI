using Microsoft.AspNetCore.Mvc;
using AppointmentBookingBusinessLayer;
using AppointmentBookingAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly ILogger<AuthenticationController> _logger;
        private readonly JwtTokenService _jwtTokenService;

        public AuthenticationController(JwtTokenService jwtTokenService, ILogger<AuthenticationController> logger)
        {
            _jwtTokenService = jwtTokenService;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDTO request)
        {
            // 1. تسجيل بداية محاولة تسجيل الدخول
            _logger.LogInformation("Login attempt started. RequestID: {RequestID}", HttpContext.TraceIdentifier);

            // 2. التحقق من بيانات المستخدم
            var user = AuthBusiness.Login(request);

            if (user == null)
            {
                // 3. تسجيل فشل تسجيل الدخول
                _logger.LogWarning("Login failed. RequestID: {RequestID}", HttpContext.TraceIdentifier);

                return Unauthorized(new
                {
                    Message = "Invalid email or password, or account is inactive."
                });
            }

            // 4. إنشاء JWT Token

            // Generate Access Token
            string accessToken = _jwtTokenService.GenerateToken(user);

            // Generate Refresh Token
            string refreshToken = AuthBusiness.GenerateRefreshToken();

            // Save Refresh Token in Database
            bool saved = AuthBusiness.SaveRefreshToken(
                user.UserID,
                refreshToken
            );

            if (!saved)
            {
                _logger.LogError(
                    "Failed to save Refresh Token. UserID: {UserID}",
                    user.UserID
                );

                return StatusCode(500, new
                {
                    Message = "Could not complete login."
                });
            }

            _logger.LogInformation(
                "Login successful. UserID: {UserID}, Role: {Role}",
                user.UserID,
                user.Role
            );

            return Ok(new
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }



        [AllowAnonymous]
        [HttpPost("RefreshToken")]
        public IActionResult RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest(new
                {
                    Message = "Refresh Token is required."
                });
            }

            // Generate new Refresh Token and validate old one
            var user = AuthBusiness.RefreshAccessToken(
                request.RefreshToken,
                out string newRefreshToken
            );

            if (user == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid or expired Refresh Token."
                });
            }

            // Generate new Access Token
            string newAccessToken = _jwtTokenService.GenerateToken(user);

            return Ok(new
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }




        [AllowAnonymous]
        [HttpPost("RevokeToken")]
        public IActionResult RevokeToken([FromBody] RefreshTokenRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest(new
                {
                    Message = "Refresh Token is required."
                });
            }

            bool revoked = AuthBusiness.RevokeRefreshToken(
                request.RefreshToken
            );

            if (!revoked)
            {
                return BadRequest(new
                {
                    Message = "Invalid or already revoked Refresh Token."
                });
            }

            return Ok(new
            {
                Message = "Refresh Token revoked successfully."
            });
        }

    }
}
 
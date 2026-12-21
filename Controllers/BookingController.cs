using AppointmentBookingBusinessLayer;
using AppointmentBookingDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.Extensions.Logging;


namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/Booking")]


    public class BookingController : ControllerBase
    {
        private readonly ILogger<BookingController> _logger;
        public BookingController(ILogger<BookingController> logger)
        {
            _logger = logger;
        }


        //
        [HttpGet("GetBookingById", Name = "GetBookingById")]
        [Authorize(Roles = "Customer,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<BookingDTO> GetBookingById(int BookingID)
        {
            // 1. تسجيل بداية عملية البحث
            _logger.LogInformation("GetBookingById called. BookingID: {BookingID}", BookingID);

            // 2. التحقق من صحة BookingID
            if (BookingID < 1)
            {
                _logger.LogWarning("Invalid BookingID: {BookingID}", BookingID);

                return BadRequest($"Not accepted ID {BookingID}!");
            }

            // 3. البحث عن الحجز
            AppointmentBookingBusinessLayer.BookingBusiness AppointmentBooking = AppointmentBookingBusinessLayer.BookingBusiness.Find(BookingID);

            if (AppointmentBooking == null)
            {
                _logger.LogWarning("Booking not found. BookingID: {BookingID}", BookingID);

                return NotFound($"Booking with ID {BookingID} not found.");
            }

            // 4. التحقق من الصلاحيات (Ownership Logic)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (String.IsNullOrEmpty(userId) || !int.TryParse(userId, out int authenticatedUserId))
            {
                _logger.LogWarning("Invalid authenticated user ID while accessing BookingID: {BookingID}", BookingID);

                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            if (!isAdmin && AppointmentBooking.CustomerID != authenticatedUserId)
            {
                _logger.LogWarning("Unauthorized booking access attempt. BookingID: {BookingID}", BookingID);

                return Forbid();
            }

            // 5. إرجاع البيانات
            BookingDTO BDTO = AppointmentBooking.BDTO;

            _logger.LogInformation("Booking retrieved successfully. BookingID: {BookingID}", BookingID);

            return Ok(BDTO);
        }



        //
        [HttpGet("GetCustomerBookings", Name = "GetCustomerBookings")]
        [Authorize(Roles = "Customer,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BookingDTO>> GetCustomerBookings(int CustomerID)
        {
            // 1. التحقق من صحة الـ ID
            if (CustomerID < 1)
            {
                return BadRequest($"Not accepted ID {CustomerID}");
            }

            // 2. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، يجب أن يكون الـ CustomerID المطلوب هو نفسه الـ UserID الموجود في التوكن
            if (!isAdmin && CustomerID != authenticatedUserId)
            {
                return Forbid(); // HTTP 403
            }

            // 3. جلب الحجوزات (يجب أن ترجع هذه الدالة قائمة List)
            // ملاحظة: يفضل تسمية المتغير bookings بدلاً من AppointmentBooking لأنه يحمل أكثر من حجز
            var bookings = AppointmentBookingBusinessLayer.BookingBusiness.GetCustomerBookings(CustomerID);

            // 4. التحقق من النتيجة وإرجاعها
            if (bookings == null) // استخدام Any للتأكد من أن القائمة ليست فارغة
            {
                return NotFound($"No bookings found for Customer with ID {CustomerID}.");
            }

            // إذا كانت الدالة في طبقة الأعمال ترجع Entity، يجب تحويلها إلى DTO
            // بافتراض أن الدالة ترجع مباشرة List<BookingDTO>، نرجعها كما هي:
            return Ok(bookings);
        }



        //
        [HttpGet("GetProviderBookings", Name = "GetProviderBookings")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BookingDTO>> GetProviderBookings(int ProviderID)
        {
            // 1. التحقق من صحة الـ ID
            if (ProviderID < 1)
            {
                return BadRequest($"Not accepted ID {ProviderID}");
            }

            // 2. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // ⚠️ هام: الـ ProviderID ليس هو نفسه الـ UserID. 
            // لذلك يجب أن نجلب بيانات المزود أولاً لنتأكد أن الـ UserID الخاص به يطابق التوكن.
            if (!isAdmin)
            {
                // جلب بيانات المزود
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

                // إذا لم يكن موجوداً أو كان الـ UserID الخاص به لا يطابق الشخص المسجل دخوله
                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // HTTP 403
                }
            }

            // 3. جلب الحجوزات
            var bookings = AppointmentBookingBusinessLayer.BookingBusiness.GetProviderBookings(ProviderID);

            // 4. التحقق من النتيجة
            if (bookings == null)
            {
                return NotFound($"No bookings found for Provider with ID {ProviderID}.");
            }

            return Ok(bookings);
        }



        //
        [HttpPost("AddBooking", Name = "AddBooking")]
        [Authorize(Roles = "Customer,Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<BookingDTO> AddBooking([FromBody] BookingDTO AddNewBookingStatus)
        {
            if (AddNewBookingStatus == null || string.IsNullOrEmpty(AddNewBookingStatus.Status))
            {
                return BadRequest("Invalid Booking Status data.");
            }

            // 1. استخراج الـ UserID من التوكن (لتأمين الطلب)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            // 2. تعيين الـ CustomerID من التوكن (حماية)
            bool isAdmin = (User.FindFirstValue(ClaimTypes.Role) == "Admin");
            int customerIdToInsert = isAdmin ? AddNewBookingStatus.CustomerID : authenticatedUserId;

            try
            {
                // 3. استدعاء دالة الإضافة
                var newBooking = new AppointmentBookingBusinessLayer.BookingBusiness(new BookingDTO(
                    AddNewBookingStatus.BookingID,
                    customerIdToInsert,
                    AddNewBookingStatus.ProviderID,
                    AddNewBookingStatus.ServiceID,
                    AddNewBookingStatus.StartDateTime,
                    AddNewBookingStatus.EndDateTime,
                    AddNewBookingStatus.Status,
                    AddNewBookingStatus.CreatedAt
                ));

                // 4. استدعاء دالة الحفظ (ترجع bool)
                bool isSaved = newBooking.Save();

                if (!isSaved)
                {
                    return BadRequest("Failed to save booking.");
                }

                // 5. إرجاع النتيجة
                // بما أننا لا نملك رقم الحجز الجديد هنا (لأن Save ترجع bool)،
                // سنقوم بإرجاع البيانات التي أرسلها المستخدم مع كود 201 (تم الإنشاء بنجاح).
                // ملاحظة: سيظهر رقم الحجز كـ 0 لأنه لم يتم تحديثه في الـ DTO.
                return StatusCode(StatusCodes.Status201Created, AddNewBookingStatus);
            }
            catch (Exception ex)
            {
                // التقاط أخطاء الإجراء المخزن (مثل 50008 للتداخل) وإرجاع رسالة واضحة
                return BadRequest(new { message = ex.Message });
            }
        }



        //
        [HttpPut("UpdateBookingStatus", Name = "UpdateBookingStatus")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<BookingDTO> UpdateBookingStatus(int BookingID, BookingDTO UpdateBookingStatus)
        {
            if (BookingID < 1 || UpdateBookingStatus == null || string.IsNullOrEmpty(UpdateBookingStatus.Status))
            {
                return BadRequest("Invalid Booking data.");
            }

            AppointmentBookingBusinessLayer.BookingBusiness AppointmentBooking = AppointmentBookingBusinessLayer.BookingBusiness.Find(BookingID);

            if (AppointmentBooking == null)
            {
                return NotFound($"Booking with ID {BookingID} not found.");
            }

            AppointmentBooking.Status = UpdateBookingStatus.Status;
            AppointmentBooking.Save();

            return Ok(AppointmentBooking.BDTO);
        }



        //
        [HttpDelete("CancelBooking", Name = "CancelBooking")]
        [Authorize(Roles = "Customer,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult CancelBooking(int BookingID)
        {
            // 1. التحقق من صحة الـ ID
            if (BookingID < 1)
            {
                return BadRequest($"Not accepted ID {BookingID}");
            }

            // 2. جلب الحجز من قاعدة البيانات للتحقق من ملكيته
            var booking = AppointmentBookingBusinessLayer.BookingBusiness.Find(BookingID);
            if (booking == null)
            {
                return NotFound($"Booking with ID {BookingID} not found.");
            }

            // 3. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، وكان صاحب الحجز ليس هو المستخدم الحالي، ارفض الطلب
            if (!isAdmin && booking.CustomerID != authenticatedUserId)
            {
                return Forbid(); // HTTP 403
            }

            // 4. تنفيذ عملية الإلغاء
            if (AppointmentBookingBusinessLayer.BookingBusiness.CancelBooking(BookingID))
            {
                return Ok($"Booking with ID {BookingID} has been Canceled.");
            }
            else
            {
                return NotFound($"Booking with ID {BookingID} not found. no rows Canceled!");
            }
        }
    }
}


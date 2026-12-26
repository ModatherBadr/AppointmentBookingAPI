using Moq;
using Xunit;

namespace AppointmentBooking.Tests
{
    public interface ICalculator
    {
        int Add(int number1, int number2);
    }

    public class UnitTest1
    {
        [Fact] //تخبر xUnit أن الدالة التالية هي اختبار يجب تشغيله
        public void Add_ShouldReturnCorrectResult()
        {
            // Arrange
            var mock = new Mock<ICalculator>();

            mock.Setup(x => x.Add(5, 3)).Returns(8);

            // Act
            int result = mock.Object.Add(5, 3);

            // Assert
            Assert.Equal(8, result);

            mock.Verify(x => x.Add(5, 3), Times.Once);
        }
    }
}





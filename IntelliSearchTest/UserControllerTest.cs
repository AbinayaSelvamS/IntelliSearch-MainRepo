using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

public class UserControllerTests
{
    [Fact]
    public void GetAction_ShouldReturnOk()
    {
        // Arrange
        //var loggerMock = new Mock<ILogger<UserController>>();
        //var controller = new UserController(loggerMock.Object);
        int testUserID = 1;
        // Act
      //  var result = controller.GetAction(testUserID);


        // Assert: Logging verification
        //loggerMock.Verify(
        //    x => x.Log(
        //        LogLevel.Information,
        //        It.IsAny<EventId>(),
        //        It.Is<It.IsAnyType>((v, t) => v.ToString().Contains($"Get User Invoked for {testUserID}")),
        //        null,
        //        It.IsAny<Func<It.IsAnyType, Exception, string>>()),
        //    Times.Once);

        //// Assert: Return type verification
        //Assert.IsType<OkResult>(result);

    }
}

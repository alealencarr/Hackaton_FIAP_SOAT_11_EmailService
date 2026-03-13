using FiapX.EmailService.Models;
using FiapX.EmailService.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FiapX.EmailService.Tests;

public class SmtpEmailSenderTests
{
    [Fact]
    public async Task SendEmailAsync_WhenDisabled_ShouldSimulate()
    {
        // Arrange
        var config = new Mock<IConfiguration>();
        config.Setup(x => x["Email:Enabled"]).Returns("false");
        config.Setup(x => x["Email:FromEmail"]).Returns("noreply@test.com");
        config.Setup(x => x["Email:SmtpHost"]).Returns("smtp.gmail.com");
        config.Setup(x => x["Email:SmtpPort"]).Returns("587");
        config.Setup(x => x["Email:SmtpUser"]).Returns("noreply123@test.com"); 
        var logger = new Mock<ILogger<SmtpEmailSender>>();
        var sender = new SmtpEmailSender(config.Object, logger.Object);

        // Act & Assert - Should not throw
        await sender.SendEmailAsync("test@test.com", "Subject", "Body");
    }
}

public class EmailMessageTests
{
    [Fact]
    public void EmailMessage_ShouldHaveDefaultValues()
    {
        var message = new EmailMessage();
        message.To.Should().BeEmpty();
        message.Subject.Should().BeEmpty();
        message.Body.Should().BeEmpty();
        message.IsHtml.Should().BeTrue();
    }

    [Fact]
    public void EmailMessage_ShouldSetProperties()
    {
        var message = new EmailMessage
        {
            To = "test@test.com",
            Subject = "Test",
            Body = "<p>Test</p>",
            IsHtml = true
        };
        
        message.To.Should().Be("test@test.com");
        message.Subject.Should().Be("Test");
        message.Body.Should().Be("<p>Test</p>");
        message.IsHtml.Should().BeTrue();
    }
}

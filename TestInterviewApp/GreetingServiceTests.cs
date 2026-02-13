using InterviewApp.Models;
using InterviewApp.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.IO;
using TestInterviewApp;
using Xunit;

namespace InterviewApp.Tests;

public class GreetingServiceTests
{
    [Fact]
    public void Run_EnglishLanguage_PrintsTimeGreetingAndEnglishHelloAndConfiguredMessage()
    {
        // Arrange
        var options = Options.Create(new GreetingOptions
        {
            Message = "Welcome to the interview app!",
            Language = "English"
        });

        var logger = new Mock<ILogger<GreetingService>>();

        var timeGreeting = new Mock<ITimeGreetingService>();
        timeGreeting.Setup(x => x.GetTimeGreeting()).Returns("Good morning");

        var service = new GreetingService(options, logger.Object, timeGreeting.Object);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        // Act
        service.Run();

        // Assert
        var output = sw.ToString().Trim();
        Assert.Equal("Good morning. Hello! Welcome to the interview app!", output);

        logger.VerifyLog(LogLevel.Information, "GreetingService starting", Times.Once());
        logger.VerifyLog(LogLevel.Information, "Displaying message", Times.Once());
    }

    [Fact]
    public void Run_ZuluLanguage_PrintsZuluGreeting()
    {
        // Arrange
        var options = Options.Create(new GreetingOptions
        {
            Message = "Siyanibongela gu interview app!",
            Language = "Zulu"
        });

        var logger = new Mock<ILogger<GreetingService>>();

        var timeGreeting = new Mock<ITimeGreetingService>();
        timeGreeting.Setup(x => x.GetTimeGreeting()).Returns("Sanibonani");

        var service = new GreetingService(options, logger.Object, timeGreeting.Object);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        // Act
        service.Run();

        // Assert
        var output = sw.ToString().Trim();
        Assert.Equal("Sanibonani. Sawubona! Siyanibongela gu interview app!", output);
    }


    [Fact]
    public void Run_AfrikaansLanguage_PrintsAfrikaansGreeting()
    {
        // Arrange
        var options = Options.Create(new GreetingOptions
        {
            Message = "Welkom in die interview app!",
            Language = "Afrikaans"
        });

        var logger = new Mock<ILogger<GreetingService>>();

        var timeGreeting = new Mock<ITimeGreetingService>();
        timeGreeting.Setup(x => x.GetTimeGreeting()).Returns("Goeie Middag");

        var service = new GreetingService(options, logger.Object, timeGreeting.Object);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        // Act
        service.Run();

        // Assert
        var output = sw.ToString().Trim();
        Assert.Equal("Goeie Middag. Hallo! Welkom in die interview app!", output);
    }

    [Fact]
    public void Run_UnsupportedLanguage_FallsBackToEnglishAndLogsWarning()
    {
        // Arrange
        var options = Options.Create(new GreetingOptions
        {
            Message = "Welcome to the interview app!",
            Language = "Klingon"
        });

        var logger = new Mock<ILogger<GreetingService>>();

        var timeGreeting = new Mock<ITimeGreetingService>();
        timeGreeting.Setup(x => x.GetTimeGreeting()).Returns("Good evening");

        var service = new GreetingService(options, logger.Object, timeGreeting.Object);

        using var sw = new StringWriter();
        Console.SetOut(sw);

        // Act
        service.Run();

        // Assert
        var output = sw.ToString().Trim();
        Assert.Equal("Good evening. Hello! Welcome to the interview app!", output);

        logger.VerifyLog(LogLevel.Warning, "Unsupported language", Times.Once());
    }
}

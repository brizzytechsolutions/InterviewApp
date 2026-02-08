using InterviewApp.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;

namespace InterviewApp.Services
{
    public class GreetingService : IGreetingService
    {
        private readonly GreetingOptions _options;
        private readonly ILogger<GreetingService> _logger;
        private readonly ITimeGreetingService _timeGreetingService;

        private static readonly Dictionary<string, string> Greetings = new(StringComparer.OrdinalIgnoreCase)
        {
            ["English"] = "Hello",
            ["Afrikaans"] = "Hallo",
            ["Zulu"] = "Sawubona"
        };

        public GreetingService(IOptions<GreetingOptions> options, ILogger<GreetingService> logger, ITimeGreetingService timeGreetingService)
        {
            _options = options.Value;
            _logger = logger;
            _timeGreetingService = timeGreetingService;
        }

        public void Run()
        {
            _logger.LogInformation("GreetingService starting...");

            var language = _options.Language ?? string.Empty;

            if (!Greetings.TryGetValue(language, out var greeting))
            {
                _logger.LogWarning("Unsupported language '{Language}'. Falling back to English.", _options.Language);
                greeting = Greetings["English"];
            }

            var timeGreeting = _timeGreetingService.GetTimeGreeting();
            var message = $"{timeGreeting}. {greeting}! {_options.Message}";

            _logger.LogInformation("Displaying message: {Message}", message);

            Console.WriteLine(message);
        }
    }
}

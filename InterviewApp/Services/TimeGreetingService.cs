using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewApp.Services
{
    public class TimeGreetingService : ITimeGreetingService
    {
        private readonly TimeProvider _timeProvider;

        public TimeGreetingService(TimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }

        public string GetTimeGreeting()
        {
            var now = _timeProvider.GetLocalNow().TimeOfDay;

            if (now < new TimeSpan(12, 0, 0)) return "Good morning";
            if (now < new TimeSpan(18, 0, 0)) return "Good afternoon";
            return "Good evening";
        }
    }
}

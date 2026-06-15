using FlightRoutePlanner.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightRoutePlanner.Price.Rules
{
    public class DayFromDepartureRule : IPricingRule
    {
        public int Priority => 2;
        public decimal Apply( Flight flight, DateTime queryTime)
        {
            var daysFromDeparture = (flight.DepartureTime.Date - queryTime.Date).Days;

            if (daysFromDeparture <= 1)
                return 1.2m;

            if (daysFromDeparture <= 7)
                return 1.15m;

            if (daysFromDeparture <=30)
                return 1.12m;

            return 1.0m;
        }
    }
}

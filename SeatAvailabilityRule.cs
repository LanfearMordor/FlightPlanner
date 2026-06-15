using FlightRoutePlanner.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightRoutePlanner.Price.Rules
{
    public class SeatAvailabilityRule: IPricingRule
    {
        public int Priority => 1;
        public decimal Apply(Flight flight, DateTime queryTime)
        {            
            if (flight.SeatsAvailable < 6)
                return 1.30m;

            if (flight.SeatsAvailable <= 15)
                return 1.20m;

            if (flight.SeatsAvailable <= 30)
                return 1.15m; 

            if (flight.SeatsAvailable <= 45)
                return 1.10m;

            return 1.0m;
        }
    }
}

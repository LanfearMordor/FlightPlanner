using FlightRoutePlanner.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightRoutePlanner.Price.Rules
{
    public interface IPricingRule
    {
        int Priority { get; } //lamda
        decimal Apply(Flight flight, DateTime queryTime);
    }
}

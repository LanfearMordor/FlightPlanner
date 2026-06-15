using FlightRoutePlanner.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightRoutePlanner.Price.Rules
{
    public class PromotionRule: IPricingRule  //coupon discount
    {
        public int Priority => 3;
        private readonly List<Promotion> _promotions;

        public PromotionRule(List<Promotion> promotions) => _promotions = promotions;
        public decimal Apply(Flight flight, DateTime queryTime)
        {
            var activeCoupon = _promotions.
                Where(p => queryTime >= p.ValidFrom && queryTime <= p.ValidTo).
                OrderByDescending(p => p.DiscountPercent).
                FirstOrDefault();


            return activeCoupon == null ? 1.0m : (1 - (activeCoupon.DiscountPercent / 100));  //coupon discountt rate
        }
    }
}

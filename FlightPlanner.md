# Flight Route Planner

## Problem Statement
Build a flight route planner that finds the cheapest route between two cities using a dynamic pricing system. Prices may change based on time, availability, distance, and promotions.


## Data Model

**City (Node)**
- `CityId`, `Name`  //*Each city is a node* 

**Flight**
//*Edges*

The price will be considered as the weights as we have to finf the cheapest route( not shortest)
`BasePrice` = `DistanceKm * 2.5` (computed on the go)


**Promotion**
- `PromoId`,  `DiscountPercent`, `ValidFrom`, `ValidTo`
//*randomly assigning the promo discount rate as of now, for test*

## Graph Representation

`FlightGraph` wraps a `Dictionary<string, List<Flight>>`   handles 1000 cities / 10000 routes efficiently

- Key = Origin city
- Value = List of outgoing flights


## Dynamic Pricing

**Formula:** `Final Price = BasePrice * DynamicFactor`. Dynamic factor is found by multiplying the surcharges. The Promo is selected interactively and applied after surcharges is applied

The ppt mentions the **price = base_price + dynamic_factor** , but factor is a fun(time, availability, promotions) so I have used the multiplied values and then calculate the final price.


### Interface

```csharp
public interface IPricingRule
{
    int Priority { get; }  
    decimal Apply(Flight flight, DateTime queryTime);
}


```
//*Priority will be Seats -> Day left for travel -> Promo codes* (chain of responsibility pattern)

`SeatAvailabilityRule` | less than 5 seats → 1.3x, <15 seats → 1.2x, >30 seats → 1.15x, >45 → 1.0x else 1.0x  |
| `DayFromDepartureRule` | ≤1 day to departure → 1.2x, ≤7 days → 1.15x, ≤30 days → 1.12x, >30 → 1.0x |
| `PromotionRule` | Active promo → `(1 - discountPercent/100)`, else 1.0x |

### Pricing

```csharp
var dynamicFactor = _rules
    .Aggregate(1.0m, (factor, rule) => factor * rule.Apply(flight, queryTime));

return flight.BasePrice * dynamicFactor;
```

//*Rules are sorted by priority at construction. Each rule returns a multiplier, chained via `Aggregate`. Final factor multiplied to base price.*


## Algorithm — Dijkstra
Best for finding the shortest/cheatest optimized solution. Also we do not negative weights we can ignore other algorithms.

### Flow

1. Enqueue origin state — cost 0, `CurrentTime = TravelDate`
2. Dequeue lowest cost state (min-heap `PriorityQueue<SearchState, decimal>`)
3. If `CurrentCity == Destination`,  return result
4. Check visited `(city, stops)` — skip if already processed
5. Check `StopsUsed > MaxStops` → skip
6. For each outbound flight:
   - Skip if `DepartureTime < CurrentTime` ( past flight)
   - Skip if `SeatsAvailable <= 0` (no seats available)
   - Skip if adding this flight creates a cycle (city already in path)
   - Skip if total duration exceeds `MaxDurationMinutes`
   - Calculate price via `PricingEngine.GetPrice(flight, CurrentTime)`
   - Enqueue new state with updated city, cost, stops, time


   ### Visited Set
`HashSet<(string city, int stops)>` — not just city. If single city is used, the hash set would block the cheaper hop path.

//*Priority Queue by design guarentees the min element.*

 Max connections | `StopsUsed > MaxStops → skip` |
Max duration | `totalDuration > MaxDurationMinutes → skip` |
No past flights | `DepartureTime < CurrentTime → skip` |
No seats | `SeatsAvailable <= 0 → skip` |
 No cycles | Check if destination already in current path |


 For round trip, call Search twice. For return journey updadte the `Destination  -> origin` and `travel date to the time of arrival of outbount flight`
 Result stores `OutboundCost` and `ReturnCost` separately;


 ## Design Patterns & Principles

 1. Strategy: IPricingRule, Swap/add pricing rules without changing pricing
 2. Chain of responsibility
 3. Open/Closed: `IPricingRule` interface | New rule = new class, pricing untouched
 4. Dependency Injection : Search is decoupled form pricing and graph
 5. Composition: The pricing consists of rules but it does not know the rule details

 Edge cases:
 - No route found → returns `null`, handled upstream
- Zero seats → flight skipped entirely, not just priced higher
- Multiple active promotions → best discount wins

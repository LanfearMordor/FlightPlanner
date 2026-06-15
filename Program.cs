

using FlightRoutePlanner.Model;
using FlightRoutePlanner.Price.Rules;
using FlightRoutePlanner.Price;
using FlightRoutePlanner.FlightGraph;
using FlightRoutePlanner.Search;

namespace FlightRoutePlanner
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Application: FLight Finder Start.");
            var promotions = Enumerable.Range(0, 3).Select(i => new Promotion
            {
                PromoId = $"PROMO_FLY_{i}",
                DiscountPercent = Random.Shared.Next(5,25),
                ValidFrom = DateTime.Now.AddDays(-1),   //all promo code active, remove later
                ValidTo  = DateTime.Now.AddDays(60),
            }).ToList();

            var engine = new Pricing(new List<IPricingRule>
            {
                new SeatAvailabilityRule(),
                new DayFromDepartureRule(),
                //new PromotionRule(promotions)
            });


            var cities = new List<City>
            {
                new() { CityId = "MUM", CityName = "Mumbai" },
                new() { CityId = "DEL", CityName = "Delhi" },
                new() { CityId = "BLR", CityName = "Bangalore" },
                new() { CityId = "HYD", CityName = "Hyderabad" },
                new() { CityId = "CHE", CityName = "Chennai" }
            };

            var flights = new List<Flight>
            {
                new() { FlightId = "F1", Origin = "MUM", Destination = "DEL", DistanceKm = 1400, DurationMinutes = 120, SeatsAvailable = 5, DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(120) },
                new() { FlightId = "F2", Origin = "MUM", Destination = "BLR", DistanceKm = 900, DurationMinutes = 90, SeatsAvailable = 50, DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(90) },
                new() { FlightId = "F3", Origin = "BLR", Destination = "DEL", DistanceKm = 1700, DurationMinutes = 150, SeatsAvailable = 8, DepartureTime = DateTime.Now.AddDays(1).AddMinutes(150), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(300) },
                new() { FlightId = "F4", Origin = "DEL", Destination = "HYD", DistanceKm = 1200, DurationMinutes = 110,  SeatsAvailable = 30, DepartureTime = DateTime.Now.AddDays(2), ArrivalTime = DateTime.Now.AddDays(2).AddMinutes(110) },
                new() { FlightId = "F5", Origin = "MUM", Destination = "HYD", DistanceKm = 700, DurationMinutes = 80,  SeatsAvailable = 2, DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(80) },
                new() { FlightId = "F5b", Origin = "MUM", Destination = "HYD", DistanceKm = 700, DurationMinutes = 80,  SeatsAvailable = 2, DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(80) },
                new() { FlightId = "F6", Origin = "HYD", Destination = "CHE", DistanceKm = 500, DurationMinutes = 60, SeatsAvailable = 45, DepartureTime = DateTime.Now.AddDays(2).AddMinutes(150), ArrivalTime = DateTime.Now.AddDays(2).AddMinutes(210) },
                new() { FlightId = "F7", Origin = "MUM", Destination = "CHE", DistanceKm = 1300, DurationMinutes = 130, SeatsAvailable = 15, DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(130) },
                new() { FlightId = "F8", Origin = "CHE", Destination = "DEL", DistanceKm = 2100, DurationMinutes = 180, SeatsAvailable = 20, DepartureTime = DateTime.Now.AddDays(2).AddMinutes(240), ArrivalTime = DateTime.Now.AddDays(2).AddMinutes(420) },
                new() { FlightId = "F9", Origin = "BLR", Destination = "CHE", DistanceKm = 300, DurationMinutes = 45, SeatsAvailable = 60, DepartureTime = DateTime.Now.AddDays(1).AddMinutes(120), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(165) },
                new() { FlightId = "F10", Origin = "DEL",Destination = "MUM", DistanceKm = 1400, DurationMinutes = 120, SeatsAvailable = 3, DepartureTime = DateTime.Now.AddDays(3), ArrivalTime = DateTime.Now.AddDays(3).AddMinutes(120) },
                new() { FlightId = "F11", Origin = "DEL", Destination = "HYD", DistanceKm = 1200, DurationMinutes = 110, SeatsAvailable = 30, DepartureTime = DateTime.Now.AddDays(4), ArrivalTime = DateTime.Now.AddDays(4).AddMinutes(110) },
                new() { FlightId = "F12", Origin = "CHE", Destination = "DEL", DistanceKm = 2100, DurationMinutes = 180, SeatsAvailable = 20,DepartureTime = DateTime.Now.AddDays(1).AddMinutes(310), ArrivalTime = DateTime.Now.AddDays(1).AddMinutes(490) },  // 3hr layover after F7
            };

            var graph = new FlightGraphs();
            flights.ForEach(f => f.BasePrice = f.DistanceKm * 2.5m);
            flights.ForEach(f => graph.AddFlight(f));

            //Console.WriteLine(graph.GetFlights("MUM").Count);


            try
            {
                var search = new DijkstraSearch(graph, engine);

                var request = new SearchRequest
                {
                    Origin = "MUM",
                    Destination = "DEL",
                    TravelDate = DateTime.Now,
                    MaxStops = 1,
                    MaxDurationMinutes = 200,
                    IsRoundTrip = true,
                };


                Console.WriteLine("Available promo codes:");
                promotions.ForEach(p => Console.WriteLine($"{p.PromoId} - {p.DiscountPercent}% off"));
                Console.WriteLine("Enter promo code or press Enter to skip:");
                var input = Console.ReadLine();

                var selectedPromo = promotions.FirstOrDefault(p => p.PromoId == input?.ToUpper().Trim());
                //Console.WriteLine(graph.GetFlights("DEL").Count);

                request.SelectedPromo = selectedPromo;
                var result = request.IsRoundTrip ? search.RoundTrip(request) : search.Search(request);

                if (result == null)
                {
                    //Logger.LogError($"No route found: {request.Origin} → {request.Destination}");

                    Console.WriteLine($"No route found: {request.Origin} → {request.Destination}");
                }

                else
                {
                    Console.WriteLine("\n========== FLIGHT SUMMARY ==========");
                    //Console.WriteLine($"Total Cost: {Math.Round(result.TotalCost,2)}");
                    Console.WriteLine($"Trip Type: {(request.IsRoundTrip ? "Round Trip" : "One Way")}");
                    Console.WriteLine("\n--- Outbound ---");
                    Console.WriteLine($"Outbound Stops: {result.OutboundStops}");

                    if (request.IsRoundTrip)
                    {
                        Console.WriteLine("\n--- Return ---");
                        Console.WriteLine($"Return Stops: {result.ReturnStops}");
                    }

                    //Console.WriteLine($"\nTotal Stops: {result.TotalStops}");
                    result.Path.ForEach(f => Console.WriteLine($"{f.Origin} → {f.Destination} | {f.DurationMinutes} mins"));



                    Console.WriteLine("\n--- Total ---");
                    Console.WriteLine($"  Total Cost: ₹{result.TotalCost} | Total Stops: {result.TotalStops}");
                    Console.WriteLine("=====================================\n");
                }

            }

            catch ( Exception ex )
            {
                Console.WriteLine($"Error Processing the flight route.");
            }
            

        }
    }
}
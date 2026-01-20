using System;
using System.Collections.Generic;
using System.Linq;

namespace ParkingLotSystem
{
    // ---------------- ENUMS ----------------
    public enum VehicleType { Bike, Car, Truck }
    public enum SpotType { Bike, Car, Truck }

    // ---------------- VEHICLE ----------------
    public abstract class Vehicle
    {
        public string Number { get; }
        public VehicleType Type { get; }

        protected Vehicle(string number, VehicleType type)
        {
            Number = number;
            Type = type;
        }
    }

    public class Bike : Vehicle
    {
        public Bike(string number) : base(number, VehicleType.Bike) { }
    }

    public class Car : Vehicle
    {
        public Car(string number) : base(number, VehicleType.Car) { }
    }

    public class Truck : Vehicle
    {
        public Truck(string number) : base(number, VehicleType.Truck) { }
    }

    // ---------------- PARKING SPOT ----------------
    public class ParkingSpot
    {
        public int SpotId { get; }
        public SpotType SpotType { get; }
        public bool IsFree { get; private set; } = true;
        public Vehicle ParkedVehicle { get; private set; }

        public ParkingSpot(int id, SpotType type)
        {
            SpotId = id;
            SpotType = type;
        }

        public bool CanFitVehicle(Vehicle vehicle)
        {
            return IsFree && SpotType == (SpotType)vehicle.Type;
        }

        public void Park(Vehicle vehicle)
        {
            ParkedVehicle = vehicle;
            IsFree = false;
        }

        public void UnPark()
        {
            ParkedVehicle = null;
            IsFree = true;
        }
    }

    // ---------------- FLOOR ----------------
    public class ParkingFloor
    {
        public int FloorNumber { get; }
        private readonly List<ParkingSpot> _spots;

        public ParkingFloor(int floorNumber, List<ParkingSpot> spots)
        {
            FloorNumber = floorNumber;
            _spots = spots;
        }

        public ParkingSpot GetAvailableSpot(Vehicle vehicle)
        {
            return _spots.FirstOrDefault(s => s.CanFitVehicle(vehicle));
        }
    }

    // ---------------- TICKET ----------------
    public class ParkingTicket
    {
        public string TicketId { get; } = Guid.NewGuid().ToString();
        public DateTime EntryTime { get; } = DateTime.Now;
        public Vehicle Vehicle { get; }
        public ParkingSpot Spot { get; }

        public ParkingTicket(Vehicle vehicle, ParkingSpot spot)
        {
            Vehicle = vehicle;
            Spot = spot;
        }
    }

    // ---------------- PRICING STRATEGY ----------------
    public interface IPricingStrategy
    {
        decimal CalculateFee(DateTime entry, DateTime exit);
    }

    public class HourlyPricingStrategy : IPricingStrategy
    {
        private readonly decimal _ratePerHour;

        public HourlyPricingStrategy(decimal ratePerHour)
        {
            _ratePerHour = ratePerHour;
        }

        public decimal CalculateFee(DateTime entry, DateTime exit)
        {
            var hours = Math.Ceiling((exit - entry).TotalHours);
            return (decimal)hours * _ratePerHour;
        }
    }

    // ---------------- PARKING LOT ----------------
    public class ParkingLot
    {
        private readonly List<ParkingFloor> _floors;
        private readonly IPricingStrategy _pricingStrategy;

        public ParkingLot(List<ParkingFloor> floors, IPricingStrategy pricingStrategy)
        {
            _floors = floors;
            _pricingStrategy = pricingStrategy;
        }

        public ParkingTicket ParkVehicle(Vehicle vehicle)
        {
            foreach (var floor in _floors)
            {
                var spot = floor.GetAvailableSpot(vehicle);
                if (spot != null)
                {
                    spot.Park(vehicle);
                    Console.WriteLine($"Vehicle {vehicle.Number} parked at Spot {spot.SpotId} on Floor {floor.FloorNumber}");
                    return new ParkingTicket(vehicle, spot);
                }
            }
            throw new Exception("No available parking spot");
        }

        public decimal UnParkVehicle(ParkingTicket ticket)
        {
            ticket.Spot.UnPark();
            var fee = _pricingStrategy.CalculateFee(ticket.EntryTime, DateTime.Now);
            Console.WriteLine($"Vehicle {ticket.Vehicle.Number} exited. Fee: {fee}");
            return fee;
        }
    }

    class Program
    {
        static void Main3232323(string[] args)
        {
            // Setup parking floors
            var floor1 = new ParkingFloor(1, new List<ParkingSpot>
            {
                new ParkingSpot(1, SpotType.Car),
                new ParkingSpot(2, SpotType.Bike),
                new ParkingSpot(3, SpotType.Truck)
            });

            var floor2 = new ParkingFloor(2, new List<ParkingSpot>
            {
                new ParkingSpot(4, SpotType.Car),
                new ParkingSpot(5, SpotType.Car)
            });

            var parkingLot = new ParkingLot(
                new List<ParkingFloor> { floor1, floor2 },
                new HourlyPricingStrategy(50)
            );

            // Vehicles
            Vehicle car = new Car("MH12-1234");
            Vehicle bike = new Bike("MH12-5678");

            // Entry
            var carTicket = parkingLot.ParkVehicle(car);
            var bikeTicket = parkingLot.ParkVehicle(bike);

            // Simulate time
            System.Threading.Thread.Sleep(2000);

            // Exit
            parkingLot.UnParkVehicle(carTicket);
            parkingLot.UnParkVehicle(bikeTicket);

        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Reservation
    {
        public Guid Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CustomerId { get; set; }
        public string? HotelId { get; set; }
        public string? RoomId { get; set; }
        public string? FlightNumber { get; set; }
        public decimal Price { get; set; }

        private Reservation(Guid id, DateTime startDate, DateTime endDate, string customerId, string? hotelId, string? roomId, string? flightNumber, decimal price)
        {
            Id = id;
            StartDate = startDate;
            EndDate = endDate;
            CustomerId = customerId;
            HotelId = hotelId;
            RoomId = roomId;
            FlightNumber = flightNumber;
            Price = price;
        }

        public static Reservation Create(Guid id, DateTime startDate, DateTime endDate, string customerId, string? hotelId, string? roomId, string? flightNumber, decimal price)
        {
            if (startDate >= endDate)
            {
                throw new ArgumentException("Start date must be before end date.");
            }
            if (price < 0)
            {
                throw new ArgumentException("Price cannot be negative.");
            }
            return new Reservation(id, startDate, endDate, customerId, hotelId, roomId, flightNumber, price);
        }
    }
}

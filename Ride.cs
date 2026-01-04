using SQLite;
using System;

namespace taxi_app
{
    public class Ride
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string StartLocation { get; set; } = string.Empty; // Initialize with default value
        public string EndLocation { get; set; } = string.Empty; // Initialize with default value
        public double Distance { get; set; }
        public double Cost { get; set; }
        public string RideType { get; set; } = "Standard"; // Initialize with default value
        public DateTime RideDate { get; set; } = DateTime.Now;
    }
}
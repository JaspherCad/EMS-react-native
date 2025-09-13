using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetApiProject.Models
{
    // "ems_base": {
    //     "base_id": 166,
    //     "base_name": "166 Base - CHO Office, Barangay Sto.niño",
    //     "coords": [
    //         14.6399746,
    //         121.0965973
    //     ],
    //     "distance_km": 1.1733404026496732,
    //     "time_min": 1.7600106039745098,
    //     "is_road_distance": false
    // },
    public class EmsBase
    {

        public int Id { get; set; }
        public string BaseName { get; set; } = string.Empty;

        // Remove List<double> Coords since it's not EF compatible
        // Use individual Latitude and Longitude instead
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string Status { get; set; } = "Available"; // Available, Unavailable, ... 

        // These fields are calculated dynamically, not stored
        // public double DistanceKm { get; set; }
        // public double TimeMin { get; set; }
        // public bool IsRoadDistance { get; set; }

        public DateTime LastAvailableTime { get; set; } = DateTime.UtcNow;

        //one to many dispatch
        public ICollection<Dispatch> Dispatches { get; set; } = new List<Dispatch>();
        public ICollection<ApplicationUser> Drivers { get; set; } = new List<ApplicationUser>();


    }
}
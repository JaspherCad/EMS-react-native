using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetApiProject.Models
{
    // "hospital": {
    //     "id": 1,
    //     "name": "Amang Rodriguez Memorial Medical Center",
    //     "level": "3",
    //     "coords": [
    //         14.6361025,
    //         121.0984445
    //     ],
    //     "distance_km": 1.5543661172970407
    // },
    public class Hospital
    {
        public int Id { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        
        // Remove List<double> Coords since it's not EF compatible
        // Use individual Latitude and Longitude instead
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        
        // This field is calculated dynamically, not stored
        // public double DistanceKm { get; set; }

        public bool HasER { get; set; } = true;

        //one to many dispatch
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace AspNetApiProject.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;

        // the input data to dispatch.cs

        public string Severity { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Navigation property - one patient can have multiple dispatches (optional)
        public ICollection<Dispatch> Dispatches { get; set; } = new List<Dispatch>();
   }
}
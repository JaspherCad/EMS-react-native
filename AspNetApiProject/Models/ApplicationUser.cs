using System;
using Microsoft.AspNetCore.Identity;

namespace AspNetApiProject.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? FullName { get; set; }

        //add if driver WHICH EMS BASE THEY BELONG TO??????????
        public int? EmsBaseId { get; set; }
        
        public EmsBase? EmsBase { get; set; }
        
        
    }
}
using System.Collections.Generic;
using System.Data.Entity;

namespace WindsHotelManagement.Models
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext() : base("HotelConnection")
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
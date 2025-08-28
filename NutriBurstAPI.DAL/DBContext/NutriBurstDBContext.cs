using Microsoft.EntityFrameworkCore;
using NutriBurstAPI.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NutriBurstAPI.DAL.DBContext
{
    public class NutriBurstDBContext : DbContext
    {
        public NutriBurstDBContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<PatientsNb> PatientsNb { get; set; }
    }
}

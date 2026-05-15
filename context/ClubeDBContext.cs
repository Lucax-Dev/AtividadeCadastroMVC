using FUTEBOL_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace FUTEBOL_MVC.context
{
    public class ClubeDBContext : DbContext
    {
        public ClubeDBContext(DbContextOptions<ClubeDBContext> options) : base(options){}

        public DbSet<Clube> Clube{get; set;}
    }
}
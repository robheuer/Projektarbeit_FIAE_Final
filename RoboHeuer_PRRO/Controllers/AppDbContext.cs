using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Controllers
{
    public  class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<UserViewModel> UserTable { get; set; }
        public DbSet<BlackJackViewModel> Score_BlackJack { get; set; }

        public DbSet<CardViewModel> Karten { get; set; }

    }
}

using Microsoft.EntityFrameworkCore;
using static SocialnaPoistovnaProjekt.Components.Pages.Home;

namespace SocialnaPoistovnaProjekt.Data.DatabaseContext
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<ApiUnitOfAccountResponse> UnitOfAccounts { get; set; }
    }
}
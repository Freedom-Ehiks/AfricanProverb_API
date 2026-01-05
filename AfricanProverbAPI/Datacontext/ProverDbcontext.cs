using AfricanProverAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AfricanProverAPI.DataContext
{
    public class ProverDbcontext:DbContext
    {
        public  ProverDbcontext(DbContextOptions<ProverDbcontext> options): base (options){}
        public DbSet<AfricanProverb> ProverbTable { get; set; }
        public DbSet<AfricanProverb> AfricanProverbs { get; set; }
    }
}

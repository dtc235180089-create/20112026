using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class _20112026Context(DbContextOptions<_20112026Context> options) : IdentityDbContext(options)
{
    public DbSet<_20112026.Models.Product> Product { get; set; } = default!;

}

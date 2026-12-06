
using Microsoft.EntityFrameworkCore;

namespace Selskabslojer.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
}

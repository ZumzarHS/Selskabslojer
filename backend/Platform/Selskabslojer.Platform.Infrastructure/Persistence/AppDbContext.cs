
using Microsoft.EntityFrameworkCore;

namespace Selskabslojer.Platform.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
}

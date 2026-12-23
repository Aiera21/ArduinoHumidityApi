using Microsoft.EntityFrameworkCore;
using Models;

namespace Data;

public class GardenDbContext : DbContext {
    public DbSet<HumiditySensor> HumiditySensors { get; set; }
    public DbSet<ArchivedSensor> ArchivedSensors { get; set; }

    public GardenDbContext(DbContextOptions<GardenDbContext> options) : base(options)
    {
    }
}
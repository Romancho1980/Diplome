using ConsoleTest01.Entity.TestGeoSystem;
using Microsoft.EntityFrameworkCore;
using ParamLibrary.Serialization.Extensions;

namespace ConsoleTest01.MyDbContext
{
    public class DataDBContext : DbContext
    {
        public DbSet<GeoSystem_01> GeoSystem { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
           @"Server=(localdb)\mssqllocaldb;
              Database=GeoSystemDb_01;
              Trusted_Connection=True;
              MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Подключаем ParamLibrary для всех сущностей
            modelBuilder.UseParamLibrary(); // по умолчанию ищет свойство "Params"




            //modelBuilder.Entity<GeoSystem_01>(entity =>
            //{
            //    entity.ToTable("GeoSystems");

            //    entity.HasKey(x => x.Id);

            //    entity.Property(x => x.Name)
            //          .IsRequired()
            //          .HasMaxLength(256);

            //    entity.Property(x => x.Params)
            //          .HasConversion<ParameterCollectionConverter>()
            //          .HasColumnType("nvarchar(max)");
            //});
        }
    }
}

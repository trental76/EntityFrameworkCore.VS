using EntityFrameworkCore.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkCore.Data.Configurations
{
    internal class CoachConfiguration : IEntityTypeConfiguration<Coach>
    {
        public void Configure(EntityTypeBuilder<Coach> builder)
        {
            builder.HasData(
                new Coach { Id = 1, Name = "Jose Mourinho", CreatedDate = new DateTime(2025, 1, 25) },
                new Coach { Id = 2, Name = "Pop Gvardiola", CreatedDate = new DateTime(2025, 1, 25) },
                new Coach { Id = 3, Name = "Trenoir Willams", CreatedDate = new DateTime(2025, 1, 25) });
        }
    }
}

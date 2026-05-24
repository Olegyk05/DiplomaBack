using CourseWorkBack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseWorkBack.Configurations
{
    public class FullOderConfiguration : IEntityTypeConfiguration<FullOder>
    {
        public void Configure(EntityTypeBuilder<FullOder> builder)
        {
            builder.HasNoKey();
        }
    }
}

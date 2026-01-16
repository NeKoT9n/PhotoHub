using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhotoService.Domain.ValueTypes;
using PhotoService.Infostructure.DataAccess.Entities;

namespace PhotoService.Infostructure.DataAccess.Configurations;

internal class PhotoEntityConfiguration : IEntityTypeConfiguration<PhotoEntity>
{
    public void Configure(EntityTypeBuilder<PhotoEntity> builder)
    {
        builder
            .HasKey(x => x.Id);

        builder
            .Property(x => x.Path)
            .HasMaxLength(PhotoPath.MAX_LENGTH);
    }
}
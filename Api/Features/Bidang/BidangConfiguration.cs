using Api.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Features.Bidang;

public sealed class BidangConfiguration : IEntityTypeConfiguration<Bidang>
{
    public void Configure(EntityTypeBuilder<Bidang> entity)
    {
        entity.ToTable("bidangs");
        entity.HasKey(bidang => bidang.Id);
        entity.Property(bidang => bidang.Id).UseIdentityAlwaysColumn();
        entity.Property(bidang => bidang.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(bidang => bidang.Uuid).HasMethod("hash");
        entity.Property(bidang => bidang.NamaBidang).HasMaxLength(255).IsRequired();
        entity.MapColumns();
    }
}

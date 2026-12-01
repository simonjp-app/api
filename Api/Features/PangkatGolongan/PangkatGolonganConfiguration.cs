using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.PangkatGolongan;

public sealed class PangkatGolonganConfiguration : IEntityTypeConfiguration<PangkatGolongan>
{
    public void Configure(EntityTypeBuilder<PangkatGolongan> entity)
    {
        entity.ToTable("pangkat_golongans");
        entity.HasKey(pangkatGolongan => pangkatGolongan.Id);
        entity.Property(pangkatGolongan => pangkatGolongan.Id).UseIdentityAlwaysColumn();
        entity.Property(pangkatGolongan => pangkatGolongan.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(pangkatGolongan => pangkatGolongan.Uuid).HasMethod("hash");
        entity.Property(pangkatGolongan => pangkatGolongan.Jenjang).HasMaxLength(255).IsRequired();
        entity.Property(pangkatGolongan => pangkatGolongan.Pangkat).HasMaxLength(255).IsRequired();
        entity.Property(pangkatGolongan => pangkatGolongan.Golongan).HasMaxLength(255).IsRequired();
        entity.Property(pangkatGolongan => pangkatGolongan.Ruang).HasMaxLength(255).IsRequired();
        entity.MapColumns();
    }
}

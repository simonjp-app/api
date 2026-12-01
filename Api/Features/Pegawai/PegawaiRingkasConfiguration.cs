using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.Pegawai;

public sealed class PegawaiRingkasConfiguration : IEntityTypeConfiguration<PegawaiRingkas>
{
    public void Configure(EntityTypeBuilder<PegawaiRingkas> entity)
    {
        entity.ToTable("pegawais");
        entity.HasKey(pegawai => pegawai.Id);
        entity.Property(pegawai => pegawai.Id).UseIdentityAlwaysColumn();
        entity.Property(pegawai => pegawai.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(pegawai => pegawai.Uuid).HasMethod("hash");
        entity.Property(pegawai => pegawai.Nip).HasMaxLength(255).IsRequired();
        entity.Property(pegawai => pegawai.Nama).HasMaxLength(255).IsRequired();
        entity.HasIndex(pegawai => pegawai.Nip).IsUnique();
        entity.MapColumns();
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.JenisPelatihan;

public sealed class JenisPelatihanConfiguration : IEntityTypeConfiguration<JenisPelatihan>
{
    public void Configure(EntityTypeBuilder<JenisPelatihan> entity)
    {
        entity.ToTable("jenis_pelatihans");
        entity.HasKey(jenisPelatihan => jenisPelatihan.Id);
        entity.Property(jenisPelatihan => jenisPelatihan.Id).UseIdentityAlwaysColumn();
        entity.Property(jenisPelatihan => jenisPelatihan.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(jenisPelatihan => jenisPelatihan.Uuid).HasMethod("hash");
        entity.Property(jenisPelatihan => jenisPelatihan.NamaJenisPelatihan).HasMaxLength(255).IsRequired();
        entity.MapColumns();
    }
}

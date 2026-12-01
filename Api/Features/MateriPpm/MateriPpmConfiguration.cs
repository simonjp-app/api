using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.MateriPpm;

public sealed class MateriPpmConfiguration : IEntityTypeConfiguration<MateriPpm>
{
    public void Configure(EntityTypeBuilder<MateriPpm> entity)
    {
        entity.ToTable("materi_ppms");
        entity.HasKey(materiPpm => materiPpm.Id);
        entity.Property(materiPpm => materiPpm.Id).UseIdentityAlwaysColumn();
        entity.Property(materiPpm => materiPpm.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(materiPpm => materiPpm.Uuid).HasMethod("hash");
        entity.Property(materiPpm => materiPpm.NomorSurat).HasMaxLength(255);
        entity.Property(materiPpm => materiPpm.NamaPemateri).HasMaxLength(255);
        entity.Property(materiPpm => materiPpm.MateriPengembangan).HasMaxLength(255).IsRequired();
        entity.Property(materiPpm => materiPpm.LinkMateri).HasMaxLength(255);
        entity.Property(materiPpm => materiPpm.LinkDokumentasi).HasMaxLength(255);
        entity.MapColumns();
    }
}

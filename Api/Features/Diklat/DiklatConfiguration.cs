using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.Diklat;

public sealed class DiklatConfiguration : IEntityTypeConfiguration<Diklat>
{
    public void Configure(EntityTypeBuilder<Diklat> entity)
    {
        entity.ToTable("diklats", table =>
            table.HasCheckConstraint("diklats_tanggal_check", "sampai_tanggal_pelaksanaan >= dari_tanggal_pelaksanaan"));
        entity.HasKey(diklat => diklat.Id);
        entity.Property(diklat => diklat.Id).UseIdentityAlwaysColumn();
        entity.Property(diklat => diklat.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(diklat => diklat.Uuid).HasMethod("hash");
        entity.Property(diklat => diklat.NomorSurat).HasMaxLength(255).IsRequired();
        entity.Property(diklat => diklat.MateriPengembangan).HasMaxLength(255).IsRequired();
        entity.Property(diklat => diklat.Filename).HasMaxLength(255);
        entity.HasOne(diklat => diklat.Pegawai)
            .WithMany()
            .HasForeignKey(diklat => diklat.PegawaiId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(diklat => diklat.JenisPelatihan)
            .WithMany()
            .HasForeignKey(diklat => diklat.JenisPelatihanId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.MapColumns();
    }
}

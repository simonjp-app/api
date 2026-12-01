using Api.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Features.BelajarMandiri;

public sealed class BelajarMandiriConfiguration : IEntityTypeConfiguration<BelajarMandiri>
{
    public void Configure(EntityTypeBuilder<BelajarMandiri> entity)
    {
        entity.ToTable("belajar_mandiris", table =>
            table.HasCheckConstraint("belajar_mandiris_jumlah_jam_check", "jumlah_jam >= 1"));
        entity.HasKey(pelatihan => pelatihan.Id);
        entity.Property(pelatihan => pelatihan.Id).UseIdentityAlwaysColumn();
        entity.Property(pelatihan => pelatihan.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(pelatihan => pelatihan.Uuid).HasMethod("hash");
        entity.Property(pelatihan => pelatihan.MateriPengembangan).HasMaxLength(255).IsRequired();
        entity.Property(pelatihan => pelatihan.Filename).HasMaxLength(255);
        entity.HasOne(pelatihan => pelatihan.Pegawai)
            .WithMany()
            .HasForeignKey(pelatihan => pelatihan.PegawaiId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.MapColumns();
    }
}

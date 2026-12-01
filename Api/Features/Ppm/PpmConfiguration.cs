using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.Ppm;

public sealed class PpmConfiguration : IEntityTypeConfiguration<Ppm>
{
    public void Configure(EntityTypeBuilder<Ppm> entity)
    {
        entity.ToTable("ppms", table =>
            table.HasCheckConstraint("ppms_jumlah_jam_pelatihan_check", "jumlah_jam_pelatihan >= 1"));
        entity.HasKey(ppm => ppm.Id);
        entity.Property(ppm => ppm.Id).UseIdentityAlwaysColumn();
        entity.Property(ppm => ppm.Uuid).HasDefaultValueSql("gen_random_uuid()");
        entity.HasIndex(ppm => ppm.Uuid).HasMethod("hash");
        entity.Property(ppm => ppm.NomorSurat).HasMaxLength(255).IsRequired();
        entity.Property(ppm => ppm.MateriPengembangan).HasMaxLength(255).IsRequired();
        entity.HasOne(ppm => ppm.Pegawai)
            .WithMany()
            .HasForeignKey(ppm => ppm.PegawaiId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.MapColumns();
    }
}

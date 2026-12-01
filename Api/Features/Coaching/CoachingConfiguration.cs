using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Api.Common;
namespace Api.Features.Coaching;

public sealed class CoachingConfiguration : IEntityTypeConfiguration<Coaching>
{
    public void Configure(EntityTypeBuilder<Coaching> entity)
    {
        entity.ToTable("coachings", table =>
            table.HasCheckConstraint("coachings_jumlah_jam_check", "jumlah_jam >= 1"));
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

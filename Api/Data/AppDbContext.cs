using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Text;
using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PegawaiRingkas> Pegawais => Set<PegawaiRingkas>();
    public DbSet<Bidang> Bidangs => Set<Bidang>();
    public DbSet<JenisPelatihan> JenisPelatihans => Set<JenisPelatihan>();
    public DbSet<PangkatGolongan> PangkatGolongans => Set<PangkatGolongan>();
    public DbSet<BelajarMandiri> BelajarMandiris => Set<BelajarMandiri>();
    public DbSet<Coaching> Coachings => Set<Coaching>();
    public DbSet<Lc> Lcs => Set<Lc>();
    public DbSet<Mentoring> Mentorings => Set<Mentoring>();
    public DbSet<Seminar> Seminars => Set<Seminar>();
    public DbSet<Webinar> Webinars => Set<Webinar>();
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<Diklat> Diklats => Set<Diklat>();
    public DbSet<Ppm> Ppms => Set<Ppm>();
    public DbSet<MateriPpm> MateriPpms => Set<MateriPpm>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PegawaiRingkas>(entity =>
        {
            entity.ToTable("pegawais");
            entity.HasKey(pegawai => pegawai.Id);
            entity.Property(pegawai => pegawai.Id).UseIdentityAlwaysColumn();
            entity.Property(pegawai => pegawai.Uuid).HasDefaultValueSql("gen_random_uuid()");
            entity.HasIndex(pegawai => pegawai.Uuid).HasMethod("hash");
            entity.Property(pegawai => pegawai.Nip).HasMaxLength(255).IsRequired();
            entity.Property(pegawai => pegawai.Nama).HasMaxLength(255).IsRequired();
            entity.HasIndex(pegawai => pegawai.Nip).IsUnique();
            MapColumns(entity);
        });

        modelBuilder.Entity<Bidang>(entity =>
        {
            entity.ToTable("bidangs");
            entity.HasKey(bidang => bidang.Id);
            entity.Property(bidang => bidang.Id).UseIdentityAlwaysColumn();
            entity.Property(bidang => bidang.Uuid).HasDefaultValueSql("gen_random_uuid()");
            entity.HasIndex(bidang => bidang.Uuid).HasMethod("hash");
            entity.Property(bidang => bidang.NamaBidang).HasMaxLength(255).IsRequired();
            MapColumns(entity);
        });

        modelBuilder.Entity<JenisPelatihan>(entity =>
        {
            entity.ToTable("jenis_pelatihans");
            entity.HasKey(jenisPelatihan => jenisPelatihan.Id);
            entity.Property(jenisPelatihan => jenisPelatihan.Id).UseIdentityAlwaysColumn();
            entity.Property(jenisPelatihan => jenisPelatihan.Uuid).HasDefaultValueSql("gen_random_uuid()");
            entity.HasIndex(jenisPelatihan => jenisPelatihan.Uuid).HasMethod("hash");
            entity.Property(jenisPelatihan => jenisPelatihan.NamaJenisPelatihan).HasMaxLength(255).IsRequired();
            MapColumns(entity);
        });

        modelBuilder.Entity<PangkatGolongan>(entity =>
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
            MapColumns(entity);
        });

        modelBuilder.Entity<BelajarMandiri>(entity =>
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Coaching>(entity =>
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Lc>(entity =>
        {
            entity.ToTable("lcs", table =>
                table.HasCheckConstraint("lcs_jumlah_jam_check", "jumlah_jam >= 1"));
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Mentoring>(entity =>
        {
            entity.ToTable("mentorings", table =>
                table.HasCheckConstraint("mentorings_jumlah_jam_check", "jumlah_jam >= 1"));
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Seminar>(entity =>
        {
            entity.ToTable("seminars", table =>
                table.HasCheckConstraint("seminars_jumlah_jam_check", "jumlah_jam >= 1"));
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Webinar>(entity =>
        {
            entity.ToTable("webinars", table =>
                table.HasCheckConstraint("webinars_jumlah_jam_check", "jumlah_jam >= 1"));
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Workshop>(entity =>
        {
            entity.ToTable("workshops", table =>
                table.HasCheckConstraint("workshops_jumlah_jam_check", "jumlah_jam >= 1"));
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Diklat>(entity =>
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
            MapColumns(entity);
        });

        modelBuilder.Entity<Ppm>(entity =>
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
            MapColumns(entity);
        });

        modelBuilder.Entity<MateriPpm>(entity =>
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
            MapColumns(entity);
        });
    }

    private static void MapColumns<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : class
    {
        foreach (var property in entity.Metadata.GetProperties())
        {
            if (property.PropertyInfo?.GetCustomAttribute<ColumnAttribute>()?.Name is not null)
            {
                continue;
            }

            entity.Property(property.Name).HasColumnName(ToSnakeCase(property.Name));
        }
    }

    private static string ToSnakeCase(string value)
    {
        var builder = new StringBuilder(value.Length + 8);

        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];

            if (char.IsUpper(character))
            {
                if (index > 0)
                {
                    builder.Append('_');
                }

                builder.Append(char.ToLowerInvariant(character));
            }
            else
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }
}

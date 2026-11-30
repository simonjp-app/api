using Api.Domains;
using Microsoft.EntityFrameworkCore;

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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

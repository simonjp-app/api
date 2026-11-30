using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Api.Domains.Pegawai.PegawaiRingkas> Pegawais => Set<Api.Domains.Pegawai.PegawaiRingkas>();
    public DbSet<Api.Domains.Bidang.Bidang> Bidangs => Set<Api.Domains.Bidang.Bidang>();
    public DbSet<Api.Domains.JenisPelatihan.JenisPelatihan> JenisPelatihans => Set<Api.Domains.JenisPelatihan.JenisPelatihan>();
    public DbSet<Api.Domains.PangkatGolongan.PangkatGolongan> PangkatGolongans => Set<Api.Domains.PangkatGolongan.PangkatGolongan>();
    public DbSet<Api.Domains.BelajarMandiri.BelajarMandiri> BelajarMandiris => Set<Api.Domains.BelajarMandiri.BelajarMandiri>();
    public DbSet<Api.Domains.Coaching.Coaching> Coachings => Set<Api.Domains.Coaching.Coaching>();
    public DbSet<Api.Domains.Lc.Lc> Lcs => Set<Api.Domains.Lc.Lc>();
    public DbSet<Api.Domains.Mentoring.Mentoring> Mentorings => Set<Api.Domains.Mentoring.Mentoring>();
    public DbSet<Api.Domains.Seminar.Seminar> Seminars => Set<Api.Domains.Seminar.Seminar>();
    public DbSet<Api.Domains.Webinar.Webinar> Webinars => Set<Api.Domains.Webinar.Webinar>();
    public DbSet<Api.Domains.Workshop.Workshop> Workshops => Set<Api.Domains.Workshop.Workshop>();
    public DbSet<Api.Domains.Diklat.Diklat> Diklats => Set<Api.Domains.Diklat.Diklat>();
    public DbSet<Api.Domains.Ppm.Ppm> Ppms => Set<Api.Domains.Ppm.Ppm>();
    public DbSet<Api.Domains.MateriPpm.MateriPpm> MateriPpms => Set<Api.Domains.MateriPpm.MateriPpm>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

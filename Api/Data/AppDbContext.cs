using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Api.Features.Pegawai.PegawaiRingkas> Pegawais => Set<Api.Features.Pegawai.PegawaiRingkas>();
    public DbSet<Api.Features.Bidang.Bidang> Bidangs => Set<Api.Features.Bidang.Bidang>();
    public DbSet<Api.Features.JenisPelatihan.JenisPelatihan> JenisPelatihans => Set<Api.Features.JenisPelatihan.JenisPelatihan>();
    public DbSet<Api.Features.PangkatGolongan.PangkatGolongan> PangkatGolongans => Set<Api.Features.PangkatGolongan.PangkatGolongan>();
    public DbSet<Api.Features.BelajarMandiri.BelajarMandiri> BelajarMandiris => Set<Api.Features.BelajarMandiri.BelajarMandiri>();
    public DbSet<Api.Features.Coaching.Coaching> Coachings => Set<Api.Features.Coaching.Coaching>();
    public DbSet<Api.Features.Lc.Lc> Lcs => Set<Api.Features.Lc.Lc>();
    public DbSet<Api.Features.Mentoring.Mentoring> Mentorings => Set<Api.Features.Mentoring.Mentoring>();
    public DbSet<Api.Features.Seminar.Seminar> Seminars => Set<Api.Features.Seminar.Seminar>();
    public DbSet<Api.Features.Webinar.Webinar> Webinars => Set<Api.Features.Webinar.Webinar>();
    public DbSet<Api.Features.Workshop.Workshop> Workshops => Set<Api.Features.Workshop.Workshop>();
    public DbSet<Api.Features.Diklat.Diklat> Diklats => Set<Api.Features.Diklat.Diklat>();
    public DbSet<Api.Features.Ppm.Ppm> Ppms => Set<Api.Features.Ppm.Ppm>();
    public DbSet<Api.Features.MateriPpm.MateriPpm> MateriPpms => Set<Api.Features.MateriPpm.MateriPpm>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

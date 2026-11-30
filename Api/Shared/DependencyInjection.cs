using Api.Domains.BelajarMandiri;
using Api.Domains.Bidang;
using Api.Domains.Coaching;
using Api.Domains.Diklat;
using Api.Domains.JenisPelatihan;
using Api.Domains.Lc;
using Api.Domains.MateriPpm;
using Api.Domains.Mentoring;
using Api.Domains.PangkatGolongan;
using Api.Domains.Pegawai;
using Api.Domains.Ppm;
using Api.Domains.Seminar;
using Api.Domains.Webinar;
using Api.Domains.Workshop;

namespace Api.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<PegawaiRepository>();

        services.AddScoped<BidangRepository>();
        services.AddScoped<BidangService>();

        services.AddScoped<JenisPelatihanRepository>();
        services.AddScoped<JenisPelatihanService>();

        services.AddScoped<PangkatGolonganRepository>();
        services.AddScoped<PangkatGolonganService>();

        services.AddScoped<BelajarMandiriRepository>();
        services.AddScoped<BelajarMandiriService>();

        services.AddScoped<CoachingRepository>();
        services.AddScoped<CoachingService>();

        services.AddScoped<LcRepository>();
        services.AddScoped<LcService>();

        services.AddScoped<MentoringRepository>();
        services.AddScoped<MentoringService>();

        services.AddScoped<SeminarRepository>();
        services.AddScoped<SeminarService>();

        services.AddScoped<WebinarRepository>();
        services.AddScoped<WebinarService>();

        services.AddScoped<WorkshopRepository>();
        services.AddScoped<WorkshopService>();

        services.AddScoped<DiklatRepository>();
        services.AddScoped<DiklatService>();

        services.AddScoped<PpmRepository>();
        services.AddScoped<PpmService>();

        services.AddScoped<MateriPpmRepository>();
        services.AddScoped<MateriPpmService>();

        return services;
    }
}

using Api.Features.Pegawai;
using Api.Features.BelajarMandiri;
using Api.Features.Bidang;
using Api.Features.Coaching;
using Api.Features.Diklat;
using Api.Features.JenisPelatihan;
using Api.Features.Lc;
using Api.Features.MateriPpm;
using Api.Features.Mentoring;
using Api.Features.PangkatGolongan;
using Api.Features.Ppm;
using Api.Features.Seminar;
using Api.Features.Webinar;
using Api.Features.Workshop;

namespace Api.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddFeatureServices(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryStore<BelajarMandiri>>();
        services.AddSingleton<InMemoryStore<Bidang>>();
        services.AddSingleton<InMemoryStore<Coaching>>();
        services.AddSingleton<InMemoryStore<Diklat>>();
        services.AddSingleton<InMemoryStore<JenisPelatihan>>();
        services.AddSingleton<InMemoryStore<Lc>>();
        services.AddSingleton<InMemoryStore<MateriPpm>>();
        services.AddSingleton<InMemoryStore<Mentoring>>();
        services.AddSingleton<InMemoryStore<PangkatGolongan>>();
        services.AddSingleton<InMemoryStore<Ppm>>();
        services.AddSingleton<InMemoryStore<Seminar>>();
        services.AddSingleton<InMemoryStore<Webinar>>();
        services.AddSingleton<InMemoryStore<Workshop>>();
        services.AddSingleton<InMemoryStore<PegawaiRingkas>>();

        services.AddScoped<BelajarMandiriService>();
        services.AddScoped<BidangService>();
        services.AddScoped<CoachingService>();
        services.AddScoped<DiklatService>();
        services.AddScoped<JenisPelatihanService>();
        services.AddScoped<LcService>();
        services.AddScoped<MateriPpmService>();
        services.AddScoped<MentoringService>();
        services.AddScoped<PangkatGolonganService>();
        services.AddScoped<PpmService>();
        services.AddScoped<SeminarService>();
        services.AddScoped<WebinarService>();
        services.AddScoped<WorkshopService>();

        return services;
    }
}

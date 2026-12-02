# Runtime-only image. The publish output is produced by the existing CI build
# (`dotnet publish` into `artifacts/publish`), so this file never builds the app.
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled AS runtime

WORKDIR /app

COPY artifacts/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Api.dll"]

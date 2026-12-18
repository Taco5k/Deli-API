FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Deli.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish Deli.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
# QuestPDF and SkiaSharp need fontconfig to render PDFs on Linux.
RUN apt-get update && apt-get install -y --no-install-recommends fontconfig libfontconfig1 curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app .
RUN mkdir -p wwwroot/Attachments logs && chown -R app:app wwwroot logs
USER app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=40s CMD curl -fs http://localhost:8080/health || exit 1
ENTRYPOINT ["dotnet", "Deli.dll"]

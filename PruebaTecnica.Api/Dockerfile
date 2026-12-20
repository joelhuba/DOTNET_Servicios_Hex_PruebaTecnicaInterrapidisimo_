FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /fuentes
COPY PruebaTecnica.Dominio/PruebaTecnica.Dominio.csproj PruebaTecnica.Dominio/
COPY PruebaTecnica.Aplicacion/PruebaTecnica.Aplicacion.csproj PruebaTecnica.Aplicacion/
COPY PruebaTecnica.Infraestructura/PruebaTecnica.Infraestructura.csproj PruebaTecnica.Infraestructura/
COPY PruebaTecnica.Api/PruebaTecnica.Api.csproj PruebaTecnica.Api/
RUN dotnet restore PruebaTecnica.Api/PruebaTecnica.Api.csproj
COPY . .
RUN dotnet publish PruebaTecnica.Api/PruebaTecnica.Api.csproj -c Release --no-restore -o /publicacion

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=compilacion /publicacion .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "PruebaTecnica.Api.dll"]

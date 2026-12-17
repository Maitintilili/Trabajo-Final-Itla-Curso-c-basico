FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ProyectoFinalCsBasico.slnx ./
COPY ProyectoFinalCsBasico.Domain/ProyectoFinalCsBasico.Domain.csproj ProyectoFinalCsBasico.Domain/
COPY ProyectoFinalCsBasico.Application/ProyectoFinalCsBasico.Application.csproj ProyectoFinalCsBasico.Application/
COPY ProyectoFinalCsBasico.Infrastructure/ProyectoFinalCsBasico.Infrastructure.csproj ProyectoFinalCsBasico.Infrastructure/
COPY ProyectoFinalCsBasico.Web/ProyectoFinalCsBasico.csproj ProyectoFinalCsBasico.Web/
RUN dotnet restore ProyectoFinalCsBasico.Web/ProyectoFinalCsBasico.csproj

COPY . .
RUN dotnet publish ProyectoFinalCsBasico.Web/ProyectoFinalCsBasico.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProyectoFinalCsBasico.dll"]

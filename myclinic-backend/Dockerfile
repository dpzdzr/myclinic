FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY MyClinic.sln ./
COPY src/MyClinic.Api/MyClinic.Api.csproj src/MyClinic.Api/
COPY src/MyClinic.Domain/MyClinic.Domain.csproj src/MyClinic.Domain/
COPY src/MyClinic.Handlers/MyClinic.Handlers.csproj src/MyClinic.Handlers/
COPY src/MyClinic.Infrastructure/MyClinic.Infrastructure.csproj src/MyClinic.Infrastructure/

RUN dotnet restore src/MyClinic.Api/MyClinic.Api.csproj

COPY src/ ./src/

RUN dotnet publish src/MyClinic.Api/MyClinic.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

RUN dotnet ef migrations bundle \
    --project ./src/MyClinic.Infrastructure \
    --startup-project ./src/MyClinic.Api \
    --context AppDbContext \
    --configuration Release \
    --output /app/efbundle

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyClinic.Api.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS migrator
WORKDIR /app

COPY --from=build /app/efbundle ./efbundle

ENTRYPOINT ["./efbundle"]
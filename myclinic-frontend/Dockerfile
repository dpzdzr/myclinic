FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY MyClinic.Frontend/MyClinic.Frontend.csproj MyClinic.Frontend/

RUN dotnet restore MyClinic.Frontend/MyClinic.Frontend.csproj

COPY MyClinic.Frontend/ MyClinic.Frontend/

RUN dotnet publish MyClinic.Frontend/MyClinic.Frontend.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM alpine AS final
WORKDIR /site
COPY --from=build /app/publish/wwwroot ./wwwroot


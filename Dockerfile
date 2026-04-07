FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
LABEL cache-bust=1
WORKDIR /src

COPY AbcFarma.Sync.sln .
COPY AbcFarma.Api/AbcFarma.Api.csproj AbcFarma.Api/
COPY AbcFarma.Application/AbcFarma.Application.csproj AbcFarma.Application/
COPY AbcFarma.Domain/AbcFarma.Domain.csproj AbcFarma.Domain/
COPY AbcFarma.Infrastructure/AbcFarma.Infrastructure.csproj AbcFarma.Infrastructure/

RUN dotnet restore

COPY . .

RUN dotnet publish AbcFarma.Api/AbcFarma.Api.csproj -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/out .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "AbcFarma.Api.dll"]

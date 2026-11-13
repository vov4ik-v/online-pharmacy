FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ENV DOTNET_gcServer=0
COPY Pharmacy.slnx ./
COPY Pharmacy.Domain/Pharmacy.Domain.csproj Pharmacy.Domain/
COPY Pharmacy.Application/Pharmacy.Application.csproj Pharmacy.Application/
COPY Pharmacy.Infrastructure/Pharmacy.Infrastructure.csproj Pharmacy.Infrastructure/
COPY Pharmacy.Api/Pharmacy.Api.csproj Pharmacy.Api/
RUN dotnet restore Pharmacy.Api/Pharmacy.Api.csproj
COPY . .
RUN dotnet publish Pharmacy.Api/Pharmacy.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 \
    TZ=Europe/Kyiv
EXPOSE 8080
ENTRYPOINT ["dotnet", "Pharmacy.Api.dll"]

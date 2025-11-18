FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Ledger.API/Ledger.API.csproj", "src/Ledger.API/"]
COPY ["src/Ledger.Application/Ledger.Application.csproj", "src/Ledger.Application/"]
COPY ["src/Ledger.Domain/Ledger.Domain.csproj", "src/Ledger.Domain/"]
COPY ["src/Ledger.Infrastructure/Ledger.Infrastructure.csproj", "src/Ledger.Infrastructure/"]
RUN dotnet restore "src/Ledger.API/Ledger.API.csproj"
COPY . .
WORKDIR "/src/src/Ledger.API"
RUN dotnet build "Ledger.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Ledger.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ledger.API.dll"]

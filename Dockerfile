FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/HouseBroker.Api/HouseBroker.Api.csproj", "src/HouseBroker.Api/"]
COPY ["src/HouseBroker.Application/HouseBroker.Application.csproj", "src/HouseBroker.Application/"]
COPY ["src/HouseBroker.Domain/HouseBroker.Domain.csproj", "src/HouseBroker.Domain/"]
COPY ["src/HouseBroker.Infrastructure/HouseBroker.Infrastructure.csproj", "src/HouseBroker.Infrastructure/"]
RUN dotnet restore "src/HouseBroker.Api/HouseBroker.Api.csproj"

COPY . .
RUN dotnet publish "src/HouseBroker.Api/HouseBroker.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HouseBroker.Api.dll"]


# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ServiceDesk.Api/ServiceDesk.Api.csproj", "ServiceDesk.Api/"]
RUN dotnet restore "ServiceDesk.Api/ServiceDesk.Api.csproj"

COPY . .
WORKDIR "/src/ServiceDesk.Api"
RUN dotnet publish "ServiceDesk.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ServiceDesk.Api.dll"]
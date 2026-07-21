FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AegisFlow.Api/AegisFlow.Api.csproj", "AegisFlow.Api/"]
COPY ["AegisFlow.Application/AegisFlow.Application.csproj", "AegisFlow.Application/"]
COPY ["AegisFlow.Domain/AegisFlow.Domain.csproj", "AegisFlow.Domain/"]
COPY ["AegisFlow.Infrastructure/AegisFlow.Infrastructure.csproj", "AegisFlow.Infrastructure/"]
RUN dotnet restore "AegisFlow.Api/AegisFlow.Api.csproj"
COPY . .
RUN dotnet build "AegisFlow.Api/AegisFlow.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AegisFlow.Api/AegisFlow.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AegisFlow.Api.dll"]

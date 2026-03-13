FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/FiapX.EmailService/FiapX.EmailService.csproj", "src/FiapX.EmailService/"]
RUN dotnet restore "src/FiapX.EmailService/FiapX.EmailService.csproj"
COPY . .
WORKDIR "/src/src/FiapX.EmailService"
RUN dotnet build "FiapX.EmailService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FiapX.EmailService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FiapX.EmailService.dll"]
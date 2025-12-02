FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Game.Server/Game.Server.csproj", "Game.Server/"]
COPY ["Game.Logic/Game.Logic.csproj", "Game.Logic/"]
RUN dotnet restore "Game.Server/Game.Server.csproj"
COPY . .
WORKDIR "/src/Game.Server"
RUN dotnet build "Game.Server.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Game.Server.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Game.Server.dll"]

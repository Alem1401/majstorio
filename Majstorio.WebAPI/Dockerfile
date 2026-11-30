FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Majstorio.WebAPI/Majstorio.WebAPI.csproj --configuration Release --output /app/publish --no-self-contained /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/uploads/profile-images && chown -R $APP_UID /app/uploads
USER $APP_UID
ENTRYPOINT ["dotnet", "Majstorio.WebAPI.dll"]

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY database database
COPY backend backend
WORKDIR /src/backend
RUN dotnet publish TiendaOnline.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir almacen && chown $APP_UID almacen
USER $APP_UID
ENTRYPOINT ["dotnet", "TiendaOnline.Api.dll"]

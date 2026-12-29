FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish LocationVoitures.Web -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
RUN mkdir -p wwwroot/uploads && chown -R $APP_UID wwwroot/uploads
USER $APP_UID
ENTRYPOINT ["dotnet", "LocationVoitures.Web.dll"]
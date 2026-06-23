FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Logistics.Domain/Logistics.Domain.csproj src/Logistics.Domain/
COPY src/Logistics.Application/Logistics.Application.csproj src/Logistics.Application/
COPY src/Logistics.Infrastructure/Logistics.Infrastructure.csproj src/Logistics.Infrastructure/
COPY src/Logistics.Web/Logistics.Web.csproj src/Logistics.Web/
RUN dotnet restore src/Logistics.Web/Logistics.Web.csproj
COPY . .
RUN dotnet publish src/Logistics.Web/Logistics.Web.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Logistics.Web.dll"]

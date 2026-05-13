FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY MinhasVenda.sln ./
COPY MinhasVenda.Domain/MinhasVenda.Domain.csproj MinhasVenda.Domain/
COPY MinhasVenda.Application/MinhasVenda.Application.csproj MinhasVenda.Application/
COPY MinhasVenda.Infrastructure/MinhasVenda.Infrastructure.csproj MinhasVenda.Infrastructure/
COPY MinhasVenda.Web/MinhasVenda.Web.csproj MinhasVenda.Web/

RUN dotnet restore MinhasVenda.sln

COPY . .
RUN dotnet publish MinhasVenda.Web/MinhasVenda.Web.csproj -c Release -o /app/publish /p:UseAppHost=false -m:1

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "MinhasVenda.Web.dll"]

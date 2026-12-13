FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY High-Traffic-E-Commerce-Inventory-Order-System.csproj ./

RUN dotnet restore

COPY . .

RUN dotnet publish -c Release -o /app/publish --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        ca-certificates \
        curl \
    && curl -fsSL \
        https://truststore.pki.rds.amazonaws.com/eu-west-1/eu-west-1-bundle.pem \
        -o /tmp/rds-bundle.pem \
    && awk '/BEGIN CERTIFICATE/{n++} n{print > ("/usr/local/share/ca-certificates/rds-" n ".crt")}' /tmp/rds-bundle.pem \
    && update-ca-certificates \
    && rm -f /tmp/rds-bundle.pem \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "High-Traffic-E-Commerce-Inventory-Order-System.dll"]
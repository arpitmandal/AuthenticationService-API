# ============================
# Build stage
# ============================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# restore first (better layer caching)
COPY ./*.sln ./
COPY ./AuthenticationAPI/*.csproj ./AuthenticationAPI/
RUN dotnet restore

# copy rest and publish
COPY . .
RUN dotnet publish -c Release -o /app /p:UseAppHost=false

# ============================
# Runtime stage
# ============================
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# optional: create logs folder for Serilog file sink
RUN mkdir -p /app/logs

COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_EnableDiagnostics=0
EXPOSE 8080

# Replace with your actual assembly if different
ENTRYPOINT ["dotnet", "AuthenticationAPI.dll"]
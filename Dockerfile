
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file and restore packages
COPY ["HMSApi.csproj", "./"]
RUN dotnet restore "HMSApi.csproj"

# Copy the remaining project files
COPY . .

# Publish the application
RUN dotnet publish "HMSApi.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "HMSApi.dll"]

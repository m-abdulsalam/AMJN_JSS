# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 443

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore (Update path to your project name)
COPY ["AMJN_JSS.csproj", "./"]
RUN dotnet restore "AMJN_JSS.csproj"

# Copy the rest of the project
COPY . .
WORKDIR "/src"

# Build the project
RUN dotnet build "AMJN_JSS.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "AMJN_JSS.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# This must match your output .dll name
ENTRYPOINT ["dotnet", "AMJN_JSS.dll"]
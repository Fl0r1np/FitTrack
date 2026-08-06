# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the solution and all csproj files to restore dependencies first (caching layer)
COPY FitTrack.sln ./
COPY FitTrack.Web/FitTrack.Web.csproj FitTrack.Web/
COPY FitTrack.Domain/FitTrack.Domain.csproj FitTrack.Domain/
COPY FitTrack.DataAccess/FitTrack.DataAccess.csproj FitTrack.DataAccess/
COPY FitTrack.Services/FitTrack.Services.csproj FitTrack.Services/
COPY FitTrack.Business/FitTrack.Business.csproj FitTrack.Business/
COPY FitTrack.Common/FitTrack.Common.csproj FitTrack.Common/
COPY FitTrack.Tests.Integration/FitTrack.Tests.Integration.csproj FitTrack.Tests.Integration/
COPY FitTrack.Tests.Unit/FitTrack.Tests.Unit.csproj FitTrack.Tests.Unit/

RUN dotnet restore

# Copy the remaining source code and publish the app
COPY . .
WORKDIR /src/FitTrack.Web
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Define a volume to persist profile pictures uploaded by users
VOLUME ["/app/wwwroot/uploads/profile-pictures"]

# ASP.NET Core 8+ runs on port 8080 by default in containers
EXPOSE 8080
ENTRYPOINT ["dotnet", "FitTrack.Web.dll"]

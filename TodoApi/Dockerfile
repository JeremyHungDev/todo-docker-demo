# ── Stage 1: Build ──────────────────────────────────────────────────────────
# Use the full .NET SDK image to compile and publish the application.
# The SDK image is large (~750MB) because it contains compilers and tools.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set the working directory inside the container.
# All subsequent COPY / RUN commands use this as the base path.
WORKDIR /app

# Copy ONLY the project file first.
# This lets Docker cache the 'dotnet restore' layer separately.
# If source code changes but .csproj doesn't, Docker reuses this cached layer.
COPY TodoApi.csproj ./

# Restore NuGet packages.
# Cached as long as .csproj doesn't change — speeds up repeated builds.
RUN dotnet restore

# Now copy all remaining source files.
COPY . ./

# Publish a Release build to the /app/out directory.
RUN dotnet publish -c Release -o out

# ── Stage 2: Runtime ─────────────────────────────────────────────────────────
# Use the smaller ASP.NET runtime image (~220MB) — no SDK, just the runtime.
# This is the image that actually runs in production.
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

# Copy only the published output from Stage 1.
# The SDK and intermediate build files are discarded — not in this image.
COPY --from=build /app/out .

# EXPOSE declares which port the container listens on.
# This is DOCUMENTATION ONLY — it does NOT open the port.
# The actual port mapping happens at 'docker run -p <host>:<container>'.
EXPOSE 8080

# ENTRYPOINT defines the command that runs when the container starts.
ENTRYPOINT ["dotnet", "TodoApi.dll"]

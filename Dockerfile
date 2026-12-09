# Stage 1: base runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Stage 2: build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy only the csproj files first so restore is cached
COPY ["DotNetBase.WebAPI/DotNetBase.WebAPI.csproj", "DotNetBase.WebAPI/"]
COPY ["DotNetBase.Application/DotNetBase.Application.csproj", "DotNetBase.Application/"]
COPY ["DotNetBase.Domain/DotNetBase.Domain.csproj", "DotNetBase.Domain/"]
COPY ["DotNetBase.Persistence/DotNetBase.Persistence.csproj", "DotNetBase.Persistence/"]

RUN dotnet restore "DotNetBase.WebAPI/DotNetBase.WebAPI.csproj"

# Copy the rest of the solution
COPY . .

WORKDIR "/src/DotNetBase.WebAPI"
RUN dotnet build "DotNetBase.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Stage 3: publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/DotNetBase.WebAPI"
RUN dotnet publish "DotNetBase.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 4: runtime
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DotNetBase.WebAPI.dll"]

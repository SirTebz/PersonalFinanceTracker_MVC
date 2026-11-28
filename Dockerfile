FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PersonalFinanceTracker/PersonalFinanceTracker.csproj", "PersonalFinanceTracker/"]
RUN dotnet restore "PersonalFinanceTracker/PersonalFinanceTracker.csproj"
COPY . .
WORKDIR "/src/PersonalFinanceTracker"
RUN dotnet publish "PersonalFinanceTracker.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
ENTRYPOINT ["/bin/sh", "-c", "dotnet PersonalFinanceTracker.dll --urls http://0.0.0.0:${PORT:-10000}"]

# .NET 8 SDK image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "UserOnboardingApi.csproj"
RUN dotnet publish "UserOnboardingApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV JWT_SECRET=replace_with_secret
EXPOSE 80
ENTRYPOINT ["dotnet", "UserOnboardingApi.dll"]

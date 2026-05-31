#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["CaregiverMicroservice.API/CaregiverMicroservice.API.csproj", "CaregiverMicroservice.API/"]
COPY ["CaregiverMicroservice.Domain/CaregiverMicroservice.Domain.csproj", "CaregiverMicroservice.Domain/"]
COPY ["CaregiverMicroservice.EntityFramework/CaregiverMicroservice.EntityFramework.csproj", "CaregiverMicroservice.EntityFramework/"]
RUN dotnet restore "CaregiverMicroservice.API/CaregiverMicroservice.API.csproj"
COPY . .
WORKDIR "/src/CaregiverMicroservice.API"
RUN dotnet build "CaregiverMicroservice.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CaregiverMicroservice.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CaregiverMicroservice.API.dll"]

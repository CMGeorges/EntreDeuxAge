#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["BookingMicroservice.API/BookingMicroservice.API.csproj", "BookingMicroservice.API/"]
COPY ["BookingMicroservice.Domain/BookingMicroservice.Domain.csproj", "BookingMicroservice.Domain/"]
COPY ["BookingMicroservice.EntityFramework/BookingMicroservice.EntityFramework.csproj", "BookingMicroservice.EntityFramework/"]
RUN dotnet restore "BookingMicroservice.API/BookingMicroservice.API.csproj"
COPY . .
WORKDIR "/src/BookingMicroservice.API"
RUN dotnet build "BookingMicroservice.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BookingMicroservice.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookingMicroservice.API.dll"]

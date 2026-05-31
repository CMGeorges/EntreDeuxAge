#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ChildMicroservice.API/ChildMicroservice.API.csproj", "ChildMicroservice.API/"]
COPY ["ChildMicroservice.Domain/ChildMicroservice.Domain.csproj", "ChildMicroservice.Domain/"]
COPY ["ChildMicroservice.EntityFramework/ChildMicroservice.EntityFramework.csproj", "ChildMicroservice.EntityFramework/"]
RUN dotnet restore "ChildMicroservice.API/ChildMicroservice.API.csproj"
COPY . .
WORKDIR "/src/ChildMicroservice.API"
RUN dotnet build "ChildMicroservice.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ChildMicroservice.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ChildMicroservice.API.dll"]

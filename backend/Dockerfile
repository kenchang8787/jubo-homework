FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ./Jubo.sln ./
COPY ./Jubo.Api/Jubo.Api.csproj ./Jubo.Api/
RUN dotnet restore Jubo.Api/Jubo.Api.csproj
COPY . ./
RUN dotnet publish Jubo.Api/Jubo.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Jubo.Api.dll"]

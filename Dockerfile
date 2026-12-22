FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Estoque3D/Estoque3D.csproj Estoque3D/
RUN dotnet restore Estoque3D/Estoque3D.csproj
COPY . .
WORKDIR /src/Estoque3D
RUN dotnet publish Estoque3D.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Estoque3D.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["SportovniKlub.Web/SportovniKlub.Web.csproj", "SportovniKlub.Web/"]
RUN dotnet restore "SportovniKlub.Web/SportovniKlub.Web.csproj"

COPY ["SportovniKlub.Web/", "SportovniKlub.Web/"]
COPY ["SportovniKlub/Enums/", "SportovniKlub/Enums/"]
COPY ["SportovniKlub/Models/", "SportovniKlub/Models/"]
COPY ["SportovniKlub/ModelsDTO/", "SportovniKlub/ModelsDTO/"]
COPY ["SportovniKlub/Interfaces/", "SportovniKlub/Interfaces/"]
COPY ["SportovniKlub/Mappers/", "SportovniKlub/Mappers/"]
COPY ["SportovniKlub/Repositories/", "SportovniKlub/Repositories/"]
COPY ["SportovniKlub/Services/", "SportovniKlub/Services/"]
COPY ["SportovniKlub/OracleUnitOfWork.cs", "SportovniKlub/"]
COPY ["SportovniKlub/PasswordHasher.cs", "SportovniKlub/"]
COPY ["SportovniKlub/PersonalDataMasker.cs", "SportovniKlub/"]
COPY ["SportovniKlub/EnvConnectionStringBuilder.cs", "SportovniKlub/"]

RUN dotnet publish "SportovniKlub.Web/SportovniKlub.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SportovniKlub.Web.dll"]

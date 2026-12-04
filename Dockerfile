FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["PcClubBooking.Api/PcClubBooking.Api.csproj", "PcClubBooking.Api/"]
COPY ["PcClubBooking.Application/PcClubBooking.Application.csproj", "PcClubBooking.Application/"]
COPY ["PcClubBooking.Domain/PcClubBooking.Domain.csproj", "PcClubBooking.Domain/"]
COPY ["PcClubBooking.Infrastructure/PcClubBooking.Infrastructure.csproj", "PcClubBooking.Infrastructure/"]
RUN dotnet restore "PcClubBooking.Api/PcClubBooking.Api.csproj"

COPY . .
WORKDIR "/src/PcClubBooking.Api"
RUN dotnet publish "PcClubBooking.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PcClubBooking.Api.dll"]

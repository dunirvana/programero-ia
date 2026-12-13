FROM mcr.microsoft.com/dotnet/sdk:11.0

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
WORKDIR /src

COPY . .
RUN dotnet publish src/OrderApi -c Release -o /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "/app/OrderApi.dll"]

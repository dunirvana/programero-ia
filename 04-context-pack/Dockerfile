FROM mcr.microsoft.com/dotnet/sdk:11.0

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
WORKDIR /src

COPY . .
RUN dotnet publish src/ContextPack -c Release -o /app

ENTRYPOINT ["dotnet", "/app/ContextPack.dll"]

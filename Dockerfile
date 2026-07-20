# 1. Build React UI
FROM node:20-alpine AS ui-build
WORKDIR /app/ui
COPY ui/package*.json ./
RUN npm install
COPY ui/ ./
RUN npm run build

# 2. Build .NET API
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS api-build
WORKDIR /src

COPY ["EndPoint_API/EndPoint_API.csproj", "EndPoint_API/"]
COPY ["TODO_Application/TODO_Application.csproj", "TODO_Application/"]
COPY ["TODO_Domain/TODO_Domain.csproj", "TODO_Domain/"]
COPY ["TODO_Persistence/TODO_Persistence.csproj", "TODO_Persistence/"]
COPY ["TODO_Infrastructure/TODO_Infrastructure.csproj", "TODO_Infrastructure/"]
COPY ["TODO_Common/TODO_Common.csproj", "TODO_Common/"]

RUN dotnet restore "EndPoint_API/EndPoint_API.csproj"

COPY . .
# Copy built React UI into wwwroot of EndPoint_API
COPY --from=ui-build /app/ui/dist /src/EndPoint_API/wwwroot

WORKDIR "/src/EndPoint_API"
RUN dotnet publish "EndPoint_API.csproj" -c Release -o /app/publish

# 3. Final Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=api-build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "EndPoint_API.dll"]

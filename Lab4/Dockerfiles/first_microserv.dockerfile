FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ENV DOTNET_NUGET_FALLBACK_PACKAGES=""
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
ENV DOTNET_NOLOGO=1

WORKDIR /src
COPY ["./FoodSelectionAPI/FoodSelection.csproj", "FoodSelectionAPI/"]
RUN dotnet restore "FoodSelectionAPI/FoodSelection.csproj"

COPY ["./FoodSelectionAPI/", "FoodSelectionAPI/"]
WORKDIR "/src/FoodSelectionAPI"
RUN dotnet build "./FoodSelection.csproj" -c Release -o /first_microserv/build

FROM build AS publish
WORKDIR "/src/FoodSelectionAPI"
RUN dotnet publish "./FoodSelection.csproj" -c Release -o /first_microserv/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /api-first
COPY --from=publish /first_microserv/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends openssh-server python3 iproute2 \
    && rm -rf /var/lib/apt/lists/* \
    && useradd -m -s /bin/bash student \
    && echo "student:student" | chpasswd \
    && install -d -m 700 -o student -g student /home/student/.ssh

EXPOSE 22
ENTRYPOINT ["/bin/sh", "-c", "mkdir -p /run/sshd && ssh-keygen -A && /usr/sbin/sshd && exec runuser -u student -- dotnet FoodSelection.dll"]
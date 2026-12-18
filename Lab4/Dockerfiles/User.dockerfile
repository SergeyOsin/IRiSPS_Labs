FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY UserService/UserService.csproj .
RUN dotnet restore

COPY UserService/ .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends openssh-server python3 iproute2 \
    && rm -rf /var/lib/apt/lists/* \
    && useradd -m -s /bin/bash student \
    && echo "student:student" | chpasswd \
    && install -d -m 700 -o student -g student /home/student/.ssh

EXPOSE 22
ENTRYPOINT ["/bin/sh", "-c", "mkdir -p /run/sshd && ssh-keygen -A && /usr/sbin/sshd && exec runuser -u student -- dotnet UserService.dll"]
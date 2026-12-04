ARG SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:8.0
FROM ${SDK_IMAGE} AS build
WORKDIR /src

COPY ["ApiGateway/ApiGateway.csproj", "ApiGateway/"]
RUN dotnet restore "ApiGateway/ApiGateway.csproj"

COPY ApiGateway/ ApiGateway/
RUN dotnet build "ApiGateway/ApiGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ApiGateway/ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends openssh-server python3 iproute2 \
    && rm -rf /var/lib/apt/lists/* \
    && useradd -m -s /bin/bash apigatewayuser \
    && echo "apigatewayuser:apigatewayuser" | chpasswd \
    && install -d -m 700 -o apigatewayuser -g apigatewayuser /home/apigatewayuser/.ssh

EXPOSE 22
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["/bin/sh", "-c", "mkdir -p /run/sshd && ssh-keygen -A && /usr/sbin/sshd && exec runuser -u app -- dotnet ApiGateway.dll"]
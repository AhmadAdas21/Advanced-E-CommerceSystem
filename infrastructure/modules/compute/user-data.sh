#!/bin/bash

set -euo pipefail

export DEBIAN_FRONTEND=noninteractive

# Update package index
apt-get update -y

# Install dependencies
apt-get install -y \
    ca-certificates \
    curl \
    git

# Add Docker official GPG key
install -m 0755 -d /etc/apt/keyrings

curl -fsSL https://download.docker.com/linux/ubuntu/gpg \
    -o /etc/apt/keyrings/docker.asc

chmod a+r /etc/apt/keyrings/docker.asc

# Add Docker repository
. /etc/os-release

echo \
    "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu ${VERSION_CODENAME} stable" \
    > /etc/apt/sources.list.d/docker.list

# Update package index
apt-get update -y

# Install Docker Engine and Compose
apt-get install -y \
    docker-ce \
    docker-ce-cli \
    containerd.io \
    docker-buildx-plugin \
    docker-compose-plugin

# Start Docker
systemctl enable --now docker

# Ensure SSM Agent is installed
if ! snap list amazon-ssm-agent >/dev/null 2>&1; then
    snap install amazon-ssm-agent --classic
fi

snap start --enable amazon-ssm-agent

# Create application directory
mkdir -p /opt/advanced-ecommerce

chmod 750 /opt/advanced-ecommerce

# Verify installation
docker --version
docker compose version

echo "Infrastructure bootstrap completed successfully."

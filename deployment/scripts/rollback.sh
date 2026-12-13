#!/bin/bash

set -euo pipefail
set +x

APP_DIR="/opt/advanced-ecommerce"

CONFIG_FILE="${APP_DIR}/config/runtime.env"

exec 9>"${APP_DIR}/deployment.lock"

if ! flock -n 9; then
    echo "Another deployment is running." >&2
    exit 1
fi

# Allow explicit rollback or use previous release
IMAGE_TAG="${1:-}"

if [[ -z "$IMAGE_TAG" ]]; then

    if [[ ! -f "${APP_DIR}/previous-release" ]]; then
        echo "No previous release available." >&2
        exit 1
    fi

    IMAGE_TAG="$(cat "${APP_DIR}/previous-release")"

fi

if [[ ! "$IMAGE_TAG" =~ ^[a-f0-9]{40}$ ]]; then
    echo "Invalid rollback image tag." >&2
    exit 1
fi

RELEASE_DIR="${APP_DIR}/releases/${IMAGE_TAG}"

COMPOSE_FILE="${RELEASE_DIR}/docker-compose.aws.yml"

if [[ ! -f "$COMPOSE_FILE" ]]; then
    echo "Rollback release not found." >&2
    exit 1
fi

source "$CONFIG_FILE"

export IMAGE_TAG

echo "Restoring previous application release..."

docker compose \
    --project-name advanced-ecommerce \
    --file "$COMPOSE_FILE" \
    up -d --no-build --pull never api

for attempt in $(seq 1 30); do

    if curl \
        --fail \
        --silent \
        --max-time 5 \
        http://127.0.0.1:8080/health \
        >/dev/null; then

        printf '%s\n' "$IMAGE_TAG" \
            > "${APP_DIR}/current-release.tmp"

        mv "${APP_DIR}/current-release.tmp" \
            "${APP_DIR}/current-release"

        echo "Rollback completed successfully."

        exit 0
    fi

    sleep 5

done

echo "Rollback health check failed." >&2

exit 1
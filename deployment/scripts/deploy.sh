#!/bin/bash

set -euo pipefail
set +x

umask 077

IMAGE_TAG="${1:?Image tag is required}"

if [[ ! "$IMAGE_TAG" =~ ^[a-f0-9]{40}$ ]]; then
    echo "Invalid image tag." >&2
    exit 1
fi

APP_DIR="/opt/advanced-ecommerce"

RELEASE_DIR="${APP_DIR}/releases/${IMAGE_TAG}"

CONFIG_FILE="${APP_DIR}/config/runtime.env"

export IMAGE_TAG

# Prevent simultaneous deployments
if [[ "${DEPLOY_LOCK_HELD:-0}" != "1" ]]; then

    exec 9>"${APP_DIR}/deployment.lock"

    if ! flock -n 9; then
        echo "Another deployment is running." >&2
        exit 1
    fi

fi

cd "$RELEASE_DIR"

# Generate runtime configuration
bash scripts/configure.sh

source "$CONFIG_FILE"

REGISTRY="${ECR_REPOSITORY_URL%%/*}"

# Authenticate with ECR
aws ecr get-login-password \
    --region "$AWS_REGION" \
    | docker login \
        --username AWS \
        --password-stdin "$REGISTRY"

trap 'docker logout "$REGISTRY" >/dev/null 2>&1 || true' EXIT

COMPOSE_FILE="${RELEASE_DIR}/docker-compose.aws.yml"

compose() {
    docker compose \
        --project-name advanced-ecommerce \
        --file "$COMPOSE_FILE" \
        "$@"
}

echo "Pulling application image..."

compose pull api

echo "Running database migrations..."

compose run \
    --rm \
    --no-deps \
    api --migrate

echo "Starting application..."

compose up \
    -d \
    --no-build \
    api

echo "Waiting for application health check..."

for attempt in $(seq 1 30); do

    HTTP_STATUS="$(curl \
        --silent \
        --output /dev/null \
        --write-out "%{http_code}" \
        --max-time 5 \
        http://127.0.0.1:8080/health)" || HTTP_STATUS="000"

    if [[ "$HTTP_STATUS" == "200" ]]; then

        if [[ -f "${APP_DIR}/current-release" ]]; then
            cp "${APP_DIR}/current-release" \
                "${APP_DIR}/previous-release"
        fi

        printf '%s\n' "$IMAGE_TAG" \
            > "${APP_DIR}/current-release.tmp"

        mv "${APP_DIR}/current-release.tmp" \
            "${APP_DIR}/current-release"

        echo "Deployment completed successfully."

        exit 0
    fi

    echo "Health check attempt ${attempt}/30: HTTP ${HTTP_STATUS}"

    sleep 5

done

echo "Application health check failed." >&2

exit 1
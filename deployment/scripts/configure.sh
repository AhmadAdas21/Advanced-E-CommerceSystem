#!/bin/bash

set -euo pipefail
set +x

umask 077

export AWS_PAGER=""

AWS_REGION="${AWS_REGION:-eu-west-1}"
PROJECT_NAME="${PROJECT_NAME:-advanced-ecommerce}"
ENVIRONMENT="${ENVIRONMENT:-dev}"

PARAMETER_PREFIX="/${PROJECT_NAME}/${ENVIRONMENT}"

CONFIG_DIR="/opt/advanced-ecommerce/config"

install -d -m 0700 "$CONFIG_DIR"

# Retrieve a single SSM parameter
get_parameter() {
    aws ssm get-parameter \
        --name "${PARAMETER_PREFIX}/$1" \
        --region "$AWS_REGION" \
        --query "Parameter.Value" \
        --output text
}

# Retrieve database configuration
DB_HOST="$(get_parameter database/host)"
DB_PORT="$(get_parameter database/port)"
DB_NAME="$(get_parameter database/name)"
DB_SECRET_ARN="$(get_parameter database/secret-arn)"

# Retrieve cache configuration
CACHE_HOST="$(get_parameter cache/host)"
CACHE_PORT="$(get_parameter cache/port)"

# Retrieve ECR configuration
ECR_REPOSITORY_URL="$(get_parameter ecr/repository-url)"

# Retrieve database credentials
DB_SECRET="$(aws secretsmanager get-secret-value \
    --secret-id "$DB_SECRET_ARN" \
    --region "$AWS_REGION" \
    --query SecretString \
    --output text)"

DB_USERNAME="$(jq -er '.username' <<< "$DB_SECRET")"
DB_PASSWORD="$(jq -er '.password' <<< "$DB_SECRET")"

# Retrieve JWT signing key
JWT_SECRET_KEY="$(aws secretsmanager get-secret-value \
    --secret-id "${PROJECT_NAME}/${ENVIRONMENT}/jwt" \
    --region "$AWS_REGION" \
    --query SecretString \
    --output text)"

# Validate JWT signing key
KEY_LENGTH="$(printf '%s' "$JWT_SECRET_KEY" \
    | base64 --decode \
    | wc -c)"

if (( KEY_LENGTH < 32 )); then
    echo "Invalid JWT signing key length." >&2
    exit 1
fi

# Escape SQL connection string values
DB_PASSWORD_ESCAPED="${DB_PASSWORD//\"/\"\"}"
DB_USERNAME_ESCAPED="${DB_USERNAME//\"/\"\"}"

# Build connection strings
DATABASE_CONNECTION_STRING="Server=tcp:${DB_HOST},${DB_PORT};Database=${DB_NAME};User ID=\"${DB_USERNAME_ESCAPED}\";Password=\"${DB_PASSWORD_ESCAPED}\";Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

REDIS_CONNECTION_STRING="${CACHE_HOST}:${CACHE_PORT},ssl=true,abortConnect=false"

CLOUDWATCH_LOG_GROUP="/${PROJECT_NAME}/${ENVIRONMENT}/api"

# Create protected runtime configuration
TEMP_FILE="$(mktemp "${CONFIG_DIR}/runtime.XXXXXX")"

trap 'rm -f "$TEMP_FILE"' EXIT

{
    printf 'export AWS_REGION=%q\n' "$AWS_REGION"
    printf 'export ECR_REPOSITORY_URL=%q\n' "$ECR_REPOSITORY_URL"
    printf 'export DATABASE_CONNECTION_STRING=%q\n' "$DATABASE_CONNECTION_STRING"
    printf 'export REDIS_CONNECTION_STRING=%q\n' "$REDIS_CONNECTION_STRING"
    printf 'export JWT_SECRET_KEY=%q\n' "$JWT_SECRET_KEY"
    printf 'export CLOUDWATCH_LOG_GROUP=%q\n' "$CLOUDWATCH_LOG_GROUP"
} > "$TEMP_FILE"

chmod 600 "$TEMP_FILE"

mv -f "$TEMP_FILE" "${CONFIG_DIR}/runtime.env"

unset DB_SECRET DB_PASSWORD DB_PASSWORD_ESCAPED

echo "Runtime configuration generated successfully."
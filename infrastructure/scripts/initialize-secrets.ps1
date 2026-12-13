$ErrorActionPreference = "Stop"

$region = "eu-west-1"

$secretName = "advanced-ecommerce/dev/jwt"

$metadata = aws secretsmanager describe-secret `
    --secret-id $secretName `
    --region $region `
    --output json

if ($LASTEXITCODE -ne 0) {
    throw "JWT secret resource does not exist."
}

$secret = $metadata | ConvertFrom-Json

if ($secret.VersionIdsToStages) {

    $currentVersion = $secret.VersionIdsToStages.PSObject.Properties |
        Where-Object {
            $_.Value -contains "AWSCURRENT"
        }

    if ($currentVersion) {
        Write-Host "JWT secret already initialized."
        return
    }
}

$keyBytes = New-Object byte[] 32

$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()

try {

    $rng.GetBytes($keyBytes)

    $jwtKey = [Convert]::ToBase64String($keyBytes)

    aws secretsmanager put-secret-value `
        --secret-id $secretName `
        --secret-string $jwtKey `
        --region $region `
        --query ARN `
        --output text

    if ($LASTEXITCODE -ne 0) {
        throw "JWT secret initialization failed."
    }

    Write-Host "JWT secret initialized successfully."

}
finally {

    $rng.Dispose()

    [Array]::Clear($keyBytes, 0, $keyBytes.Length)

    Remove-Variable jwtKey -ErrorAction SilentlyContinue
}
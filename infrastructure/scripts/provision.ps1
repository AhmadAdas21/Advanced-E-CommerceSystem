$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

$region = "eu-west-1"

function Assert-Success {
    param([string]$Step)

    if ($LASTEXITCODE -ne 0) {
        throw "$Step failed."
    }
}

# Verify AWS credentials
Write-Host "Checking AWS credentials..."

aws sts get-caller-identity --region $region

Assert-Success "AWS authentication"

# Retrieve Terraform state bucket
Write-Host "Reading Terraform state bucket..."

$bucket = terraform `
    "-chdir=$root/bootstrap" `
    output -raw state_bucket_name

Assert-Success "State bucket lookup"

$bucket = $bucket.Trim()

# Configure trusted IP
$myIp = (Invoke-RestMethod `
    "https://checkip.amazonaws.com").Trim()

$env:TF_VAR_alb_allowed_cidr_blocks = `
    '["' + $myIp + '/32"]'

Push-Location "$root/environments/dev"

try {

    Write-Host "Initializing Terraform..."

    terraform init "-backend-config=bucket=$bucket"

    Assert-Success "Terraform init"

    Write-Host "Validating configuration..."

    terraform validate

    Assert-Success "Terraform validation"

    Write-Host "Creating deployment plan..."

    terraform plan `
        "-lock-timeout=30s" `
        "-out=deployment.tfplan"

    Assert-Success "Terraform plan"

    Write-Warning "This operation creates billable AWS resources."

    $confirmation = Read-Host "Type APPLY to continue"

    if ($confirmation -cne "APPLY") {

        Write-Host "Provisioning cancelled."

        return
    }

    terraform apply `
        "-lock-timeout=30s" `
        deployment.tfplan

    Assert-Success "Terraform apply"

    Write-Host "Initializing application secrets..."

    & "$PSScriptRoot/initialize-secrets.ps1"

    Write-Host "Infrastructure outputs:"

    terraform output

    Assert-Success "Terraform outputs"

    Write-Host "Infrastructure provisioned successfully."

}
finally {

    Remove-Item deployment.tfplan `
        -ErrorAction SilentlyContinue

    Pop-Location
}
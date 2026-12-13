$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

$region = "eu-west-1"

$repo = "AhmadAdas21/Advanced-E-CommerceSystem"

function Assert-Success {
    param([string]$Step)

    if ($LASTEXITCODE -ne 0) {
        throw "$Step failed."
    }
}

# Verify AWS authentication
aws sts get-caller-identity --region $region

Assert-Success "AWS authentication"

# Retrieve state bucket
$bucket = terraform `
    "-chdir=$root/bootstrap" `
    output -raw state_bucket_name

Assert-Success "State bucket lookup"

$bucket = $bucket.Trim()

# Configure required Terraform variable
$myIp = (Invoke-RestMethod `
    "https://checkip.amazonaws.com").Trim()

$env:TF_VAR_alb_allowed_cidr_blocks = `
    '["' + $myIp + '/32"]'

Push-Location "$root/environments/dev"

try {

    terraform init "-backend-config=bucket=$bucket"

    Assert-Success "Terraform init"

    Write-Host "Generating destruction plan..."

    terraform plan `
        -destroy `
        "-lock-timeout=30s" `
        "-out=destroy.tfplan"

    Assert-Success "Terraform destroy plan"

    Write-Warning "All DEV application resources will be deleted."

    Write-Warning "Database contents will be permanently lost."

    $confirmation = Read-Host "Type DESTROY-DEV to continue"

    if ($confirmation -cne "DESTROY-DEV") {

        Write-Host "Destruction cancelled."

        return
    }

    # Prevent new automated deployments
    gh variable set DEPLOY_ENABLED `
        --body "false" `
        --repo $repo

    Assert-Success "Disable GitHub deployment"

    # Check for active deployment workflows
    $activeRuns = gh run list `
        --repo $repo `
        --workflow deploy.yml `
        --limit 100 `
        --json databaseId,status

    Assert-Success "Check GitHub workflow status"

    $running = $activeRuns |
        ConvertFrom-Json |
        Where-Object {
            $_.status -ne "completed"
        }

    if ($running) {

        throw "Deployment workflows are still active. Wait for completion before destruction."

    }

    Write-Warning "Verify that no SSM deployment commands are still running."

    $ssmConfirmation = Read-Host "Type SSM-CLEAR to confirm"

    if ($ssmConfirmation -cne "SSM-CLEAR") {

        Write-Host "Destruction cancelled."

        return
    }

    # Destroy development resources
    terraform apply `
        "-lock-timeout=30s" `
        destroy.tfplan

    Assert-Success "Infrastructure destruction"

    Write-Host "DEV infrastructure destroyed successfully."

    Write-Host "Checking remaining Terraform resources..."

    terraform state list

    Assert-Success "Terraform state verification"

}
finally {

    Remove-Item destroy.tfplan `
        -ErrorAction SilentlyContinue

    Pop-Location
}
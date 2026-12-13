$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

$repo = "AhmadAdas21/Advanced-E-CommerceSystem"

function Assert-Success {
    param([string]$Step)

    if ($LASTEXITCODE -ne 0) {
        throw "$Step failed."
    }
}

Write-Host "Checking GitHub authentication..."

gh auth status

Assert-Success "GitHub authentication"

# Disable deployment before changing variables
gh variable set DEPLOY_ENABLED `
    --body "false" `
    --repo $repo

Assert-Success "Disable deployment"

# Retrieve IAM role ARN
$roleArn = terraform `
    "-chdir=$root/environments/dev" `
    output -raw github_actions_role_arn

Assert-Success "IAM role lookup"

$roleArn = $roleArn.Trim()

# Retrieve EC2 instance ID
$instanceId = terraform `
    "-chdir=$root/environments/dev" `
    output -raw ec2_instance_id

Assert-Success "EC2 instance lookup"

$instanceId = $instanceId.Trim()

if ([string]::IsNullOrWhiteSpace($roleArn)) {
    throw "IAM role ARN is empty."
}

if ($instanceId -notmatch "^i-[a-f0-9]+$") {
    throw "Invalid EC2 instance ID."
}

# Configure GitHub repository variables
gh variable set AWS_DEPLOY_ROLE_ARN `
    --body $roleArn `
    --repo $repo

Assert-Success "Configure AWS role"

gh variable set EC2_INSTANCE_ID `
    --body $instanceId `
    --repo $repo

Assert-Success "Configure EC2 instance"

Write-Host "GitHub variables configured successfully."

Write-Host "Deployment remains disabled."
terraform {
  required_providers {
    aws = {
      source = "hashicorp/aws"
    }
  }
}

locals {
  parameter_prefix = "/${var.project_name}/${var.environment}"

  parameters = {
    "database/host"       = var.database_host
    "database/port"       = tostring(var.database_port)
    "database/name"       = var.database_name
    "database/username"   = var.database_username
    "database/secret-arn" = var.database_secret_arn

    "cache/host" = var.cache_host
    "cache/port" = tostring(var.cache_port)
    "cache/tls"  = "true"

    "ecr/repository-url" = var.ecr_repository_url
  }
}

resource "aws_ssm_parameter" "app" {
  for_each = local.parameters

  name  = "${local.parameter_prefix}/${each.key}"
  type  = "String"
  value = each.value
  tier  = "Standard"

  tags = {
    Environment = var.environment
    Project     = var.project_name
  }
}
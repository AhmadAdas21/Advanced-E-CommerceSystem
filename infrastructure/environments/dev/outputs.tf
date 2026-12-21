output "vpc_id" {
  description = "VPC ID"
  value       = module.networking.vpc_id
}

output "public_subnet_id" {
  description = "Public subnet ID"
  value       = module.networking.public_subnet_id
}

output "availability_zone" {
  description = "Deployment availability zone"
  value       = module.networking.availability_zone
}
output "security_group_id" {
  description = "EC2 security group ID"
  value       = module.security.security_group_id
}

output "iam_role_name" {
  description = "EC2 IAM role name"
  value       = module.security.iam_role_name
}

output "instance_profile_name" {
  description = "EC2 instance profile name"
  value       = module.security.instance_profile_name
}
output "ec2_instance_id" {
  description = "Application EC2 instance ID"
  value       = module.compute.instance_id
}

output "ec2_public_ip" {
  description = "Application public IP address"
  value       = module.compute.public_ip
}

output "ec2_private_ip" {
  description = "Application private IP address"
  value       = module.compute.private_ip
}

output "ec2_instance_type" {
  description = "Application EC2 instance type"
  value       = module.compute.instance_type
}

output "ec2_ami_id" {
  description = "Application EC2 AMI ID"
  value       = module.compute.ami_id
}
output "public_subnet_ids" {
  description = "Public subnet IDs"
  value       = module.networking.public_subnet_ids
}

output "private_subnet_ids" {
  description = "Private subnet IDs"
  value       = module.networking.private_subnet_ids
}

output "availability_zones" {
  description = "Deployment availability zones"
  value       = module.networking.availability_zones
}

output "private_route_table_id" {
  description = "Private route table ID"
  value       = module.networking.private_route_table_id
}
output "ecr_repository_name" {
  description = "Application ECR repository name"
  value       = module.ecr.repository_name
}

output "ecr_repository_url" {
  description = "Application ECR repository URL"
  value       = module.ecr.repository_url
}

output "ecr_repository_arn" {
  description = "Application ECR repository ARN"
  value       = module.ecr.repository_arn
}

output "ecr_registry_id" {
  description = "Application ECR registry ID"
  value       = module.ecr.registry_id
}
output "database_endpoint" {
  value = module.database.endpoint
}

output "database_identifier" {
  value = module.database.identifier
}

output "database_secret_arn" {
  value = module.database.master_secret_arn
}

output "cache_endpoint" {
  value = module.cache.endpoint
}

output "cache_port" {
  value = module.cache.port
}

output "configuration_parameter_prefix" {
  value = module.configuration.parameter_prefix
}

output "configuration_parameter_names" {
  value = module.configuration.parameter_names
}
output "alb_dns_name" {
  value = module.loadbalancer.dns_name
}

output "application_url" {
  value = module.loadbalancer.url
}

output "alb_arn" {
  value = module.loadbalancer.arn
}

output "target_group_arn" {
  value = module.loadbalancer.target_group_arn
}

output "cloudwatch_log_group" {
  value = module.monitoring.log_group_name
}

output "cloudwatch_dashboard_name" {
  value = module.monitoring.dashboard_name
}



output "cloudwatch_dashboard_url" {
  value = module.monitoring.dashboard_url
}

output "github_actions_role_arn" {
  value = module.cicd.github_actions_role_arn
}

output "github_oidc_provider_arn" {
  value = module.cicd.oidc_provider_arn
}
output "jwt_secret_arn" {
  description = "JWT signing secret ARN"
  value       = aws_secretsmanager_secret.jwt.arn
}

output "jwt_secret_name" {
  description = "JWT signing secret name"
  value       = aws_secretsmanager_secret.jwt.name
}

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
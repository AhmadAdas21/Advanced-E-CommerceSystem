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
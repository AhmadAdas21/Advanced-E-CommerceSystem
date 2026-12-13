output "vpc_id" {
  description = "ID of the created VPC"
  value       = aws_vpc.main.id
}

output "public_subnet_id" {
  description = "ID of the public subnet"
  value       = aws_subnet.public.id
}

output "internet_gateway_id" {
  description = "ID of the Internet Gateway"
  value       = aws_internet_gateway.main.id
}

output "public_route_table_id" {
  description = "ID of the public route table"
  value       = aws_route_table.public.id
}

output "availability_zone" {
  description = "Availability zone of the public subnet"
  value       = aws_subnet.public.availability_zone
}
output "public_subnet_ids" {
  description = "Public subnet IDs across two availability zones"

  value = [
    aws_subnet.public.id,
    aws_subnet.public_secondary.id
  ]
}

output "private_subnet_ids" {
  description = "Private subnet IDs"
  value       = aws_subnet.private[*].id
}

output "private_route_table_id" {
  description = "Private route table ID"
  value       = aws_route_table.private.id
}

output "availability_zones" {
  description = "Availability zones used by the network"

  value = [
    aws_subnet.public.availability_zone,
    aws_subnet.public_secondary.availability_zone
  ]
}
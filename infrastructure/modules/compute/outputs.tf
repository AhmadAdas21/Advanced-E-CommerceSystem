output "instance_id" {
  description = "EC2 instance ID"
  value       = aws_instance.app.id
}

output "public_ip" {
  description = "Public IPv4 address of the EC2 instance"
  value       = aws_instance.app.public_ip
}

output "private_ip" {
  description = "Private IPv4 address of the EC2 instance"
  value       = aws_instance.app.private_ip
}

output "instance_type" {
  description = "EC2 instance type"
  value       = aws_instance.app.instance_type
}

output "ami_id" {
  description = "AMI used by the EC2 instance"
  value       = nonsensitive(aws_instance.app.ami)
}

output "availability_zone" {
  description = "EC2 availability zone"
  value       = aws_instance.app.availability_zone
}
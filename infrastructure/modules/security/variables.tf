variable "project_name" {
  description = "Project name"
  type        = string
}

variable "environment" {
  description = "Deployment environment"
  type        = string
}

variable "vpc_id" {
  description = "ID of the VPC"
  type        = string
}
variable "ecr_repository_arn" {
  description = "ARN of the ECR repository accessible by EC2"
  type        = string
}
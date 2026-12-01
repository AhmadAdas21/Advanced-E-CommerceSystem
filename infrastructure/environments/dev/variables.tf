variable "aws_region" {
  description = "AWS deployment region"
  type        = string
  default     = "eu-west-1" ##its mean ireland region 
}

variable "project_name" {
  description = "Project name"
  type        = string
  default     = "advanced-ecommerce"
}

variable "environment" {
  description = "Infrastructure environment"
  type        = string
  default     = "dev"
}

variable "vpc_cidr" {
  description = "VPC CIDR block"
  type        = string
  default     = "10.0.0.0/16"
}

variable "public_subnet_cidr" {
  description = "Public subnet CIDR block"
  type        = string
  default     = "10.0.1.0/24"
}
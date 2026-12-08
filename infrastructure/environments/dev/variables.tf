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
variable "instance_type" {
  description = "EC2 instance type"
  type        = string
  default     = "m7i-flex.large"
}

variable "root_volume_size" {
  description = "Root EBS volume size in GiB"
  type        = number
  default     = 30
}

variable "associate_public_ip" {
  description = "Assign a public IPv4 address to EC2"
  type        = bool
  default     = true
}
variable "second_public_subnet_cidr" {
  description = "Second public subnet CIDR"
  type        = string
  default     = "10.0.2.0/24"
}

variable "private_subnet_cidrs" {
  description = "Private subnet CIDR blocks"
  type        = list(string)

  default = [
    "10.0.11.0/24",
    "10.0.12.0/24"
  ]
}
variable "alb_allowed_cidr_blocks" {
  description = "Trusted IPv4 CIDRs allowed to access the ALB"
  type        = set(string)

  validation {
    condition     = length(var.alb_allowed_cidr_blocks) > 0
    error_message = "At least one trusted CIDR must be provided."
  }
}

variable "github_repository" {
  type    = string
  default = "AhmadAdas21/Advanced-E-CommerceSystem"
}

variable "github_branch" {
  type    = string
  default = "feature/Cloud-Infrastructure"
}

variable "existing_github_oidc_provider_arn" {
  type    = string
  default = null
}
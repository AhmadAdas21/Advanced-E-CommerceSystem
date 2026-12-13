variable "project_name" {
  type = string
}

variable "environment" {
  type = string
}

variable "github_repository" {
  description = "GitHub repository in owner/repository format"
  type        = string
}

variable "github_branch" {
  description = "Branch trusted to assume the AWS IAM role"
  type        = string
}

variable "ecr_repository_arn" {
  type = string
}

variable "existing_oidc_provider_arn" {
  description = "Existing GitHub OIDC provider ARN, if available"
  type        = string
  default     = null
}
variable "aws_region" {
  type = string
}

variable "instance_id" {
  description = "EC2 instance authorized for deployment"
  type        = string
}
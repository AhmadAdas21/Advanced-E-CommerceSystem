variable "aws_region" {
  description = "AWS deployment region"
  type        = string
  default     = "eu-west-1"
}

variable "project_name" {
  description = "Project name"
  type        = string
  default     = "advanced-ecommerce"
}
variable "budget_email" {
  description = "Email address for AWS budget alerts"
  type        = string
}

variable "monthly_budget_usd" {
  description = "Monthly AWS budget in USD"
  type        = string
  default     = "3"
}
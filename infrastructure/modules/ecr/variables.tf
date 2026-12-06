variable "project_name" {
  description = "Project name"
  type        = string
}

variable "environment" {
  description = "Deployment environment"
  type        = string
}

variable "force_delete" {
  description = "Allow deleting the repository with existing images"
  type        = bool
  default     = false
}

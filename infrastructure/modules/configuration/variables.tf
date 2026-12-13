variable "project_name" {
  type = string
}

variable "environment" {
  type = string
}

variable "database_host" {
  type = string
}

variable "database_port" {
  type = number
}

variable "database_name" {
  type = string
}

variable "database_username" {
  type = string
}

variable "database_secret_arn" {
  type = string
}

variable "cache_host" {
  type = string
}

variable "cache_port" {
  type = number
}

variable "ecr_repository_url" {
  type = string
}
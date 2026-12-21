variable "project_name" {
  type = string
}

variable "environment" {
  type = string
}

variable "vpc_id" {
  type = string
}

variable "public_subnet_ids" {
  type = list(string)
}

variable "app_security_group_id" {
  type = string
}

variable "instance_id" {
  type = string
}

variable "app_port" {
  type    = number
  default = 8080
}

variable "allowed_cidr_blocks" {
  description = "IPv4 CIDRs allowed to access the ALB"
  type        = set(string)
}
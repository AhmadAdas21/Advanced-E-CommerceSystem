terraform {
  required_providers {
    aws = {
      source = "hashicorp/aws"
    }
  }
}
resource "aws_ecr_repository" "app" {
  name = "${var.project_name}-${var.environment}-api"

  force_delete         = var.force_delete
  image_tag_mutability = "IMMUTABLE"
  tags = {
    Name = "${var.project_name}-${var.environment}-ecr"
  }
  image_scanning_configuration {
    scan_on_push = true
  }

  encryption_configuration {
    encryption_type = "AES256"
  }
}
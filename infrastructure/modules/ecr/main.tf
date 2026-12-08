terraform {
  required_providers {
    aws = {
      source = "hashicorp/aws"
    }
  }
}
resource "aws_ecr_repository" "app" {
  name = "${var.project_name}-${var.environment}-api"

  force_delete = var.force_delete
  image_tag_mutability = "IMMUTABLE"
  tags = {
    Name = "${var.project_name}-${var.environment}-ecr"
  }
  
}
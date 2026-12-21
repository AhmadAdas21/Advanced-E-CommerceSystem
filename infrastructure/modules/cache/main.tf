terraform {
  required_providers {
    aws = {
      source = "hashicorp/aws"
    }
  }
}

resource "aws_elasticache_subnet_group" "app" {
  name       = "${var.project_name}-${var.environment}-cache"
  subnet_ids = var.private_subnet_ids
}

resource "aws_security_group" "cache" {
  name        = "${var.project_name}-${var.environment}-cache-sg"
  description = "Security group for application cache"
  vpc_id      = var.vpc_id
}

resource "aws_vpc_security_group_ingress_rule" "redis" {
  security_group_id            = aws_security_group.cache.id
  referenced_security_group_id = var.app_security_group_id

  ip_protocol = "tcp"
  from_port   = 6379
  to_port     = 6379

  description = "Allow cache access from application EC2"
}

resource "aws_elasticache_replication_group" "app" {
  replication_group_id = "${var.project_name}-${var.environment}-cache"

  description = "Application distributed cache"

  engine               = "valkey"
  engine_version       = "7.2"
  parameter_group_name = "default.valkey7"

  node_type          = var.node_type
  num_cache_clusters = 1
  port               = 6379

  subnet_group_name = aws_elasticache_subnet_group.app.name

  security_group_ids = [
    aws_security_group.cache.id
  ]

  automatic_failover_enabled = false
  multi_az_enabled           = false

  at_rest_encryption_enabled = true
  transit_encryption_enabled = true
  transit_encryption_mode    = "required"

  snapshot_retention_limit = 0

  tags = {
    Name = "${var.project_name}-${var.environment}-cache"
  }
}
terraform {
  required_providers {
    aws = {
      source = "hashicorp/aws"
    }
  }
}

resource "aws_db_subnet_group" "app" {
  name       = "${var.project_name}-${var.environment}-db"
  subnet_ids = var.private_subnet_ids

  tags = {
    Name = "${var.project_name}-${var.environment}-db-subnets"
  }
}

resource "aws_security_group" "database" {
  name        = "${var.project_name}-${var.environment}-db-sg"
  description = "Security group for RDS SQL Server"
  vpc_id      = var.vpc_id
}

resource "aws_vpc_security_group_ingress_rule" "sql_server" {
  security_group_id            = aws_security_group.database.id
  referenced_security_group_id = var.app_security_group_id

  ip_protocol = "tcp"
  from_port   = 1433
  to_port     = 1433

  description = "Allow SQL Server access from application EC2"
}

resource "aws_db_instance" "app" {
  identifier = "${var.project_name}-${var.environment}-db"

  engine         = "sqlserver-ex"
  instance_class = var.instance_class
  license_model  = "license-included"

  allocated_storage = var.allocated_storage
  storage_type      = "gp3"
  storage_encrypted = true

  username                    = var.master_username
  manage_master_user_password = true

  port = 1433

  db_subnet_group_name = aws_db_subnet_group.app.name

  vpc_security_group_ids = [
    aws_security_group.database.id
  ]

  publicly_accessible = false
  multi_az            = false

  backup_retention_period = 1

  deletion_protection      = false
  skip_final_snapshot      = true
  delete_automated_backups = true

  auto_minor_version_upgrade = true

  tags = {
    Name = "${var.project_name}-${var.environment}-database"
  }
}
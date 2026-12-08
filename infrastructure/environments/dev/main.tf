module "networking" {
  source = "../../modules/networking"

  project_name = var.project_name
  environment  = var.environment

  vpc_cidr                  = var.vpc_cidr
  public_subnet_cidr        = var.public_subnet_cidr
  second_public_subnet_cidr = var.second_public_subnet_cidr
  private_subnet_cidrs      = var.private_subnet_cidrs
}
module "ecr" {
  source = "../../modules/ecr"

  project_name = var.project_name
  environment  = var.environment
  force_delete = true
}
module "security" {
  source = "../../modules/security"

  project_name = var.project_name
  environment  = var.environment
  vpc_id       = module.networking.vpc_id

  ecr_repository_arn = module.ecr.repository_arn
}
module "compute" {
  source = "../../modules/compute"

  project_name = var.project_name
  environment  = var.environment

  subnet_id             = module.networking.public_subnet_id
  security_group_id     = module.security.security_group_id
  instance_profile_name = module.security.instance_profile_name

  instance_type       = var.instance_type
  root_volume_size    = var.root_volume_size
  associate_public_ip = var.associate_public_ip

  depends_on = [
    module.networking,
    module.security
  ]
}
module "database" {
  source = "../../modules/database"

  project_name = var.project_name
  environment  = var.environment

  vpc_id                = module.networking.vpc_id
  private_subnet_ids    = module.networking.private_subnet_ids
  app_security_group_id = module.security.security_group_id

  instance_class    = "db.t3.small"
  allocated_storage = 20
}

module "cache" {
  source = "../../modules/cache"

  project_name = var.project_name
  environment  = var.environment

  vpc_id                = module.networking.vpc_id
  private_subnet_ids    = module.networking.private_subnet_ids
  app_security_group_id = module.security.security_group_id

  node_type = "cache.t4g.micro"
}

module "configuration" {
  source = "../../modules/configuration"

  project_name = var.project_name
  environment  = var.environment

  database_host       = module.database.address
  database_port       = module.database.port
  database_name       = "AdvancedECommerce"
  database_username   = module.database.username
  database_secret_arn = module.database.master_secret_arn

  cache_host = module.cache.endpoint
  cache_port = module.cache.port

  ecr_repository_url = module.ecr.repository_url
}

resource "aws_iam_role_policy" "app_configuration" {
  name = "${var.project_name}-${var.environment}-configuration"
  role = module.security.iam_role_name

  policy = jsonencode({
    Version = "2012-10-17"

    Statement = [
      {
        Sid    = "ReadApplicationParameters"
        Effect = "Allow"

        Action = [
          "ssm:GetParameter",
          "ssm:GetParameters"
        ]

        Resource = module.configuration.parameter_arns
      },
      {
        Sid    = "ReadDatabaseSecret"
        Effect = "Allow"

        Action = [
          "secretsmanager:GetSecretValue"
        ]

        Resource = module.database.master_secret_arn
      }
    ]
  })
}
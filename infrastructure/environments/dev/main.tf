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
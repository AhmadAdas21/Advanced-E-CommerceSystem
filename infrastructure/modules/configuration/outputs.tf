output "parameter_prefix" {
  value = local.parameter_prefix
}

output "parameter_arns" {
  value = [
    for parameter in aws_ssm_parameter.app : parameter.arn
  ]
}

output "parameter_names" {
  value = [
    for parameter in aws_ssm_parameter.app : parameter.name
  ]
}
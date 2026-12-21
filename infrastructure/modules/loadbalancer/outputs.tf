output "dns_name" {
  value = aws_lb.app.dns_name
}

output "arn" {
  value = aws_lb.app.arn
}

output "arn_suffix" {
  value = aws_lb.app.arn_suffix
}

output "security_group_id" {
  value = aws_security_group.alb.id
}

output "target_group_arn" {
  value = aws_lb_target_group.app.arn
}

output "target_group_arn_suffix" {
  value = aws_lb_target_group.app.arn_suffix
}

output "zone_id" {
  value = aws_lb.app.zone_id
}

output "url" {
  value = "http://${aws_lb.app.dns_name}"
}
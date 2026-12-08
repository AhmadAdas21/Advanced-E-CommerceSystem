output "address" {
  value = aws_db_instance.app.address
}

output "endpoint" {
  value = aws_db_instance.app.endpoint
}

output "port" {
  value = aws_db_instance.app.port
}

output "username" {
  value = aws_db_instance.app.username
}

output "security_group_id" {
  value = aws_security_group.database.id
}

output "master_secret_arn" {
  value = aws_db_instance.app.master_user_secret[0].secret_arn
}

output "identifier" {
  value = aws_db_instance.app.identifier
}
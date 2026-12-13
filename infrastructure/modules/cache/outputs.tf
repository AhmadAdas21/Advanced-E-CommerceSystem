output "endpoint" {
  value = aws_elasticache_replication_group.app.primary_endpoint_address
}

output "port" {
  value = aws_elasticache_replication_group.app.port
}

output "security_group_id" {
  value = aws_security_group.cache.id
}

output "replication_group_id" {
  value = aws_elasticache_replication_group.app.id
}
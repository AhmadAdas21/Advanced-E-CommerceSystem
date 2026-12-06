data "aws_caller_identity" "current" {}

resource "aws_s3_bucket" "terraform_state" {
  bucket = "${var.project_name}-tfstate-${data.aws_caller_identity.current.account_id}-${var.aws_region}"

  force_destroy = false

  lifecycle {
    prevent_destroy = true
  }

  tags = {
    Name = "${var.project_name}-terraform-state"
  }
}
resource "aws_s3_bucket_versioning""terraform_state"{
bucket=aws_s3_bucket.terraform_state.id
versioning_configuration{
status="Enabled"
}
}
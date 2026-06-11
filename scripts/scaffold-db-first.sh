#!/usr/bin/env bash
set -euo pipefail

CONNECTION_NAME="${1:-SchoolDb}"

dotnet ef dbcontext scaffold "Name=ConnectionStrings:${CONNECTION_NAME}" Microsoft.EntityFrameworkCore.SqlServer \
  --context SchoolContext \
  --context-dir Data \
  --output-dir Models \
  --no-onconfiguring \
  --force

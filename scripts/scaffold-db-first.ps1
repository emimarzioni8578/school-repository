param(
    [string]$ConnectionName = "SchoolDb"
)

dotnet ef dbcontext scaffold "Name=ConnectionStrings:$ConnectionName" Microsoft.EntityFrameworkCore.SqlServer `
  --context SchoolContext `
  --context-dir Data `
  --output-dir Models `
  --no-onconfiguring `
  --force

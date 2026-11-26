$ErrorActionPreference = 'Stop'

dotnet build "$PSScriptRoot/tests/SkillIssue.Tests/SkillIssue.Tests.csproj"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test "$PSScriptRoot/tests/SkillIssue.Tests/SkillIssue.Tests.csproj" --no-build
exit $LASTEXITCODE

[CmdletBinding()]
param(
	[ValidateSet("Development", "Production")]
	[string]$Environment = "Development"
)

$publishDirectory = Join-Path $PSScriptRoot "PublishedProject"
$executablePath = Join-Path $publishDirectory "NoteService.Api.exe"

if (-not (Test-Path -LiteralPath $executablePath -PathType Leaf)) {
	Write-Error "The NoteService executable was not found at '$executablePath'. Publish the project first."
	exit 1
}

Push-Location $publishDirectory
try {
	& $executablePath --environment $Environment
	$exitCode = $LASTEXITCODE
	if ($exitCode -ne 0) {
		Write-Error "NoteService exited with code $exitCode. Check the console output and service logs."
		exit $exitCode
	}
}
catch {
	Write-Error "Failed to start NoteService: $($_.Exception.Message)"
	exit 1
}
finally {
	Pop-Location
}

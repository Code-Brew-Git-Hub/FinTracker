#Requires -Version 5.1
Set-Location (Split-Path $PSScriptRoot -Parent)
docker compose --env-file .env -f docker/docker-compose.yml -f docker/docker-compose.local.yml down
exit $LASTEXITCODE

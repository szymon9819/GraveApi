SHELL := /bin/bash

.PHONY: restore build format-check format-fix verify

restore:
	dotnet restore
	dotnet tool restore

build:
	dotnet build -warnaserror

format-check:
	dotnet tool run dotnet-format GraveApi.sln --verify-no-changes

format-fix:
	dotnet tool run dotnet-format GraveApi.sln

verify: restore build format-check

run-tests:
	ASPNETCORE_ENVIRONMENT=Test dotnet test --no-build --verbosity normal

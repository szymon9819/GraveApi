SHELL := /bin/bash

.PHONY: restore build format-check format-fix verify

restore:
	dotnet restore
	dotnet tool restore

build:
	dotnet build -warnaserror

format-check:
	dotnet tool run dotnet-format GraveApi.sln --check

format-fix:
	dotnet tool run dotnet-format GraveApi.sln

verify: restore build format-check

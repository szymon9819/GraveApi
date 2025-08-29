SHELL := /bin/bash

.PHONY: restore build format-check format-fix verify

restore:
	dotnet restore
	dotnet tool restore

build:
	dotnet build -warnaserror

format-check:
	dotnet format --verify-no-changes

format-fix:
	dotnet format

verify: restore build format-check

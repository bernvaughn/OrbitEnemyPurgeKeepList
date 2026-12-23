SLN := OrbitEnemyPurgeKeepList.sln

.PHONY: build test lint

build:
	dotnet build $(SLN) -c Release

test:
	dotnet test $(SLN) -c Release

lint:
	dotnet format $(SLN) --verify-no-changes

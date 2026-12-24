SLN := OrbitEnemyPurgeKeepList.sln

.PHONY: build test lint package check-version icon

build:
	dotnet build $(SLN) -c Release

test:
	dotnet test $(SLN) -c Release
	python3 -m unittest discover -s tests/scripts

lint:
	dotnet format $(SLN) --verify-no-changes

package: build
	python3 scripts/package.py

check-version:
	python3 scripts/check_version.py

icon:
	python3 scripts/make_icon.py

.PHONY: db-up run-tests db-dn add-migration update-db psql

TS=$(shell date +"%Y%m%d_%H%M%S")

run:
	@dotnet run --project ./src/MyClinic.Api/

db-up:
	@docker compose -f ./database/compose.yaml up -d

db-dn:
	@docker compose -f ./database/compose.yaml down

rm-db:
	@docker compose -f ./database/compose.yaml down -v

run-tests:
	dotnet test

migration:
	@dotnet ef migrations add $(filter-out $@, $(MAKECMDGOALS)) \
		--project ./src/MyClinic.Infrastructure \
		--startup-project ./src/MyClinic.Api \
		--output-dir Migrations \
		--context AppDbContext

update-db:
	@dotnet ef database update \
		--project ./src/MyClinic.Infrastructure \
		--startup-project ./src/MyClinic.Api \
		--context AppDbContext \

psql:
	@docker exec -it db_container psql -U user

dump-schema:
	@docker exec db_container pg_dump -U user -d user -s -F p -E UTF8 -f /tmp/schema.sql
	@docker cp db_container:/tmp/schema.sql ~/Downloads/schema_$(TS).sql
	@echo "Schema dumped"

lines:
	@git ls-files | xargs wc -l | tail -1 | awk '{print $$1}'

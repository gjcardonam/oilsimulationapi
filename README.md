# OilSimulation API

API minimal para validar payloads de simulacion de produccion petrolera.

## Endpoint

`POST /api/simulations/validate`

Responde `200 OK` cuando el payload es valido y `400 Bad Request` con errores cuando no lo es.

## Payload de ejemplo

`samples/simulation-request.example.json`

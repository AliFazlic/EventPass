# EventPassFunctions — Azure Functions projekt

## Lokalno pokretanje

### Preduvjeti
- [Azure Functions Core Tools v4](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local)
- .NET 8 SDK
- Azurite (za lokalni Azure Storage emulator) ili Azure Storage account

### Pokretanje
```bash
cd EventPassFunctions
func start
```

Funkcija će biti dostupna na:
```
http://localhost:7071/api/SendOrderConfirmation
```

### Testiranje (PowerShell / curl)
```bash
curl -X POST http://localhost:7071/api/SendOrderConfirmation \
  -H "Content-Type: application/json" \
  -d '{"email":"test@eventpass.com","eventName":"Rock Festival","orderId":1,"totalAmount":49.99}'
```

### Integracija s .NET API-jem
`appsettings.json` u `EventPass.API` projektu sadrži URL:
```json
"AzureFunctions": {
  "SendOrderConfirmationUrl": "http://localhost:7071/api/SendOrderConfirmation"
}
```

Za produkciju, zamijeniti URL s pravim Azure Function URL-om iz Azure Portala.

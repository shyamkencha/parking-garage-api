# Error handling and error codes

Every failed request returns the same JSON body. Clients should act on `internalCode`, which never changes. The texts can be improved without breaking clients.

```json
{
  "name": "GarageFull",
  "statusCode": 409,
  "internalCode": 2001,
  "shortMessage": "Garage is full",
  "detailedMessage": "The garage is full: all 50 spaces are occupied.",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736"
}
```

| Field             | Meaning                                                         |
|-------------------|-----------------------------------------------------------------|
| `name`            | Name of the error                                               |
| `statusCode`      | HTTP status code of the response                                |
| `internalCode`    | Stable error code                                               |
| `shortMessage`    | Short description                                               |
| `detailedMessage` | Explanation with the details of this request                    |
| `traceId`         | Identifies the request in the logs. Quote it in a bug report.   |

## Error codes

| Code | Name                   | HTTP | When                                                              |
|------|------------------------|------|-------------------------------------------------------------------|
| 1000 | `ValidationError`      | 400  | The body is missing, is not valid JSON or a field is missing, or a query parameter cannot be read (for example `page=abc`) |
| 1001 | `InternalServerError`  | 500  | Unexpected error. The details are only in the log.                |
| 2000 | `InvalidLicensePlate`  | 400  | The plate is empty, too short or long, or has unsupported characters |
| 2001 | `GarageFull`           | 409  | A car enters and every space is occupied                          |
| 2002 | `VehicleAlreadyInside` | 409  | A car enters whose plate is already inside                        |
| 2003 | `VehicleNotInside`     | 404  | A car leaves that is not inside                                   |
| 2004 | `InvalidStayQuery`     | 400  | `GET /stays` has a page, page size, date range or filter that is out of range |

1xxx are generic errors, 2xxx are parking rules.

## How it works

1. The code raises a rule violation, for example `throw new GarageFullException(capacity)`. Each exception derives from `ParkingException` and carries its error code and the values for the message.
2. `ExceptionHandlingMiddleware` catches it, looks the code up in the error catalog (`src/ParkingGarage.Api/errorCatalog.json`) and writes the response.
3. Rule violations are logged as information. Any other exception is logged as an error with its stack trace, and the client only receives code 1001 without internal details.
4. Invalid request bodies are turned into code 1000 in the same format.

The catalog is checked at startup. The application does not start when a code in `ErrorCodes` has no entry, when a code is defined twice, or when a status code is not between 400 and 599.

## Adding an error

1. Add a constant to `ErrorCodes` in the domain project.
2. Add an exception that derives from `ParkingException` and passes that code.
3. Add the entry to `errorCatalog.json`. Use `{0}`, `{1}` for values from the exception.

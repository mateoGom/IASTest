# Brio Activaciones frontend

Simple frontend made with HTML, CSS, and vanilla JavaScript. It consumes the
existing backend endpoints for registering and listing prospects.

## Run

1. Start the API on `http://localhost:53040`.
2. From this folder, start a static server on port `5500`:

```powershell
py -m http.server 5500
```

3. Open `http://localhost:5500`.

The API base URL and test token can be changed at the bottom of the page. The
default token is `tok-prm-014`, which is assigned to `PDV-27`.

Do not open `index.html` directly with `file://`. The page must be served over
HTTP so the browser can send the API request and receive the development CORS
headers.

## Frontend features

- Registration form with document, contact, city, birth date, channels, and policy consent.
- Native browser validation for required fields and email/date inputs.
- Campaign selector for `PDV-27`, `UNI-27`, and `FER-OCT26`.
- Paginated listing with previous/next controls and a refresh action.
- Loading, success, duplicate-registration, and API-error messages.
- The API returns masked prospect data; the frontend does not persist prospect data in browser storage.

## API configuration

The bottom of the page contains two development settings:

| Setting | Default | Purpose |
|---|---|---|
| API base URL | `http://localhost:53040` | Address of the .NET API |
| Test token | `tok-prm-014` | Simulated promoter authentication |

The frontend calls these backend routes:

```text
GET  /api/v1/campaigns/{campaignCode}/prospects?page=1&pageSize=20
POST /api/v1/campaigns/{campaignCode}/prospects
```

The route and query parameter names are English. The JSON payload and response
property names follow the exercise contract, for example `tipoDocumento`,
`nombres`, `canalesAutorizados`, `elementos`, and `paginacion`.

## Seed data and tokens

The selected token must be assigned to the selected campaign:

| Token | Promoter | Available campaigns | Use in the frontend |
|---|---|---|---|
| `tok-prm-014` | `PRM-014` | `PDV-27` | Default configuration |
| `tok-prm-022` | `PRM-022` | `PDV-27`, `UNI-27` | Required for `UNI-27` |
| `tok-prm-031` | `PRM-031` | `FER-OCT26` | Required for `FER-OCT26` |

After running `database/schema.sql` and `database/seed.sql`, the default seed
contains two example prospects for `PDV-27`, five example prospects for
`UNI-27`, and 20 synthetic `UNI-27` prospects. `FER-OCT26` has no seeded
prospects by default. Additional registrations made through the frontend are
added to these totals.

If the frontend shows `401`, check the token. If it shows `403`, the token is
valid but is not assigned to the selected campaign.

## Pagination scenarios

The API page size used by the frontend is 20. The `Siguiente` button is enabled
only when the API reports `paginacion.haySiguiente: true`.

- `PDV-27` may have fewer than 20 records in a clean database, so `Siguiente`
  is correctly disabled. Register at least 21 different prospects to create a
  second page.
- `UNI-27` has more than 20 records after the default seed, so select `UNI-27`
  and change the token to `tok-prm-022` to test the second page.
- `FER-OCT26` starts empty. Use `tok-prm-031` and register prospects to test
  its listing.
- To test the duplicate flow, submit the same document twice in the same
  campaign. The first request creates the prospect; the second reports that it
  is already registered and does not deliver another gift.

## Troubleshooting

- `NetworkError when attempting to fetch resource`: confirm the API is running
  on port `53040`, serve this folder over HTTP, and open `http://localhost:5500`
  instead of opening `index.html` with `file://`.
- The page is empty: confirm the selected token has access to the selected
  campaign and that the database seed has been executed.
- `Siguiente` is disabled: the current page contains all available records;
  use `UNI-27` with `tok-prm-022` or add more records.
- `422`: review the campaign's age range, current policy version
  `PTD-2026-03`, document format, and required fields.

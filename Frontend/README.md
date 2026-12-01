# Northstar Market frontend

Angular 18 and Bootstrap 5 storefront for the ReSkillAPI ecommerce API.

## Run locally

Start the API in another terminal with `dotnet run --project Api --launch-profile http`, then run:

```powershell
cd Frontend
npm install
npm start
```

Open `http://localhost:4200`. The API URL is configured in `src/environments/environment.ts`.

Product browsing is public. Use the local Development Admin account (`admin` / `Admin@12345`) to open the category manager and product create/edit forms. The frontend stores the short-lived JWT in browser local storage and sends it with Admin write requests.

The API allows the Angular development origin `http://localhost:4200` through CORS. For a deployed frontend, update the API CORS policy and frontend API URL to match the deployment.

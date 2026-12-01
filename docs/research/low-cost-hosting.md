# Low-cost hosting for ASP.NET Core + SQL Server + React

Research for issue #2. Sources checked 2026-12-01. Prices are USD, East US, pay-as-you-go, taken from the Azure Retail Prices API (`https://prices.azure.com/api/retail/prices`) unless noted. Monthly figures use 730 hours.

## Answer

**Recommended setup: one Azure App Service (Linux, Free F1) that serves both the ASP.NET Core API and the built React SPA from `wwwroot`, plus one Azure SQL Database free-tier database set to auto-pause at the monthly limit. Estimated cost: $0/month.** If cold starts or the F1 quotas cause trouble, move the same app to Linux B1 (about $12.41/month). No code or pipeline changes are needed for that move.

Why this shape:

- **Same origin for cookie auth.** If the API serves the SPA, the browser sees one origin (`https://<app>.azurewebsites.net`). The HttpOnly Identity cookie is first-party and same-site, and you don't need CORS. Splitting the SPA and API across Azure default hostnames makes them cross-site, because `azurewebsites.net` and `azurestaticapps.net` are both on the Public Suffix List (see the Static Web Apps section).
- **The database is the binding constraint, and the free tier covers it.** Azure SQL Database (the SQL Server engine) has a free tier that doesn't expire. It works with "most" subscription types. You can't run SQL Server more cheaply yourself, because self-hosted SQL Server needs 2 GB RAM on an always-on host.
- **Paying for B1 doesn't remove the main cold start.** A free-tier database always auto-pauses after 15 idle minutes, and that delay can't be changed. Resuming takes about a minute whatever the web tier is. B1's Always On only removes the shorter app warm-up, which isn't worth $12/month for a demo.

## Options compared

| Option | Monthly cost | Cold start | Limits / expiry | Fit |
|---|---|---|---|---|
| **App Service Linux F1 (API + SPA) + Azure SQL free** | **$0** | App unloads after 20 min idle. DB pauses after 15 min idle, and resume takes about 1 min. | F1: 60 CPU-min/day, 1 GB RAM, 165 MB/day outbound, no custom domain, no SLA. SQL free: 100,000 vCore-s/month, 32 GB. | **Recommended** |
| App Service Linux B1 (API + SPA) + Azure SQL free | ~$12.41 | App stays warm (Always On). DB still pauses and resumes. | No CPU or bandwidth quota. Custom domain and managed certificate available. 99.95% SLA. | Upgrade path |
| Static Web Apps Free (SPA) + App Service (API) | $0 + API tier | Same as the API host | SWA Free can't link an App Service or Container Apps backend, so the API is on another site. | Breaks same-site cookies |
| Static Web Apps Standard + linked App Service/Container Apps API | SWA Standard fee (not shown on the pricing page when fetched) + API tier | Same as the API host | `/api` is proxied on the same origin. 45 s request limit, no WebSockets. | Works, but costs more than F1 or B1 alone for no gain |
| Azure Container Apps, Consumption, scale to zero (API + SPA in one image) | ~$0 within the free grant | Container cold start on the first request after scale-in, then the DB resume on top | Free grant per subscription per month: 180,000 vCPU-s, 360,000 GiB-s, 2M requests. Needs an image registry (GHCR is free for public images). | Viable alternative with more moving parts |
| Self-hosted SQL Server (Express or Developer container) on App Service, Container Apps or a VM | Not near zero | n/a | SQL Server on Linux needs **2 GB RAM and 2 cores minimum**. B1 has only 1.75 GB. On Container Apps it would have to run all the time, and storage on Azure Files is awkward. | Rejected |

## Findings and sources

### Azure SQL Database free tier

- "For each database, you get 100,000 vCore seconds, 32 GB of data, and 32 GB of backup storage free per month for the lifetime of your subscription." You can create up to 10 such databases per subscription. Eligible: "most Azure subscription types". Not eligible: Azure for Students Starter. [Free tier docs](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier) (updated 2026-11-18)
- You choose what happens when the monthly limit runs out:
  - **Auto-pause:** the DB "is inaccessible until the allowance resets at the start of the next calendar month".
  - **Continue for charges:** overage is billed at General Purpose serverless rates, and "You can't switch back to the auto-pause option." (same page)
- "The free tier databases automatically pause after 15 minutes of inactivity. The auto-pause delay is fixed and can't be changed." Open sessions from SSMS or VS Code keep it awake and consume vCore-seconds. (same page)
- No SLA. You can only create a new database on the free tier; you can't convert an existing one. (same page)
- Provisioning: `az sql db create ... --edition GeneralPurpose --family Gen5 --capacity 2 --compute-model Serverless --use-free-limit true --free-limit-exhaustion-behavior AutoPause`. (same page)
- Resume: the first connection to a paused DB "returns an error stating that the database is unavailable with error code 40613 ... Databases generally resume in less than one minute." Latency is "generally about one minute to auto-resume". Retry logic is required. The docs link [EF Core retry guidance](https://learn.microsoft.com/en-us/azure/architecture/best-practices/retry-service-specific#sql-database-using-entity-framework-core), which means `EnableRetryOnFailure`. [Auto-pause/resume](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-auto-pause-resume)
- Billing: "vCore unit price * maximum (minimum vCores, vCores used, minimum memory GB * 1/3, memory GB used * 1/3)", charged per second while online. [Serverless billing](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-billing). The default minimum is 0.5 vCores. [Serverless overview](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-overview)

**Budget arithmetic (my estimate, not a vendor figure).** Assume the minimum bill is about 0.5–0.7 vCore while online:

- 100,000 vCore-s is about **40–55 online hours per month**.
- Each demo visit keeps the DB online for at least 15 idle minutes before it pauses, which costs about 450–630 vCore-s. That gives roughly **150–200 separate wake-ups per month**. This is plenty for a portfolio demo.
- The danger is anything that keeps the DB awake: uptime pings or health checks that query the DB, background jobs, or an open SSMS window. A DB pinged every 15 minutes or more often never pauses, and with auto-pause chosen it burns the allowance in about two days and then stays offline until the 1st of the next month.

### Azure App Service

- **Prices (Retail Prices API, eastus):**
  - F1 Free (Linux and Windows): $0.00/hour.
  - **B1 Linux: $0.017/hour, about $12.41/month.**
  - B1 Windows: $0.075/hour, about $54.75/month. Use Linux.
- **F1 vs B1 limits** ([App Service limits](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#azure-app-service-limits)):
  - CPU: F1 allows 60 minutes per day and 3 minutes per 5 minutes; B1 is unlimited.
  - Memory: F1 has 1,024 MB; B1 has 1.75 GB ([Linux pricing page](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/)).
  - Bandwidth: F1 allows 165 MB of outbound traffic (a daily quota, per the quota docs below); B1 is unlimited.
  - Custom domains: F1 gets only the `azurewebsites.net` subdomain, which includes a wildcard TLS certificate; B1 supports custom domains and managed certificates.
  - Always On: available on Basic, not on Free. SLA: 99.95% on Basic, none on Free.
- **What happens when an F1 app exceeds its CPU or bandwidth quota:** "the app is stopped until the quota resets. During this time, all incoming requests result in an HTTP 403 error." The daily quotas reset at midnight UTC. Free and Shared tiers "are intended only for development and testing purposes." [Quotas and metrics](https://learn.microsoft.com/en-us/azure/app-service/web-sites-monitor)
- **Idle unload:** with Always On off (the only option on F1), "the app is unloaded after 20 minutes without any incoming requests ... can cause high latency for new requests because of its warm-up time." [Configure common settings](https://learn.microsoft.com/en-us/azure/app-service/configure-common)
- **.NET 10:** the Linux stack `DOTNETCORE:10.0` (LTS) is offered. [ASP.NET quickstart](https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore). There's a reported Azure DevOps task dropdown bug ([azure-pipelines-tasks#21481](https://github.com/microsoft/azure-pipelines-tasks/issues/21481)). It doesn't affect GitHub Actions, where you set the stack when you create the app.
- **GitHub Actions:** use `azure/login` (OIDC federated credential) followed by `azure/webapps-deploy` with a zip of `dotnet publish` output that includes the SPA build in `wwwroot`. This works on every tier. Deployment slots aren't available on F1 or B1, and a small app doesn't need them.

### Azure Static Web Apps

- Free plan: managed Azure Functions APIs only. "Bring your own APIs is only available in the Azure Static Web Apps Standard plan." That includes linking App Service or Container Apps. [APIs overview](https://learn.microsoft.com/en-us/azure/static-web-apps/apis-overview), [Plans](https://learn.microsoft.com/en-us/azure/static-web-apps/plans)
- A linked backend is reached through the SWA `/api` route "without requiring custom CORS rules". That makes it the same origin, so the cookie would work. Constraints: one backend, `/api` prefix only, "maximum duration of each API request 45 seconds", HTTP only (no WebSockets). (APIs overview)
- The Standard plan price wasn't shown on the [pricing page](https://azure.microsoft.com/en-us/pricing/details/app-service/static/) when it was fetched; the page displayed a placeholder. Either way, it adds a fee on top of the API host and gives nothing that serving the SPA from ASP.NET Core doesn't already give.
- **Cookie implication if you use SWA Free with a separate API:** the [Public Suffix List](https://publicsuffix.org/list/public_suffix_list.dat) contains `azurewebsites.net`, `azurestaticapps.net` and regional `*.azurestaticapps.net` entries. So `foo.azurestaticapps.net` and `bar.azurewebsites.net` are different sites. Even two separate `*.azurewebsites.net` apps are cross-site to each other. The auth cookie would need `SameSite=None`, and it would be a third-party cookie, which browsers increasingly block. Serving the SPA and API from one origin avoids this.

### Azure Container Apps (alternative API host)

- Consumption plan free grant, "during each calendar month, per subscription": 180,000 vCPU-seconds, 360,000 GiB-seconds and 2 million HTTP requests. "When a revision is scaled to zero replicas, no resource consumption charges are incurred." Minimum replicas ≥ 1 are billed at the lower idle rate. [Billing](https://learn.microsoft.com/en-us/azure/container-apps/billing)
- Retail rates (eastus): active vCPU $0.000024/s; idle vCPU $0.000003/s; memory $0.000003/GiB-s.
  - With scale to zero, the demo costs about $0.
  - Keeping one 0.25 vCPU / 0.5 GiB replica warm all the time costs roughly $4/month after the grant (my estimate).
- It can serve the SPA from the same container, so same origin. Compared with F1 it adds a Dockerfile, a registry and a Container Apps environment, and it doesn't remove the DB resume delay. It's a reasonable fallback if F1's 403-on-quota behaviour ever becomes a problem and you don't want to pay for B1.

### Self-hosting SQL Server

- SQL Server on Linux needs at least 2 GB memory, 2 cores and 6 GB disk. NFS storage is supported only at version 4.2 or later. [SQL Server on Linux setup](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-setup)
- That rules out F1 and B1, and it means an always-on host that costs well above $0. This option isn't worth it while the Azure SQL free tier exists.

## Caveats for the recommended setup

1. **The first visit after idle is slow.** The app warm-up (F1 unload after 20 minutes) and the DB resume (about 1 minute, with a 40613 error on the first connection) stack up.
   - Enable EF Core `EnableRetryOnFailure` with enough retry time, about 60–90 seconds total.
   - Show a "waking up the demo..." state in the SPA.
2. **Don't keep the DB awake.**
   - No uptime monitor or health check that queries the DB. A ping to a static endpoint is fine for the app but pointless on F1, where the app still unloads.
   - Close SSMS and VS Code connections when you're done.
   - Add the free Azure Monitor alert on "Free amount remaining" < 10,000 vCore-s.
3. **F1 quotas.** 60 CPU-minutes per day and 165 MB per day of outbound traffic, which counts the SPA bundle. If either is exceeded, the app returns 403 until midnight UTC. A demo should stay well inside these, but keep the bundle small and compressed.
4. **No SLA and no custom domain on F1.** The demo URL is `https://<app>.azurewebsites.net`. A custom domain requires B1.
5. **The subscription must stay active.** The DB offer lasts "for the lifetime of your subscription". The Azure free-account page says trial users "must move to pay as you go within 30 days" to keep receiving free services ([free services](https://azure.microsoft.com/en-us/pricing/free-services)). Plan on a pay-as-you-go subscription with a budget alert at $1.
6. **Pick AutoPause, not BillOverUsage.** The choice is irreversible once you switch to billing.

## Open questions

- Whether the F1 cold start of a .NET 10 app plus EF Core migrations at startup fits the CPU-short quota (3 minutes per 5 minutes) wasn't measured. Verify on the first deploy, and avoid running migrations on startup.
- The SWA Standard price couldn't be read from the pricing page. It doesn't matter for the recommendation.

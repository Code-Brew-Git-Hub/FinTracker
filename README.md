# FinTracker

**[Download v2.0.0](https://github.com/Code-Brew-Git-Hub/FinTracker/releases/tag/v2.0.0)** · [Русский](README.ru.md) · [Release history](https://github.com/Code-Brew-Git-Hub/FinTracker/releases)

Import a bank statement, organize transactions with categories and tags, and compare spending across time periods. FinTracker runs locally and stores your records in PostgreSQL.

Code&Brew built FinTracker for SKB Kontur as part of the Project Practicum at Ural Federal University. The team continued the project during a summer internship, adding account registration and sign-in to the API.

![FinTracker home page](docs/home.png)

## Run on Windows

1. Start Docker Desktop on Windows.
2. Download the [v2.0.0 ZIP](https://github.com/Code-Brew-Git-Hub/FinTracker/archive/refs/tags/v2.0.0.zip) and extract it.
3. Run **start.bat** and open [localhost:8080](http://localhost:8080). Use **stop.bat** to shut down the app.

4. Open the profile icon, select **Зарегистрироваться**, create an account and sign in. The interface is in Russian. Try a sample statement first.

> Use a separate directory for v2. First launch creates a local JWT key and a new PostgreSQL volume. Keep your 1.x database and .env file. There is no automatic data migration.

## Project history

| Stage | What changed |
| --- | --- |
| [v1.0.0](https://github.com/Code-Brew-Git-Hub/FinTracker/releases/tag/v1.0.0) | Project Practicum release for tracking and analyzing personal expenses. |
| [v1.1.0](https://github.com/Code-Brew-Git-Hub/FinTracker/releases/tag/v1.1.0) | Updated the backend and added service tests. |
| v2.0.0 | Summer internship. Added registration, sign-in, sign-out and authenticated access to transactions. |

## Explore the code

- [ASP.NET Core backend](FinTracker.Backend) — transaction processing, statement import and analytics.
- [Web client](FinTracker.Frontend) — HTML, CSS and JavaScript.
- [Docker Compose](docker) — application services and PostgreSQL.
- [Requirements and analysis](docs/analitics) — project documents in Russian.

## Team

| Contributor | Role |
| --- | --- |
| [Dmitry Maksim](https://github.com/trydov1k) | Team lead, backend developer |
| [Dmitry Aksenov](https://github.com/MATFIX-coder) | UI/UX designer |
| [Alexey Eremin](https://github.com/Alexey-Eremin-lalala) | DevSecOps engineer |
| [Alexander Zolotukhin](https://github.com/Alexandr2807) | Systems analyst |
| [@Omnifisans](https://github.com/Omnifisans) | Frontend developer |
| [@RefGnom](https://github.com/RefGnom) | Project mentor |

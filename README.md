# WildWatch

WildWatch is a community repository for recording wildlife observations in the field. Observers can browse a catalogue of species, log sightings (with location, notes and photos), and earn badges for their contributions.

The solution is built with **.NET 10** and **.NET Aspire**, and is made up of:

| Project | Description |
| --- | --- |
| `WildWatch.AppHost` | Aspire orchestration host. Provisions SQL Server and wires the services together. |
| `WildWatch.ApiService` | Minimal API backed by Entity Framework Core (SQL Server). Owns the domain model and data access. |
| `WildWatch.Web` | Blazor (interactive server) front end that talks to the API. |
| `WildWatch.ServiceDefaults` | Shared Aspire service defaults (telemetry, health checks, resilience). |
| `WildWatch.Tests` | Aspire integration test project. |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A container runtime for the SQL Server dependency ([Docker Desktop](https://www.docker.com/products/docker-desktop/) is recommended)

## Running the app

From the solution root:

```bash
dotnet run --project WildWatch.AppHost
```

The Aspire dashboard will open in your browser. From there you can launch the **webfrontend** endpoint to use the app. On first start the API creates the database schema and seeds the species catalogue and the badge definitions, so give the `apiservice` resource a few moments to become healthy.

## Domain overview

- **Species** – a seeded catalogue (name, scientific name, category, conservation status).
- **Sighting** – an observation of a species by a named observer, at a location and date, with optional notes and photos.
- **Photo** – an image attached to a sighting.
- **Badge / AwardedBadge** – achievements that observers can earn.

---

# Assessment tasks

Please work through the tasks below. Commit as you go and be ready to talk through your reasoning. You are welcome to use whatever tools and documentation you would normally use in your day-to-day work.

## Task 1 – Debug and fix

Observers have reported a problem:

> "After I log a new sighting and get the 'Sighting saved' confirmation, my sighting doesn't show up in the **Sightings** list or in the recent-activity count on the home page. If I come back much later it sometimes appears."

Reproduce the issue, identify the root cause, and fix it. Be prepared to explain what was happening and why your fix resolves it.

## Task 2 – Code review

Imagine this solution has been opened as a pull request. Review the code — the API in particular — and note the issues you would raise. Consider correctness, security, performance, and maintainability. Prioritise your findings, and if time allows, fix the ones you consider most important.

## Task 3 – Extend: Badges

The app has the beginnings of a **Badges** feature:

- Badge definitions are seeded in the database.
- There is a **Badges** page in the front end where you can enter an observer's name and view their badges.
- There is an API endpoint that returns an observer's badges.

However, **no badges are ever awarded** — every observer sees them all as locked.

Implement the awarding logic so that observers earn badges as they contribute. The seeded badges and their thresholds are:

| Badge | Earned when the observer has… |
| --- | --- |
| First Steps | logged their first sighting |
| Explorer | observed 5 different species |
| Prolific Observer | logged 25 sightings |
| Field Photographer | attached 10 photos across their sightings |

A badge, once earned, should stay earned (it should not be awarded twice), and earned badges should show as unlocked on the Badges page with the date they were awarded. Wire the evaluation in so that badges are granted at the appropriate point in the workflow.

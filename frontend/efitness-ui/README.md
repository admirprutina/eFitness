# EFitness Frontend (Angular)

Ovo je frontend dio **EFitness** aplikacije rađen u Angularu (standalone components + application config).  
Frontend je povezan sa .NET API-jem i koristi konfiguracijske fajlove (`environment.ts`) – **nema hardkodiranih URL-ova u kodu**, u skladu s projektnim uputama.

---

## 1. Tehnologije

- Angular (standalone components, `app.config.ts`)
- TypeScript
- Angular Router
- HttpClient (preko `provideHttpClient`)
- Vite dev server (default za nove Angular projekte)

---

## 2. Struktura projekta (osnovno)

Najvažniji dijelovi `src/` foldera:

```text
src/
  app/
    app.config.ts       # Globalna konfiguracija aplikacije (router + HttpClient)
    app.routes.ts       # Definicija ruta
    app.component.*     # Root komponenta (sadrži <router-outlet>)

    layout/
      main-layout/      # Shell layout: header, sidebar, content area

    features/
      home/             # Početna stranica (HomeComponent)

    core/
      services/
        api.service.ts  # Centralni servis za HTTP pozive
        auth.service.ts # Skeleton za autentifikaciju

  environments/
    environment.ts              # Default (development) konfiguracija
    environment.development.ts  # Development profil (isti API URL za sada)

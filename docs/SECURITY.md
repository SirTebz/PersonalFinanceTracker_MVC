# Security

Financial pages require ASP.NET Core Identity authentication. Controllers derive user IDs from the authenticated claim and now verify category ownership/type before persisting income or expense records. State-changing actions use antiforgery validation. Cookies are HTTP-only, HTTPS-only and SameSite Lax.

Keep connection strings out of source control; use user secrets locally and deployment secret settings in production. Enable a strict CSP only after replacing or integrity-pinning the current CDN assets. The current password minimum (six characters) should be strengthened before a public release. The health endpoint exposes no diagnostic data.

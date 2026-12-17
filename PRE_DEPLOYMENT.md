# Kocky Hockey catalog release

This is a catalog with a locally saved cart. Ordering is disabled. The two legal routes are incomplete drafts. Do not launch publicly until the business and legal content has been verified and the runtime support issue has been resolved.

## Combined host

Build and publish into a fresh output directory outside the solution. Use only the Web output for IIS.

```powershell
dotnet build TechTrack.sln -c Release
dotnet publish TechTrack.Web -c Release -o ../publish-web
```

Check that web.config starts TechTrack.Web.dll and that only the Web copies of appsettings.json and appsettings.Production.json are present. Do not reuse stale files from older publications. The API project continues to use its local settings during standalone development.

## Production environment

Configure the following process environment variables for the Web application in the hosting control panel or the provider's protected environment configuration. Restart the application after changing them. ASP.NET Core maps double underscores to nested configuration keys.

- Set ASPNETCORE_ENVIRONMENT to Production. Remove conflicting DOTNET_ENVIRONMENT overrides.
- Set ConnectionStrings__DefaultConnection to the full provider-issued SQL Server connection string. The Web host reads ConnectionStrings:DefaultConnection through GetConnectionString. Use a least-privilege account with product read access and certificate-validated encryption. Keep the value out of Git, build output, screenshots and logs. Verify database and schema availability separately. No migration is part of these steps.
- ApiSettings__BaseUrl defaults in production to https://kocky-hockey.runasp.net/ . Override with the actual host's HTTPS root including the trailing slash for other environments. Verify server-side access to the host's own /api/products endpoint. Test catalog loading with the real database in an approved environment.
- Check IIS runtime availability, HTTPS, WebSockets, key persistence, pool recycling and concurrent Blazor sessions within 256 MB. This branch retains .NET 9, which reached end of support on 10 November 2026. Plan a supported runtime upgrade separately.

## Public business details

Set verified values only. These values may be rendered publicly. The contact model loads at startup. Missing optional fields are hidden.

| Variable | Content to confirm |
| --- | --- |
| Contact__Owner | Public name of the proprietor |
| Contact__ContactPerson | Public customer contact name |
| Contact__Phone | International number with optional spaces |
| Contact__Email | Monitored business email |
| Contact__Street | Street and house number for directions |
| Contact__PostalCode | Postal code |
| Contact__City | City, defaulting to Mühldorf am Inn |
| Contact__OpeningHours | Verified hours, optionally multiline |

Confirm permission to publish personal contact details. Review the external Google Maps destination with the complete address. Replace or hide the homepage gallery placeholders and check image rights, catalog prices, product images, availability and training policies before launch.

## Legal review before publication

The configuration does not generate legal notices. Replace the marked drafts and review their contents with a qualified advisor. Remove the draft labels and noindex directives only after approval.

- /impressum — confirm applicable DDG requirements, full legal name and form, representatives, serviceable address, electronic and direct contact details, registration authority and number, VAT or business identifiers, supervisory or professional disclosures, editorial responsibility and applicable consumer dispute disclosures.
- /datenschutz — identify the controller and privacy contact or DPO where applicable. Document purposes, lawful bases, data categories, hosting and log retention, Blazor sessions, cookies, antiforgery, cart localStorage, phone and email enquiries, external directions, recipients, processors, international transfers and safeguards, deletion periods, rights and complaint authority. Verify the hosting processing agreement and actual infrastructure. Assess storage necessity and consent obligations under TDDDG and GDPR before adding any optional tracking.

## Regression checks

Check /, /training, /kontakt, /products, /cart, /impressum and /datenschutz. Verify one product request per fresh page load, cart quantity changes and restoration after reload, recovery from malformed techTrackCart storage, and the customer enquiry link. Check that /checkout, /orderconfirmation and /orderfailure return 404. Keep customer and order controllers disabled and product writes inaccessible. Use an isolated test host for method checks.

# Vehicle Tracker — UI design

Live design canvas (view, click through with Play, edit):
https://claude.ai/artifact/SLZosrhuR1UT6nw1bTkQqy

These files are the design source for each screen. They are a reference for building the Angular components, not standalone web pages.

| File | Screen |
|------|--------|
| Login.dc.html | Sign in with Google |
| Main.dc.html | Garage (home) |
| VehicleDetail.dc.html | Vehicle detail with tabs: Overview, Service, Fuel, Documents, Expenses, Reminders |
| AddVehicle.dc.html | Add / edit vehicle form |
| Reminders.dc.html | All reminders with filters |
| Phone*.dc.html | The same screens shown at 390 px (mobile) |
| canvas.json | Canvas layout |

## Design tokens
- Fonts: Space Grotesk (headings), Inter (body)
- Sidebar / dark: #0F172A, #1E293B
- Background: #F4F5F7 · Cards: #FFFFFF, border #E2E8F0
- Text: #0F172A, secondary #475569, muted #64748B
- Primary (buttons, links): #1D4ED8
- Due soon: bg #FFEDD5 / text #9A3412 · Expired: bg #FEE2E2 / text #991B1B · Valid: bg #DCFCE7 / text #166534
- Radius: 8px controls, 12px cards · Min touch target 44px

## Responsive rule
Below 760 px wide: hide the sidebar, show a top bar and a bottom tab bar (Garage, Reminders, Add vehicle), stack everything to one column, and let tabs and tables scroll sideways.

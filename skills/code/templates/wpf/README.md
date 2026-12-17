# WPF starter — a complete, running desktop product shell

Self-contained: builds on any Windows machine with the .NET 10 SDK alone. No sibling
repository, no network call at build time beyond NuGet.

## What runs out of the box

| Area | What you get | Rule |
|---|---|---|
| Shell | Full-height sidebar with groups and one hue per group, collapses to icons (auto below 1100 px), top bar with menu, language and theme, status bar | [DS-4] |
| Themes | Dark and light from one token set (Spectrum), high contrast respected, **instant switch** without restart | [DS-1] [DS-7] |
| Languages | Arabic and English, RTL/LTR flips with the language file, first run follows Windows | [DS-12] |
| Dialogs | In-window only: side sheet for forms, centered card for confirm/About — no popup windows | [DS-17] |
| List screen | Header with Excel · PDF · Print + primary action, search, table, empty state, row actions | [W7] |
| Forms | Required marks, in-place validation under the field, focus on the first error, full-width notes | [DS-5] [DS-16] #7 |
| Tables | Header follows its cells: text at the reading start, numbers/dates/amounts/codes centered, widths from content; **icon + label cells keep their icons on one vertical line** | [DS-12] #5–6 |
| Printing | One QuestPDF layout for PDF, preview and printer: logo, letterhead with content offsets, paper size, orientation, margins, footer text, page X of Y | [PRT-1] [PRT-2] |
| Backup | Manual and automatic (daily / weekly), keep N, own folder | [PRD-3] |
| Product layer | About card (developer first), single instance per data folder, daily log, settings with safe save, demo data on first run | [PRD-1] [PRD-4] |
| Release | `tools\publish.ps1` (self-contained folder, ReadyToRun) and an Inno Setup installer | [PKG] |
| Verification | `STARTERAPP_SNAPSHOT` renders every page, tab and dialog to PNG + the page table to PDF, then exits | [DS-13] |

## Start a product

```powershell
.\tools\new-product.ps1 -Name Expenses -Destination $env:USERPROFILE\Projects
cd $env:USERPROFILE\Projects\Expenses
dotnet build Expenses.slnx
```

Then, in this order:
1. `src\<Name>\Lang\ar.xaml` + `en.xaml`: `L_AppName`, `L_AppShortName`, `L_DeveloperName`, `L_About_Licence`.
2. `src\<Name>\AppInfo.cs`: `SupportEmail`.
3. `src\<Name>\Assets\Brand.xaml` and `App.ico`: the product mark.
4. `deployment\installer\<Name>.iss`: `AppName`, `CompanyRoot`.
5. Replace `Items` with the product's screens: copy `Views\Pages\ItemsPage.*` and
   `Views\Dialogs\ItemDialog.*` per entity, add the section to `MainWindow.Pages` and a nav item.
6. Replace `Services\ItemStore.cs` (JSON placeholder) with the product's database layer,
   keeping the same methods so pages do not change.
7. Licensing, login and database setup go in `App.OnStartup` step ④, in that order.

## Verify before delivery

```powershell
$env:EXPENSES_DATA_DIR = "$env:TEMP\expenses-check"     # a copy, never the real data
$env:EXPENSES_SNAPSHOT = "$env:TEMP\expenses-shots"
dotnet run --project src\Expenses
```

Run it four times — Arabic/English × dark/light — by writing `settings.json`
(`"Language": 1` Arabic, `2` English) and `theme.txt` (`dark` / `light`) into the data folder
first. Open every PNG and PDF before saying it works.

## Layout

```
<Name>.slnx
Directory.Build.props        imports build\Common.props
build\                       Common.props, Publish.props, Installer.common.iss
src\Spectrum.Ui\               the theme library (Spectrum tokens, controls, icons)
src\<Name>\                  the product
  App.xaml(.cs)              startup order, instant theme switch
  Views\MainWindow           shell and navigation
  Views\Pages                Dashboard, Items (list sample), Settings
  Views\Dialogs              DialogBase + SheetHost (in-window), Confirm, Alert, About, ItemDialog
  Views\Controls             ListPage, PageHeader, PasswordField
  Services                   Settings, Backup, Log, single instance, theme, ItemStore
  Services\Printing          PrintSettings, ReportDocument, ReportPrinter
  Helpers                    Loc, export, table layout, toasts, snapshot
  Lang\ar.xaml en.xaml       every string, both languages
deployment\installer\        <Name>.iss
tools\                       new-product.ps1, publish.ps1, capture-window.ps1
```

Fonts: Cairo (SIL Open Font License) and Font Awesome Free solid (SIL OFL), embedded.

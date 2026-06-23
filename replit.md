# Teller Terminal (.NET Console)

A modernized .NET (C#) console version of a legacy COBOL mainframe teller
application, reproducing the original screens, field layout, and function-key
navigation so existing tellers face a near-zero learning curve.

## Run & Operate

- `dotnet run --project teller` — run the teller console app (interactive; use in the Shell)
- `dotnet build teller` — build the console app
- Requires the .NET 8 SDK (installed as a Replit module)

> The teller app is interactive and reads keyboard function keys, so run it in the
> Shell — it is not a background service/workflow.

### Note on the pnpm workspace
This repo was bootstrapped as a pnpm monorepo (api-server, mockup-sandbox, shared
libs). Those packages are unused by the teller app and can be ignored for this
project. The teller application lives entirely under `teller/`.

## Stack

- .NET 8 / C# console application (`teller/`)
- ANSI 256-colour terminal rendering, real keyboard function keys
- In-memory data only — no database, no persistence

## Where things live

- `teller/Program.cs` — entry point
- `teller/App.cs` — navigation/state machine + all screen rendering (Screen 100 & 850)
- `teller/Ui.cs` — terminal rendering helpers (header, sections, fields, softkey bar, colours)
- `teller/Input.cs` — keyboard input (function keys, field editing) with a redirected-input fallback for scripted testing
- `teller/Bank.cs` — in-memory accounts, lookup, and transfer logic
- `teller/Models.cs` — Account, Holder, TransferDraft, SoftKey

## Product

Two teller flows are implemented (from the reference screenshots):

1. **Screen 100 (M100HI) — Transaction Selection / KEY A/C NO (F1)**: account
   lookup by number, then a full account-details view (balances, mandate, address,
   account-holder table).
2. **Screen 850 (M850HI) — TRANSFER MONEY (F3)**: pre-filled "Transfer From" and
   available balance, with validated entry of amount, destination account, target
   selector, account type, and the name to print. A successful transfer debits the
   source account balance for the current session.

Other Screen 100 softkeys (Cheque WDL, Cash WDL, Standing Order, etc.) are shown
but report "not part of this demo" — intentionally out of scope.

## Architecture decisions

- **Function keys map to real F-keys** (F1 = KEY A/C NO, F3 = TRANSFR MONEY, F10 =
  EXIT), matching teller muscle memory. Number keys (1–9, 0 = 10) and Esc also work
  as fallbacks for terminals that don't forward function keys.
- **Modern-clean styling** rather than the retro full-blue terminal, while keeping
  the same screen identifiers and field layout (user preference).
- **Input has a redirected-input mode**: when stdin is piped, it reads line-based
  commands (`F1`, account numbers, `ESC`) so the full flow can be smoke-tested
  without a TTY.
- **InvariantGlobalization** is enabled; currency is formatted manually as
  `£#,##0.00` to avoid ICU dependencies on NixOS.

## Demo data

- `9999/9999999999` — Bonus 60, holders Bob & Sarah Smith, balance £6,427.29
- `0202/284953457` — Current, holder J Gilly, balance £3,476.89

## Gotchas

- Run interactively in the Shell; piping input uses the line-based fallback.
- Balances reset on restart (in-memory only).

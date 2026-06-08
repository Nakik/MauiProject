# Cash Tracker MAUI App

## What this app does

Cash Tracker is a native Android MAUI app for recording and analyzing personal spending.

The app now includes:

- A `Dashboard` tab with totals for today, week, month, year, and the current filtered view.
- Category filters that can be combined together.
- Quick-add buttons for common spending actions.
- A monthly budget progress box.
- Local weather based on device location.
- A `Reports` tab with statistics, category ranking, and 6-month history.
- An `Add` tab for full expense entry with merchant, notes, payment method, date, and time.
- A `Manage` page for editing or deleting an existing expense.
- A `Settings` tab for budget, currency, JSON backup/restore, and Firebase sync.

## Project location

`D:\IOSWhatSapp\SeriesFinder\Maui\CashTrackerMaui`

## App structure

- `AppShell` builds the navigation tabs.
- `DashboardPage` shows summary, filters, chart, insights, and recent items.
- `AddExpensePage` saves new expenses.
- `ReportsPage` shows analytics.
- `SettingsPage` handles preferences, backups, and cloud sync.
- `ManageExpensePage` edits a specific expense.

## Run in Visual Studio

1. Open `D:\IOSWhatSapp\SeriesFinder\Maui\SeriesFinder.sln`.
2. Set `CashTrackerMaui` as the startup project.
3. Select an Android emulator or Android device.
4. Press `F5`.

## Run from terminal

From the project folder:

```powershell
dotnet build -f net9.0-android
dotnet build -t:Run -f net9.0-android
```

## How to use the app

1. Open the `Add` tab.
2. Enter the amount.
3. Choose category and payment method.
4. Optionally add merchant, notes, date, and time.
5. Tap `Save expense`.
6. Open `Dashboard` to see totals, budget progress, insights, weather, and recent expenses.
7. Tap `Manage` on a recent expense to edit or delete it.
8. Open `Reports` to view category totals and monthly history.
9. Open `Settings` to set budget, change currency, export a backup, import a backup, or sync with Firebase.

## Firebase setup

1. Create a Firebase Realtime Database project.
2. Copy the database URL, for example `https://your-project-default-rtdb.firebaseio.com`.
3. Open the app `Settings` tab.
4. Paste the database URL.
5. Add an auth token if your database rules require it.
6. Choose a user path such as `my-phone`.
7. Tap `Save setup`.
8. Tap `Upload` to send local expenses to Firebase.
9. Tap `Download from Firebase` to replace local expenses with cloud data.

The Firebase path used by the app is:

```text
expenses/{userPath}.json
```

## Data storage

- Local expenses are saved as `expenses.json` in the app data folder.
- Backups are exported as JSON files.
- Budget and currency are saved in local app preferences.

## Weather feature

The dashboard requests location permission. If location is unavailable, the app still handles the error safely and shows a fallback message instead of crashing.

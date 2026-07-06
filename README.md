# Expense Manager

Windows desktop app for tracking income and expenses (MAUI 10).

## Run

1. Open `ExpenseManager.sln` in Visual Studio 2022 (17.8+)
2. Set `ExpenseManager` as startup project
3. Select **Windows Machine** and press F5

NuGet packages restore automatically on first build.

DB path: `%USERPROFILE%\Documents\expensemanager.db`

## Key Features

- Register/login with BCrypt-hashed passwords
- Add/edit/delete income and expense transactions
- Categories (default + custom)
- Filters by category, type, year, month
- Balance overview and charts
- Import/export transactions (JSON)
- Profile management (email, password, phone)

## Pages

- Login
- Home (balance + last 10 transactions)
- Transactions (filters)
- Transaction Detail (create/edit)
- Categories + Category Detail
- Charts (expense breakdown, monthly income vs expense, balance trend)
- Profile (account settings, delete account)

## Tech Stack

- .NET MAUI 10 (Windows)
- CommunityToolkit.Mvvm
- SQLite (`sqlite-net-pcl`)
- BCrypt.Net-Next
- Microcharts.Maui

## Validation Rules

- Email: standard format
- Password: minimum 8 characters
- Phone: optional, format `+XXX XXX XXX XXX`

## Project Structure

```
ExpenseManager/
├── App.xaml / AppShell.xaml
├── MauiProgram.cs
├── Models/
│   ├── User.cs
│   ├── Transaction.cs
│   ├── Category.cs
│   └── TransactionType.cs
├── ViewModels/
│   ├── LoginViewModel.cs
│   ├── MainViewModel.cs
│   ├── TransactionsViewModel.cs
│   ├── TransactionDetailViewModel.cs
│   ├── CategoriesViewModel.cs
│   ├── CategoryDetailViewModel.cs
│   ├── ChartsViewModel.cs
│   └── ProfileViewModel.cs
├── Views/
│   ├── LoginPage.xaml (+ .cs)
│   ├── MainPage.xaml (+ .cs)
│   ├── TransactionsPage.xaml (+ .cs)
│   ├── TransactionDetailPage.xaml (+ .cs)
│   ├── CategoriesPage.xaml (+ .cs)
│   ├── CategoryDetailPage.xaml (+ .cs)
│   ├── ChartsPage.xaml (+ .cs)
│   └── ProfilePage.xaml (+ .cs)
├── Services/
│   ├── AuthService.cs / IAuthService.cs
│   ├── UserService.cs / IUserService.cs
│   ├── TransactionService.cs / ITransactionService.cs
│   ├── CategoryService.cs / ICategoryService.cs
│   ├── SessionService.cs / ISessionService.cs
│   ├── TransactionFilterService.cs / ITransactionFilterService.cs
│   ├── ImportExportService.cs / IImportExportService.cs
│   ├── JsonFileService.cs / IJsonFileService.cs
│   ├── UiDialogService.cs / IUiDialogService.cs
│   ├── TransactionDto.cs
│   └── FilterParams.cs
├── Database/
│   ├── DatabaseContext.cs
│   ├── IDatabaseInitializer.cs
│   └── Repositories/
│       ├── UserRepository.cs / IUserRepository.cs
│       ├── TransactionRepository.cs / ITransactionRepository.cs
│       └── CategoryRepository.cs / ICategoryRepository.cs
├── Helpers/
│   ├── BusyScope.cs
│   ├── ValidationHelper.cs
│   ├── ObservableCollectionExtensions.cs
│   ├── PhoneFormattingBehavior.cs
│   └── TransactionTypeToColorConverter.cs
└── Resources/
    ├── Styles/
    ├── Fonts/
    ├── Images/
    └── Splash/
```

## Seeded Data

- Admin account (`admin@admin.com` / `admin`)
- Demo account (`demo@demo.com` / `demo1234`, phone `+420 777 123 456`)
- 7 default categories
- Sample transactions for admin (few items) and demo (multiple months of history)

## Usage of AI

- Gemini — discussion of my solution ideas and options (e.g., UI libraries). I used it mainly as a faster Google search. It helped with opinions on UI since I am not fully experienced in that area yet.
- GHCP — boilerplate code and simple tasks, basically a Gemini-like assistant in the editor.
- Claude Code — ~90% Claude Sonnet 4.6; primary tool for writing this project, generating code and structure, keeping patterns, and code reviews.

## Author

Tomas Odehnal

using System.Globalization;
using WorkflowLabApp.Domain;
using WorkflowLabApp.Exceptions;
using WorkflowLabApp.Repositories;
using WorkflowLabApp.Services;
using WorkflowLabApp.Storage;

namespace WorkflowLabApp;

internal static class Program
{
    private const string DataPath = "wallet-data.json";
    private const string JournalPath = "wallet-journal.log";

    private static void Main()
    {
        var repository = new InMemoryRepository<Transaction>();
        var wallet = new WalletService(repository);

        try
        {
            using var storage = new JsonWalletStorage(DataPath);
            var saved = storage.Load();
            foreach (var transaction in saved.Transactions) repository.Add(transaction);
            foreach (var limit in saved.Limits) wallet.SetLimit(limit);

            using var journal = new WalletJournal(JournalPath);
            wallet.ExpenseLimitExceeded += (_, e) =>
                Console.WriteLine($"ВНИМАНИЕ: лимит {e.Limit} по категории {e.Category} превышен. Расходы: {e.ActualAmount}.");

            RunMenu(wallet, storage, journal);
        }
        catch (WalletException ex) { Console.WriteLine($"Ошибка кошелька: {ex.Message}"); }
        catch (IOException ex) { Console.WriteLine($"Ошибка файла: {ex.Message}"); }
        catch (UnauthorizedAccessException ex) { Console.WriteLine($"Нет доступа к файлу: {ex.Message}"); }
        catch (InvalidDataException ex) { Console.WriteLine($"Ошибка данных: {ex.Message}"); }
    }

    private static void RunMenu(WalletService wallet, JsonWalletStorage storage, WalletJournal journal)
    {
        while (true)
        {
            Console.WriteLine("\n=== КОШЕЛЁК ===");
            Console.WriteLine("1. Добавить доход/расход");
            Console.WriteLine("2. История операций");
            Console.WriteLine("3. Отчёт за период");
            Console.WriteLine("4. Установить лимит");
            Console.WriteLine("5. Сохранить");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");
            var choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1": AddTransaction(wallet, journal); break;
                    case "2": ShowHistory(wallet); break;
                    case "3": ShowReport(wallet); break;
                    case "4": SetLimit(wallet, journal); break;
                    case "5": Save(wallet, storage); Console.WriteLine("Данные сохранены."); break;
                    case "0": Save(wallet, storage); Console.WriteLine("До свидания!"); return;
                    default: Console.WriteLine("Неизвестная команда. Повторите ввод."); break;
                }
            }
            catch (WalletException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
            catch (IOException ex) { Console.WriteLine($"Не удалось выполнить операцию с файлом: {ex.Message}"); }
        }
    }

    private static void AddTransaction(WalletService wallet, WalletJournal journal)
    {
        var type = ReadChoice("Тип: 1 — доход, 2 — расход: ") == "1" ? TransactionType.Income : TransactionType.Expense;
        var amount = ReadDecimal("Сумма: ");
        var currency = ReadText("Валюта (например, RUB): ");
        var category = ReadEnum<Category>("Категория (Food, Transport, Housing, Entertainment, Health, Salary, Other): ");
        Console.Write("Дата (ГГГГ-ММ-ДД, пусто — сегодня): ");
        var dateText = Console.ReadLine() ?? string.Empty;
        var date = string.IsNullOrWhiteSpace(dateText) ? DateTime.Today : ReadDateValue(dateText);
        var description = ReadText("Описание: ");
        var transaction = wallet.AddTransaction(amount, currency, type, category, date, description);
        journal.Write($"Добавлена операция {transaction.Id}: {type} {transaction.Money} ({category})");
        Console.WriteLine("Операция добавлена.");
    }

    private static void ShowHistory(WalletService wallet)
    {
        var items = wallet.GetAll().OrderByDescending(t => t.Date).ToArray();
        if (items.Length == 0) { Console.WriteLine("Операций пока нет."); return; }
        foreach (var t in items)
            Console.WriteLine($"{t.Date:yyyy-MM-dd} | {t.Type,-7} | {t.Money,-18} | {t.Category,-14} | {t.Description}");
    }

    private static void ShowReport(WalletService wallet)
    {
        var from = ReadDate("Начало периода (ГГГГ-ММ-ДД): ");
        var to = ReadDate("Конец периода (ГГГГ-ММ-ДД): ");
        if (from > to) { Console.WriteLine("Начало периода не может быть позже окончания."); return; }
        var report = new ReportService(wallet.GetAll());
        foreach (var summary in report.GetSummary(from, to))
            Console.WriteLine($"{summary.Currency}: доходы {summary.Income:N2}, расходы {summary.Expenses:N2}, остаток {summary.Balance:N2}");
        foreach (var group in report.GroupByCategory(from, to, ReadText("Валюта для группировки расходов: ")))
            Console.WriteLine($"{group.Category}: {group.Amount:N2} {group.Currency}");
    }

    private static void SetLimit(WalletService wallet, WalletJournal journal)
    {
        var category = ReadEnum<Category>("Категория: ");
        var currency = ReadText("Валюта: ");
        var amount = ReadDecimal("Лимит: ");
        wallet.SetLimit(new ExpenseLimit(category, currency, amount));
        journal.Write($"Установлен лимит {amount} {currency} для {category}");
        Console.WriteLine("Лимит сохранён.");
    }

    private static void Save(WalletService wallet, JsonWalletStorage storage) =>
        storage.Save(wallet.GetAll(), wallet.GetLimits());

    private static string ReadText(string prompt)
    {
        while (true) { Console.Write(prompt); var value = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(value)) return value.Trim(); Console.WriteLine("Поле не должно быть пустым."); }
    }
    private static string ReadChoice(string prompt)
    {
        while (true) { Console.Write(prompt); var value = Console.ReadLine(); if (value is "1" or "2") return value; Console.WriteLine("Введите 1 или 2."); }
    }
    private static decimal ReadDecimal(string prompt)
    {
        while (true) { Console.Write(prompt); if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value > 0) return value; Console.WriteLine("Введите положительное число, например 1250.50."); }
    }
    private static DateTime ReadDateValue(string value)
    {
        while (true)
        {
            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;
            Console.Write("Неверная дата. Повторите ввод (ГГГГ-ММ-ДД): ");
            value = Console.ReadLine() ?? string.Empty;
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true) { Console.Write(prompt); if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)) return value; Console.WriteLine("Дата должна быть в формате ГГГГ-ММ-ДД."); }
    }
    private static T ReadEnum<T>(string prompt) where T : struct, Enum
    {
        while (true) { Console.Write(prompt); if (Enum.TryParse<T>(Console.ReadLine(), true, out var value) && Enum.IsDefined(value)) return value; Console.WriteLine("Неизвестное значение."); }
    }
}

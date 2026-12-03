# Кошелёк — приложение для учёта личных финансов

**Автор:** Морозов Дмитрий, группа 3П3
**GitHub:** [@MDD111222333](https://github.com/MDD111222333)
**Учебный шаблон:** [sa-teach/csharp-workflow-lab](https://github.com/sa-teach/csharp-workflow-lab)
**Технологии:** .NET 10, C# 14, xUnit

## О проекте

«Кошелёк» — консольное приложение для учёта личных финансов. Оно позволяет записывать доходы и расходы, распределять операции по категориям, устанавливать лимиты расходов и формировать отчёты за выбранный период.

Данные сохраняются в JSON-файл, а важные действия записываются в журнал. Для каждой валюты расчёты выполняются отдельно: автоматической конвертации между валютами нет.

## Возможности приложения

- Добавление доходов и расходов.
- Выбор категории операции и валюты.
- Просмотр истории финансовых операций.
- Формирование отчётов за период.
- Группировка расходов по категориям.
- Установка лимитов расходов по категориям и валютам.
- Уведомление при превышении установленного лимита.
- Сохранение и загрузка данных в формате JSON.
- Ведение журнала операций.

## Требования

- .NET SDK 10.0.x
- Git 2.23 или новее

## Запуск

Клонируйте репозиторий:

```bash
git clone https://github.com/MDD111222333/csharp-workflow-lab-morozov.git
cd csharp-workflow-lab-morozov
```

Соберите решение:

```bash
dotnet build csharp-workflow-lab.slnx -warnaserror
```

Запустите тесты:

```bash
dotnet test csharp-workflow-lab.slnx
```

Запустите приложение:

```bash
dotnet run --project src/WorkflowLabApp
```

## Пример работы

При запуске открывается меню:

```text
=== КОШЕЛЁК ===
1. Добавить доход/расход
2. История операций
3. Отчёт за период
4. Установить лимит
5. Сохранить
0. Выход
```

Пример добавления дохода:

```text
Выберите пункт: 1
Тип: 1 — доход, 2 — расход: 1
Сумма: 200
Валюта (например, RUB): RUB
Категория: Salary
Дата (ГГГГ-ММ-ДД, пусто — сегодня): 2026-08-08
Описание: зарплата
Операция добавлена.
```

Пример записи в истории:

```text
2026-08-08 | Income | 200,00 RUB | Salary | зарплата
```

При формировании отчёта приложение показывает доходы, расходы и остаток за выбранный период, а также группирует расходы по категориям.

## Карта возможностей C#

В проекте применены следующие возможности языка и платформы.

| Возможность | Реализация |
|---|---|
| `record` | [`Transaction`](src/WorkflowLabApp/Domain/Transaction.cs) — запись финансовой операции; [`ExpenseLimit`](src/WorkflowLabApp/Domain/ExpenseLimit.cs) — лимит расходов. |
| `struct` | [`Money`](src/WorkflowLabApp/Domain/Money.cs) — сумма и валюта. Сложение и вычитание денежных значений проверяют совпадение валюты. |
| `enum` | [`Category`](src/WorkflowLabApp/Domain/Category.cs) и [`TransactionType`](src/WorkflowLabApp/Domain/TransactionType.cs) — категории и типы операций. |
| `interface` | [`IEntity`](src/WorkflowLabApp/Abstractions/IEntity.cs) и [`IRepository<T>`](src/WorkflowLabApp/Abstractions/IRepository.cs) — контракты сущностей и хранилища. |
| Обобщения + `where` | [`InMemoryRepository<T>`](src/WorkflowLabApp/Repositories/InMemoryRepository.cs) реализует `IRepository<T>` с ограничением `where T : class, IEntity`; идентификатор сущности используется при добавлении и поиске. |
| Перегрузки | В [`WalletService`](src/WorkflowLabApp/Services/WalletService.cs) есть две версии `AddTransaction`: одна принимает `Money`, другая — сумму и код валюты. В [`Transaction`](src/WorkflowLabApp/Domain/Transaction.cs) также есть два конструктора. |
| `event` + лямбды | [`WalletService`](src/WorkflowLabApp/Services/WalletService.cs) публикует событие `ExpenseLimitExceeded`, когда расходы превышают лимит. Подписка с лямбдой находится в [`Program.cs`](src/WorkflowLabApp/Program.cs). |
| Делегаты | Метод `Find` в [`IRepository<T>`](src/WorkflowLabApp/Abstractions/IRepository.cs) принимает `Func<T, bool>` для поиска по условию; в сервисе передаётся лямбда. |
| LINQ | [`ReportService`](src/WorkflowLabApp/Services/ReportService.cs) использует фильтрацию, сортировку, группировку и агрегацию для формирования финансовых отчётов. |
| `yield return` | [`TransactionExtensions`](src/WorkflowLabApp/Extensions/TransactionExtensions.cs) содержит ленивый итератор `GetTransactionsByPeriod`, который последовательно возвращает операции за период. |
| Свои исключения | [`WalletException`](src/WorkflowLabApp/Exceptions/WalletException.cs) — базовое исключение; [`InvalidMoneyException`](src/WorkflowLabApp/Exceptions/InvalidMoneyException.cs) и [`CurrencyMismatchException`](src/WorkflowLabApp/Exceptions/CurrencyMismatchException.cs) — специализированные ошибки. |
| `IDisposable` + `using` | [`JsonWalletStorage`](src/WorkflowLabApp/Storage/JsonWalletStorage.cs) управляет файловым потоком JSON-хранилища; [`WalletJournal`](src/WorkflowLabApp/Storage/WalletJournal.cs) управляет журналом. Оба объекта используются через `using` в `Program.cs`. |
| Nullable Reference Types | В проекте включена поддержка nullable reference types; например, описание операции имеет тип `string?`. |

## Структура проекта

```text
src/WorkflowLabApp/
├── Abstractions/   Интерфейсы и контракты
├── Domain/         Модели предметной области
├── Exceptions/     Собственные исключения
├── Extensions/     Методы расширения и итератор
├── Repositories/   Обобщённое хранилище
├── Services/       Бизнес-логика и отчёты
├── Storage/        JSON-хранилище и журнал
└── Program.cs      Консольное меню

tests/WorkflowLabApp.Tests/
├── Domain/         Тесты моделей
├── Repositories/   Тесты репозитория
├── Services/       Тесты сервисов
└── Storage/        Тесты файлового хранения и журнала
```

## Тестирование

Для модульного тестирования используется xUnit.

Проверяются модели предметной области, репозиторий, бизнес-логика, формирование отчётов и файловое хранение.

Последняя локальная проверка:

```text
dotnet build csharp-workflow-lab.slnx -warnaserror
Сборка успешно выполнена.

dotnet test csharp-workflow-lab.slnx
Всего: 21
Сбой: 0
Успешно: 21
Пропущено: 0
```

## История разработки

Проект ведётся с использованием Git и GitHub Flow.

- [Pull Request #1 — Реализация приложения «Кошелёк»](https://github.com/MDD111222333/csharp-workflow-lab-morozov/pull/1) — добавлены основные компоненты приложения и модульные тесты.
- [Репозиторий проекта](https://github.com/MDD111222333/csharp-workflow-lab-morozov)
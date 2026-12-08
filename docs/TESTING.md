# Тестирование проекта «Кошелёк»

## 1. Цель тестирования

Цель тестирования — проверить корректность денежных операций, лимитов расходов, хранения данных, репозитория и формирования отчётов.

Для тестирования используется xUnit.

## 2. Классы эквивалентности

| Область | Класс входных данных | Ожидаемый результат | Тест |
|---|---|---|---|
| Денежная сумма | Положительная сумма | Объект Money создаётся | MoneyTests.Add_SameCurrency_ReturnsSum |
| Денежная сумма | Отрицательная сумма | InvalidMoneyException | MoneyTests.Constructor_NegativeAmount_Throws |
| Денежная сумма | Нулевая сумма | InvalidMoneyException | MoneyTests.Constructor_ZeroAmount_Throws |
| Денежная сумма | Сумма, округляемая до нуля | InvalidMoneyException | MoneyTests.Constructor_SmallAmountRoundedToZero_Throws |
| Валюта | Пустая строка или пробелы | ArgumentException | MoneyTests.Constructor_EmptyCurrency_Throws |
| Валюта | Код короче 3 или длиннее 5 символов | InvalidMoneyException | MoneyTests.Constructor_InvalidCurrencyLength_Throws |
| Денежные операции | Одинаковые валюты | Операция выполняется | MoneyTests.Add_SameCurrency_ReturnsSum |
| Денежные операции | Разные валюты | CurrencyMismatchException | MoneyTests.Add_DifferentCurrencies_Throws |
| Денежные операции | Неотрицательный результат вычитания | Возвращается результат | MoneyTests.Subtract_ProducesExpectedAmount |
| Денежные операции | Отрицательный результат вычитания | InvalidMoneyException | MoneyTests.Subtract_ResultBelowZero_Throws |
| Лимит расходов | Корректные категория, сумма и валюта | Лимит создаётся | ExpenseLimitTests.Constructor_ValidValues_CreatesLimit |
| Лимит расходов | Некорректная сумма или валюта | Проверка через Money | MoneyTests.Constructor_NegativeAmount_Throws; MoneyTests.Constructor_ZeroAmount_Throws; MoneyTests.Constructor_EmptyCurrency_Throws; MoneyTests.Constructor_InvalidCurrencyLength_Throws |
| Период отчёта | Начало раньше окончания | Выполняется фильтрация | ReportServiceTests.GetTransactionsByPeriod_ReturnsMatchingTransactions |
| Период отчёта | Начало позже окончания | ArgumentException | ReportServiceTests.GetTransactions_StartAfterEnd_ThrowsArgumentException |
| JSON-хранилище | Корректный файл | Данные загружаются | JsonWalletStorageTests.SaveAndLoad_RestoresTransactions |
| JSON-хранилище | Пустой файл | Пустые коллекции | JsonWalletStorageTests.Load_EmptyFile_ReturnsEmptyCollections |
| JSON-хранилище | Некорректный JSON | InvalidDataException | JsonWalletStorageTests.Load_InvalidJson_ThrowsInvalidDataException |

Примечание: ExpenseLimit использует Money для проверки суммы и валюты. Поэтому повторные тесты одинаковых правил в ExpenseLimitTests не требуются.

## 3. Граничные значения

| Проверка | Значения | Ожидаемый результат | Тест |
|---|---|---|---|
| Округление суммы | 10.124, 10.125, 10.126 | 10.12, 10.12, 10.13 | MoneyTests.Constructor_RoundsAmountToTwoDecimalPlaces |
| Сумма после округления | 0.004 | InvalidMoneyException | MoneyTests.Constructor_SmallAmountRoundedToZero_Throws |
| Нулевая и отрицательная сумма | 0, -1 | InvalidMoneyException | MoneyTests.Constructor_ZeroAmount_Throws; MoneyTests.Constructor_NegativeAmount_Throws |
| Длина валютного кода | RU, RUBLES | InvalidMoneyException | MoneyTests.Constructor_InvalidCurrencyLength_Throws |
| Расходы равны лимиту | Ровно сумма лимита | Событие не возникает | WalletServiceTests.AddExpense_ExactlyAtLimit_DoesNotRaiseEvent |
| Расходы превышают лимит | Сумма больше лимита | Возникает событие | WalletServiceTests.AddExpense_ExceedsLimit_RaisesEvent |
| Несколько расходов | Общая сумма превышает лимит | Возникает событие | WalletServiceTests.AddExpenses_TotalExceedsLimit_RaisesEvent |
| Границы периода | Операция на начальной или конечной дате | Операция включается | ReportServiceTests.GetTransactionsByPeriod_IncludesPeriodBoundaries |
| Одинаковые даты периода | Начальная дата равна конечной | Включаются операции этой даты | ReportServiceTests.GetTransactions_SameStartAndEnd_IncludesOnlyTransactionsOnDate |

## 4. Проверка исключений

- Отрицательная и нулевая сумма: MoneyTests.Constructor_NegativeAmount_Throws; MoneyTests.Constructor_ZeroAmount_Throws.
- Сумма после округления до нуля: MoneyTests.Constructor_SmallAmountRoundedToZero_Throws.
- Некорректная валюта: MoneyTests.Constructor_EmptyCurrency_Throws; MoneyTests.Constructor_InvalidCurrencyLength_Throws.
- Разные валюты при сложении: MoneyTests.Add_DifferentCurrencies_Throws.
- Отрицательный результат вычитания: MoneyTests.Subtract_ResultBelowZero_Throws.
- Использование хранилища после Dispose: JsonWalletStorageTests.Save_AfterDispose_ThrowsObjectDisposedException; JsonWalletStorageTests.Load_AfterDispose_ThrowsObjectDisposedException.
- Использование журнала после Dispose: WalletJournalTests.Write_AfterDispose_ThrowsObjectDisposedException.
- Некорректный JSON: JsonWalletStorageTests.Load_InvalidJson_ThrowsInvalidDataException.
- Неверный период отчёта: ReportServiceTests.GetTransactions_StartAfterEnd_ThrowsArgumentException.
- Пустое сообщение журнала: WalletJournalTests.Write_EmptyMessage_ThrowsArgumentException.

## 5. Проверка основных возможностей

- Добавление и поиск в репозитории: RepositoryTests.Add_AndFindById_ReturnsSameEntity; RepositoryTests.FindById_NonExistingId_ReturnsNull.
- Поиск по условию: RepositoryTests.Find_AppliesPredicate.
- Проверка повторяющихся идентификаторов: RepositoryTests.Add_DuplicateId_Throws.
- Создание транзакции: TransactionTests.Constructor_CreatesUniqueIdAndTrimsDescription.
- Сохранение лимита: WalletServiceTests.SetLimit_StoresLimit.
- Проверка превышения лимита: WalletServiceTests.AddExpense_ExceedsLimit_RaisesEvent.
- Игнорирование доходов при проверке лимита: WalletServiceTests.AddIncome_DoesNotRaiseExpenseLimitEvent.
- Проверка категории и валюты: WalletServiceTests.AddExpense_DifferentCategory_DoesNotAffectLimit; WalletServiceTests.AddExpense_DifferentCurrency_DoesNotAffectLimit.
- Фильтрация операций: ReportServiceTests.GetTransactionsByPeriod_ReturnsMatchingTransactions; ReportServiceTests.GetTransactions_ExcludesTransactionsOutsidePeriod.
- Группировка расходов: ReportServiceTests.GroupByCategory_ReturnsCorrectTotals.
- Финансовая сводка: ReportServiceTests.GetSummary_CalculatesIncomeExpensesAndBalance.
- Сохранение и восстановление JSON: JsonWalletStorageTests.SaveAndLoad_RestoresTransactions.
- Запись сообщений в журнал: WalletJournalTests.Write_SavesMessageToFile.
- Повторный Dispose: JsonWalletStorageTests.Dispose_CanBeCalledMoreThanOnce.

## 6. Запуск тестов

Из корневой папки решения выполнить команду:

    dotnet test csharp-workflow-lab.slnx

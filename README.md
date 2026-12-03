# C# Workflow Lab — итоговый проект на дополнительные баллы

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C# 14](https://img.shields.io/badge/C%23-14-239120)
![xUnit](https://img.shields.io/badge/tests-xUnit-5E1F87)
![GitHub Flow](https://img.shields.io/badge/process-GitHub%20Flow-181717?logo=github)

> **Дисциплина:** «Язык программирования C#»
>
> **Преподаватель:** Andrei Shpatovich ([@sa-teach](https://github.com/sa-teach))
> 
> **Максимум:** 20 дополнительных баллов. 
> 
> **Все вопросы задаются только здесь:** [Discussions курса](https://github.com/ithub-csharp-2026-autumn/course-hub/discussions)

Вы напишете собственное консольное приложение на **.NET 10** и проведёте его через тот же путь, который задача проходит в настоящей команде разработки: согласование темы → план → ветки и Pull Request'ы → code review → слияние в `main`.

Оцениваются **и код, и процесс**. Красивый код, залитый одним коммитом в `main`, получит меньше баллов, чем скромный проект, сделанный по правилам.

---

## Содержание

1. [Коротко о проекте](#1-коротко-о-проекте)
2. [Маршрут: пять этапов](#2-маршрут-пять-этапов)
3. [Что уже есть в шаблоне](#3-что-уже-есть-в-шаблоне)
4. [Подготовка рабочего места](#4-подготовка-рабочего-места)
5. [Требования к коду](#5-требования-к-коду)
6. [Этап 0. Бронь темы](#6-этап-0-бронь-темы)
7. [Этап 1. Репозиторий и защита main](#7-этап-1-репозиторий-и-защита-main)
8. [Этап 2. План работ](#8-этап-2-план-работ)
9. [Этап 3. Разработка и Code Review](#9-этап-3-разработка-и-code-review)
10. [Этап 4. Вопросы и сдача](#10-этап-4-вопросы-и-сдача)
11. [Шпаргалка по веткам и коммитам](#11-шпаргалка-по-веткам-и-коммитам)
12. [Оценивание](#12-оценивание)
13. [Чеклист перед сдачей](#13-чеклист-перед-сдачей)
14. [Частые проблемы (FAQ)](#14-частые-проблемы-faq)

---

## 1. Коротко о проекте

**Что сделать.** Выбрать предметную область ([20 готовых тем](docs/TOPICS.md) или свою), спроектировать и написать консольное приложение `WorkflowLabApp`, в котором органично применены темы курса, и покрыть бизнес-логику модульными тестами.

**Как сделать.** По GitHub Flow: ветка `main` защищена, изменения попадают в неё только через Pull Request с одобрением преподавателя.

**Документы репозитория:**

| Файл | Назначение |
|---|---|
| `README.md` | Вы здесь: правила и пошаговая инструкция |
| [`docs/TOPICS.md`](docs/TOPICS.md) | 20 вариантов тем |
| [`docs/PLAN.md`](docs/PLAN.md) | Шаблон плана: заполняете на этапе 2 |
| [`docs/GRADING.md`](docs/GRADING.md) | Разбалловка, как проверяется, грубые нарушения |
| [`.github/pull_request_template.md`](.github/pull_request_template.md) | Шаблон описания PR, подставляется автоматически |
| [`.github/workflows/ci.yml`](.github/workflows/ci.yml) | Автоматическая сборка и тесты на каждый PR |

> 💡 Прочитайте README целиком **до** начала работы. 

---

## 2. Маршрут: пять этапов

```mermaid
flowchart LR
    S0["0 · Бронь темы<br/>Discussions"] -->|"«Тема утверждена»<br/>+ Mark as answer"| S1["1 · Репозиторий<br/>из шаблона + защита main"]
    S1 --> S2["2 · PR docs/project-plan<br/>заполняем PLAN.md"]
    S2 -->|"Approve + Merge"| S3["3 · PR feature/*<br/>код + тесты + [x] в плане"]
    S3 -->|"следующий этап"| S3
    S3 -->|"все пункты [x]"| S4["4 · Сдача проекта<br/>Discussions"]
```

| Этап | Где | Результат | ⛔ Стоп-фактор |
|---|---|---|---|
| **0. Бронь темы** | Discussions → Q&A | Утверждённая тема | Не создавать репозиторий, пока [@sa-teach](https://github.com/sa-teach) не ответил «Тема утверждена» **и** вы не нажали **Mark as answer** под этим ответом |
| **1. Репозиторий** | GitHub | Ваш публичный репозиторий из шаблона, защищённая `main` | — |
| **2. План** | PR из `docs/project-plan` | Заполненный `docs/PLAN.md` в `main` | Не писать код, пока PR с планом не получил **Approve** и не влит в `main` |
| **3. Разработка** | PR из `feature/*` | Код, тесты, отметки `[x]` в плане | — |
| **4. Сдача** | Discussions → Q&A | Итоговый тред с оценкой | — |

---

## 3. Что уже есть в шаблоне

```text
csharp-workflow-lab/
├── .github/
│   ├── workflows/ci.yml           ← сборка и тесты на каждый PR (GitHub Actions)
│   └── pull_request_template.md   ← шаблон описания PR
├── docs/
│   ├── PLAN.md                    ← ваш план и чеклист (этап 2)
│   ├── TOPICS.md                  ← 20 вариантов тем
│   └── GRADING.md                 ← критерии оценивания
├── src/
│   └── WorkflowLabApp/            ← консольное приложение
├── tests/
│   └── WorkflowLabApp.Tests/      ← модульные тесты (xUnit), ссылается на WorkflowLabApp
├── csharp-workflow-lab.slnx       ← решение 
└── README.md
```

- `<Nullable>enable</Nullable>` и `<ImplicitUsings>enable</ImplicitUsings>` включены в обоих проектах. **Не выключайте их.**
- Тестовый проект уже ссылается на основной (`ProjectReference`), поэтому `public`-типы из `WorkflowLabApp` доступны в тестах.
- `UnitTest1.cs` — пустая заглушка. Удалите её, когда появятся настоящие тесты.

---

## 4. Подготовка рабочего места

| Инструмент | Версия | Как проверить |
|---|---|---|
| .NET SDK | **10.0.x** | `dotnet --list-sdks` — в списке есть строка `10.0.…` |
| Git | 2.23 и новее (нужна команда `git switch`) | `git --version` |
| IDE | Visual Studio 2026, JetBrains Rider 2025.3+ или VS Code + C# Dev Kit | Открывает `csharp-workflow-lab.slnx` |
| GitHub | Личный аккаунт, рекомендуется включить 2FA | — |

> Если у вас не установлен .NET 10 SDK, установите: <https://dotnet.microsoft.com/download/dotnet/10.0>.

Один раз настройте Git (email должен быть привязан к вашему аккаунту в GitHub → Settings → Emails, иначе коммиты не свяжутся с профилем):

```bash
git config --global user.name "Ivan Ivanov"
```

```bash
git config --global user.email "your-email@st.ithub.ru"
```


---

## 5. Требования к коду

### Общие требования

- Консольное приложение в `src/WorkflowLabApp`, целевая платформа `net10.0` (язык C# 14 по умолчанию).
- Только стандартная библиотека .NET. Сторонние NuGet-пакеты в `WorkflowLabApp` — только после согласования в Discussions.
- Приложение интерактивное: меню или команды. На некорректный ввод программа **не падает**, а объясняет, что не так.
- Приложение работает с файлами: сохраняет и загружает данные, ведёт журнал, импортирует или экспортирует отчёт (CSV, JSON через `System.Text.Json` или свой формат).
- `Program.cs` тонкий: меню, ввод-вывод, перехват ошибок. Бизнес-логика живёт в отдельных классах, которые можно протестировать без консоли.
- Сборка без ошибок **и без предупреждений**: CI собирает проект с ключом `-warnaserror`.
- Рекомендуемая структура (папка = пространство имён, file-scoped `namespace`):

```text
src/WorkflowLabApp/
├── Domain/         record, struct, enum — модели предметной области
├── Abstractions/   интерфейсы сервисов и хранилищ
├── Exceptions/     собственные исключения
├── Repositories/   обобщённое хранилище
├── Services/       бизнес-логика, события, LINQ-отчёты
├── Storage/        работа с файлами, IDisposable
├── Extensions/     методы-итераторы (yield return), методы расширения
└── Program.cs      меню и ввод-вывод, без бизнес-логики
```

### 5.1. Современный C# и Nullable Reference Types

- `<Nullable>enable</Nullable>` остаётся включённым. `#nullable disable` и `#pragma warning disable CS86xx` запрещены.
- Значение, которое может отсутствовать, объявлено явно: `string?`, `Customer?`, `Score?`. Поиск возвращает `T?` или использует шаблон `bool TryFind(..., out T? value)`.
- Для проверок используйте `is null` / `is not null`, `??`, `??=`, `?.`, `ArgumentNullException.ThrowIfNull(...)`, `ArgumentException.ThrowIfNullOrWhiteSpace(...)`.
- Оператор `!` (null-forgiving) допустим только с комментарием, почему `null` здесь невозможен. `Console.ReadLine()!` — ошибка: при конце ввода (Ctrl+Z / Ctrl+D или перенаправленный поток) метод вернёт `null`.

### 5.2. Система типов: `record`, `struct`, `enum`, `interface`

- **`record`** (ссылочный) — для неизменяемых моделей и DTO: `public sealed record Order(Guid Id, ...)`. Изменённая копия создаётся через `with`.
- **`struct`** — для маленьких значений без идентичности (деньги, координаты, диапазон дат, оценка): `readonly struct` или `readonly record struct`, инварианты проверяются в конструкторе.
- В проекте должен быть хотя бы один ссылочный `record` и хотя бы одна `struct` (`readonly record struct` засчитывается как struct).
- **`enum`** — статусы, категории, типы. Никаких «магических строк» вроде `"done"` или `"in progress"`.
- **`interface`** — контракты сервисов и хранилищ (`IRepository<T>`, `IReportWriter`). Зависимости передаются через конструктор, а не создаются внутри класса.

### 5.3. Перегрузка функций-членов

- Минимум **2 осмысленные перегрузки** методов и/или конструкторов. Например, `Find(Guid id)` и `Find(string name)`; полный конструктор и короткий, вызывающий его через `: this(...)`.
- Перегрузка операторов (`+`, `-`, `<`, `==`) для вашей `struct` приветствуется, но не заменяет перегрузку методов.
- Перегрузки без смысла (`Print(int)` и `Print(long)` с одинаковым телом) не засчитываются.

### 5.4. Обобщения (Generics)

- Собственный обобщённый класс **или** интерфейс с ограничением `where T : ...`. Примеры: `InMemoryRepository<T> : IRepository<T> where T : class, IEntity`, `IValidator<T> where T : notnull`, `Interval<T> where T : struct, IComparable<T>`.
- Ограничение должно **использоваться**: внутри класса вызывается член из ограничения (`item.Id`, `a.CompareTo(b)`).
- Использование `List<T>` или `Dictionary<TKey, TValue>` не считается собственным обобщением.

### 5.5. Делегаты, события и лямбда-выражения

- Собственное событие: `public event EventHandler<XxxEventArgs>? Xxx;`, класс `XxxEventArgs : EventArgs` с данными события, безопасный вызов `Xxx?.Invoke(this, e)` в методе `OnXxx(...)`.
- Событие возникает в бизнес-логике (добавлена запись, превышен лимит, сменился статус), а **подписка оформлена лямбдой** в `Program.cs`: `service.LimitExceeded += (_, e) => Console.WriteLine(...);`.
- Хотя бы один ваш метод принимает делегат (`Func<T, bool>`, `Action<T>`, `Comparison<T>` или свой `delegate`), и его вызывают с лямбдой.
- Сервис не пишет в консоль сам. `Console.WriteLine` внутри бизнес-логики вместо события — ошибка проектирования.

### 5.6. Коллекции, LINQ и итераторы

- Минимум **3 разных LINQ-запроса** к данным предметной области. Вместе они покрывают фильтрацию (`Where`), сортировку (`OrderBy`/`ThenBy`), группировку (`GroupBy`) и агрегацию (`Sum`, `Average`, `Count`, `Max`…).
- Минимум **один собственный метод-итератор с `yield return`**: постраничная выдача, ленивое построчное чтение файла, генерация расписания, скользящее окно.
- Итератор действительно ленивый: он не складывает всё в `List`, чтобы вернуть его в конце. Готовые `Chunk`, `Skip`, `Take` можно использовать в других местах, но итератор вы пишете сами.
- Коллекции выбраны осознанно: `Dictionary` для поиска по ключу, `List` для упорядоченных данных, `HashSet` для уникальности. Наружу отдаются `IReadOnlyList<T>`, `IReadOnlyCollection<T>` или `IEnumerable<T>`, а не изменяемый `List<T>`.

### 5.7. Исключения и время жизни объектов (GC)

- Иерархия собственных исключений: базовое `XxxException : Exception` и минимум 2 наследника для бизнес-ошибок (`InsufficientFundsException`, `SeatAlreadyTakenException`) со стандартными конструкторами и полезными свойствами.
- Бизнес-логика **бросает** исключения, `Program.cs` их **перехватывает**, показывает понятное сообщение и продолжает работу.
- Ошибки ввода обработаны (`int.TryParse`, `DateOnly.TryParse`, `Enum.TryParse`), ошибки файлов тоже (`FileNotFoundException`, `DirectoryNotFoundException`, `UnauthorizedAccessException`, `IOException`).
- Запрещено: пустой `catch { }`, `catch (Exception)` внутри бизнес-логики, исключения вместо `if` в обычном ходе программы.
- Собственный класс с **`IDisposable`**, который владеет файловым потоком (`StreamWriter`, `StreamReader` или `FileStream`):
  - используется только через `using` / `using var`;
  - после `Dispose()` его методы бросают `ObjectDisposedException`;
  - повторный вызов `Dispose()` безопасен.
- Финализатор (`~ClassName()`) и полный паттерн `Dispose(bool disposing)` нужны только для неуправляемых ресурсов. В этом проекте достаточно `sealed`-класса с простым `Dispose()`. Будьте готовы объяснить, чем сборка мусора (GC) отличается от детерминированного освобождения ресурсов.

### 5.8. Модульное тестирование

- Проект `tests/WorkflowLabApp.Tests`, xUnit (по желанию NUnit, см. [FAQ](#14-частые-проблемы-faq)). Минимум **10 осмысленных тестов бизнес-логики** (не консоли).
- Среди них обязательно:
  - не меньше 2 тестов на **граничные случаи** (пустая коллекция, ноль, ровно на границе лимита, последняя неполная страница);
  - не меньше 2 тестов на **исключения** (`Assert.Throws<T>`);
  - не меньше 1 теста на **событие** (`Assert.Raises<T>` или подписка лямбдой с флагом);
  - не меньше 1 теста на **итератор**;
  - не меньше 1 теста на класс с **`IDisposable`** (содержимое файла или `ObjectDisposedException`).
- Рекомендуется `[Theory]` + `[InlineData]` для однотипных проверок.
- Один тест — одна проверяемая мысль, структура Arrange–Act–Assert, имя `Метод_Условие_ОжидаемыйРезультат`.
- Тесты независимы от порядка запуска. Файлы создаются во временной папке (`Path.GetTempPath()`) и удаляются после теста.
- Тест без `Assert`, `Assert.True(true)`, `[Fact(Skip = "...")]` ради зелёного результата — грубое нарушение.

<details>
<summary><b>📎 Шпаргалка по синтаксису (раскройте)</b></summary>

Примеры написаны на учебной теме «Голосование», которой нет в списке вариантов, и проверены компилятором .NET 10. Не копируйте их в проект: возьмите идею и примените к своей предметной области.

**`enum`, `struct`, `record`:**

```csharp
namespace WorkflowLabApp.Domain;

public enum PollStatus { Draft, Open, Closed }

public readonly struct Percentage
{
    public Percentage(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 100);
        Value = value;
    }

    public double Value { get; }

    public override string ToString() => $"{Value:F1}%";
}

public sealed record Vote(Guid Id, string Voter, string Option, DateTime CastAt);
```

**Обобщённый интерфейс и класс с ограничениями + параметр-делегат:**

```csharp
public interface IEntity
{
    Guid Id { get; }
}

public interface IRepository<T> where T : class, IEntity
{
    void Add(T item);
    T? FindById(Guid id);
    IEnumerable<T> Find(Func<T, bool> predicate);
}

public sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<Guid, T> _items = new();

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!_items.TryAdd(item.Id, item))      // ограничение IEntity даёт доступ к Id
            throw new DuplicateEntityException(item.Id);
    }

    public T? FindById(Guid id) => _items.GetValueOrDefault(id);

    public IEnumerable<T> Find(Func<T, bool> predicate) => _items.Values.Where(predicate);
}
```

**Собственные исключения (заодно перегрузка конструкторов):**

```csharp
public class PollException : Exception
{
    public PollException(string message) : base(message) { }
    public PollException(string message, Exception innerException) : base(message, innerException) { }
}

public sealed class PollClosedException(Guid pollId)
    : PollException($"Опрос {pollId} закрыт — голосовать нельзя.")
{
    public Guid PollId { get; } = pollId;
}

public sealed class DuplicateEntityException(Guid id)
    : PollException($"Объект с Id {id} уже существует.");
```

**Событие, перегрузка конструктора, подписка лямбдой:**

```csharp
public sealed class QuorumReachedEventArgs(int votes) : EventArgs
{
    public int Votes { get; } = votes;
}

public sealed class Poll : IEntity
{
    private readonly List<Vote> _votes = [];

    public Poll(string title, int quorum)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfLessThan(quorum, 1);
        Title = title;
        Quorum = quorum;
    }

    public Poll(string title) : this(title, quorum: 10) { }

    public event EventHandler<QuorumReachedEventArgs>? QuorumReached;

    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public int Quorum { get; }
    public PollStatus Status { get; private set; } = PollStatus.Open;
    public IReadOnlyList<Vote> Votes => _votes;

    public Vote Cast(string voter, string option)
    {
        if (Status == PollStatus.Closed)
            throw new PollClosedException(Id);

        var vote = new Vote(Guid.NewGuid(), voter, option, DateTime.UtcNow);
        _votes.Add(vote);

        if (_votes.Count == Quorum)
            OnQuorumReached(new QuorumReachedEventArgs(_votes.Count));

        return vote;
    }

    public void Close() => Status = PollStatus.Closed;

    private void OnQuorumReached(QuorumReachedEventArgs e) => QuorumReached?.Invoke(this, e);
}

// Program.cs
var poll = new Poll("Лучший язык", quorum: 2);
poll.QuorumReached += (_, e) => Console.WriteLine($"Кворум набран: {e.Votes} голосов");
```

**Итератор `yield return` (проверка аргументов срабатывает сразу благодаря локальной функции):**

```csharp
public static class EnumerableExtensions
{
    public static IEnumerable<IReadOnlyList<T>> Paginate<T>(this IEnumerable<T> source, int pageSize)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        return Iterate();

        IEnumerable<IReadOnlyList<T>> Iterate()
        {
            var page = new List<T>(pageSize);
            foreach (var item in source)
            {
                page.Add(item);
                if (page.Count == pageSize)
                {
                    yield return page;
                    page = new List<T>(pageSize);
                }
            }

            if (page.Count > 0)
                yield return page;
        }
    }
}
```

**`IDisposable` + `using` + обработка ошибок файла:**

```csharp
public sealed class VoteJournal : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public VoteJournal(string path)
    {
        _writer = new StreamWriter(path, append: true);
    }

    public void Write(Vote vote)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _writer.WriteLine($"{vote.CastAt:O};{vote.Voter};{vote.Option}");
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _writer.Dispose();
        _disposed = true;
    }
}

// Program.cs
try
{
    using var journal = new VoteJournal("votes.log");
    journal.Write(poll.Cast("alice", "C#"));
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет прав на запись файла журнала.");
}
catch (IOException ex)
{
    Console.WriteLine($"Ошибка работы с файлом: {ex.Message}");
}
catch (PollException ex)
{
    Console.WriteLine(ex.Message);
}
```

**LINQ: группировка, агрегация, сортировка:**

```csharp
var results = poll.Votes
    .GroupBy(v => v.Option)
    .Select(g => new { Option = g.Key, Count = g.Count() })
    .OrderByDescending(r => r.Count)
    .ThenBy(r => r.Option)
    .ToList();
```

**Тесты xUnit: исключение, событие, `[Theory]`, `IDisposable`:**

```csharp
using WorkflowLabApp.Domain;

namespace WorkflowLabApp.Tests;

public class PollTests
{
    [Fact]
    public void Cast_WhenPollClosed_ThrowsPollClosedException()
    {
        // Arrange
        var poll = new Poll("Опрос", quorum: 2);
        poll.Close();

        // Act + Assert
        Assert.Throws<PollClosedException>(() => poll.Cast("alice", "C#"));
    }

    [Fact]
    public void Cast_WhenQuorumReached_RaisesQuorumReached()
    {
        var poll = new Poll("Опрос", quorum: 2);
        poll.Cast("alice", "C#");

        var raised = Assert.Raises<QuorumReachedEventArgs>(
            handler => poll.QuorumReached += handler,
            handler => poll.QuorumReached -= handler,
            () => poll.Cast("bob", "F#"));

        Assert.Same(poll, raised.Sender);
        Assert.Equal(2, raised.Arguments.Votes);
    }

    [Theory]
    [InlineData(10, 3, 4)]
    [InlineData(9, 3, 3)]
    [InlineData(0, 3, 0)]
    public void Paginate_ReturnsExpectedPageCount(int total, int pageSize, int expectedPages)
    {
        var pages = Enumerable.Range(1, total).Paginate(pageSize).ToList();

        Assert.Equal(expectedPages, pages.Count);
    }

    [Fact]
    public void Write_AfterDispose_ThrowsObjectDisposedException()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.log");
        try
        {
            var journal = new VoteJournal(path);
            journal.Dispose();

            Assert.Throws<ObjectDisposedException>(
                () => journal.Write(new Vote(Guid.NewGuid(), "alice", "C#", DateTime.UtcNow)));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
```

</details>

---

## 6. Этап 0. Бронь темы

1. Выберите тему из [`docs/TOPICS.md`](docs/TOPICS.md) или придумайте свою.
2. Убедитесь, что тема свободна: в [Discussions](https://github.com/ithub-csharp-2026-autumn/course-hub/discussions) найдите по поиску `Бронь темы` и название темы. **Одна тема — один студент.** Приоритет у более раннего треда. Окончательно занятой тема считается, когда у брони есть отметка ✅ **Answered**.
3. Создайте тред: [**New discussion**](https://github.com/ithub-csharp-2026-autumn/course-hub/discussions/new/choose) → категория **Q&A**.
4. Заголовок строго по шаблону:

   ```text
   [Бронь темы] Фамилия Имя — Название проекта
   ```

   Пример: `[Бронь темы] Иванов Иван — «Кошелёк»: учёт личных финансов`

5. В текст скопируйте шаблон ниже и заполните **все** строки.
6. Нажмите **Start discussion** и дождитесь ответа преподавателя.

````markdown
**Студент:** Фамилия Имя, группа ___
**GitHub:** @ваш-логин
**Тема:** № __ из docs/TOPICS.md / своя тема

### Предметная область
<!-- 2–4 предложения: кто пользователь и какую задачу решает приложение. -->

### Что умеет приложение (3–5 сценариев)
1.
2.
3.

### Карта возможностей C#
| Возможность | Как применю в своём проекте (конкретный тип или метод) |
|---|---|
| `record` | |
| `struct` | |
| `enum` | |
| `interface` | |
| Обобщения + `where` | |
| Перегрузки (≥ 2) | |
| `event` + лямбды | |
| LINQ | |
| `yield return` | |
| Свои исключения | |
| `IDisposable` + `using` | |
````

**Карта возможностей — главная часть брони.** Архитектуру расписывать не нужно: на каждую строку одна конкретная фраза в терминах вашей предметной области.

| ❌ Плохо | ✅ Хорошо |
|---|---|
| struct — для хранения данных | `readonly struct Money` — сумма и валюта; сложение разных валют бросает `CurrencyMismatchException` |
| event — для уведомлений | `BudgetLimitExceeded` — возникает, когда расходы по категории за месяц превысили лимит |
| yield — для перебора | `ReadStatement(path)` — лениво читает CSV-выписку построчно и пропускает битые строки |

Эта таблица растёт вместе с проектом: на этапе 2 вы перенесёте её в `docs/PLAN.md` и привяжете к этапам, а в финальном README укажете ссылки на файлы, где всё реализовано.

**Что дальше:**

- Если преподаватель просит уточнить тему, отвечайте **в том же треде**, новый не создавайте.
- Когда [@sa-teach](https://github.com/sa-teach) напишет **«Тема утверждена»**, нажмите **Mark as answer** под этим комментарием. Кнопка находится внизу комментария, нажать её может автор треда. Тред получит отметку ✅ Answered.
- Сменить тему после утверждения можно только в том же треде и только с повторным утверждением.

> ⛔ **Стоп-фактор №1.** Пока нет ответа «Тема утверждена» и отметки Mark as answer, репозиторий не создаётся. Даты треда и репозитория сверяются при проверке.

---

## 7. Этап 1. Репозиторий и защита main

### 7.1. Создайте репозиторий из шаблона

1. Откройте <https://github.com/sa-teach/csharp-workflow-lab>.
2. Нажмите зелёную кнопку **Use this template** → **Create a new repository**.
   > ⚠️ Не нажимайте **Fork**. Форк для задания не подходит.
3. Заполните форму:
   - **Include all branches** — не отмечать;
   - **Owner** — ваш личный аккаунт;
   - **Repository name** — `csharp-workflow-lab-<фамилия-латиницей>` строчными буквами, например `csharp-workflow-lab-ivanov`. Если фамилии совпадают, добавьте инициал: `csharp-workflow-lab-ivanov-i`;
   - **Description** — название вашего проекта;
   - видимость — **Public**.
4. Нажмите **Create repository**.

✅ **Проверка:** под названием репозитория написано `generated from sa-teach/csharp-workflow-lab`. Если там `forked from`, удалите репозиторий (**Settings** → внизу страницы **Danger Zone** → **Delete this repository**) и создайте его заново через шаблон.

### 7.2. Склонируйте репозиторий и проверьте сборку из интерфейса IDE или командной строки:

```bash
git clone https://github.com/<логин>/csharp-workflow-lab-<фамилия>.git
```

```bash
cd csharp-workflow-lab-<фамилия>
```

```bash
dotnet test csharp-workflow-lab.slnx
```

Должно получиться `Passed!` (пока это одна пустая заглушка).

### 7.3. Добавьте преподавателя в Collaborators

1. В репозитории откройте **Settings** → в левом меню, раздел **Access** → **Collaborators**. GitHub может попросить подтвердить пароль или код 2FA.
2. Нажмите **Add people**, введите `sa-teach`, выберите Andrei Shpatovich → **Add sa-teach to this repository**.
3. Статус **Pending invite** — это нормально: приглашение должен принять преподаватель. Пока оно не принято, `sa-teach` нельзя назначить ревьюером.

> ℹ️ **Про уровень доступа.** В репозиториях личного аккаунта GitHub не даёт выбрать роль: любой Collaborator сразу получает права на запись (push, review, merge). Роли **Maintain** и **Admin** бывают только в репозиториях организаций. Стандартного доступа Collaborator для задания достаточно, больше ничего выбирать не нужно.

### 7.4. Разрешите только merge commit

**Settings** → **General** → прокрутите до раздела **Pull Requests**:

- ✅ **Allow merge commits** — оставить;
- ⬜ **Allow squash merging** — снять галочку;
- ⬜ **Allow rebase merging** — снять галочку;
- ✅ **Automatically delete head branches** — рекомендуется: влитая ветка удалится на GitHub автоматически.

Теперь кнопка вливания PR предлагает только **Create a merge commit**, и вся история коммитов сохраняется.

### 7.5. Защитите `main` с помощью Ruleset

Используйте именно **Rulesets**: их видит преподаватель на странице `https://github.com/<логин>/<репозиторий>/rules`. Классические правила защиты ветки видны только владельцу репозитория.

1. **Settings** → в левом меню, раздел **Code and automation** → **Rules** → **Rulesets**.
2. **New ruleset** → **New branch ruleset**.
3. Заполните верхнюю часть:

   | Поле | Значение |
   |---|---|
   | **Ruleset Name** | `protect-main` |
   | **Enforcement status** | **Active** |
   | **Bypass list** | **Пусто.** Никого не добавлять, даже себя |
   | **Target branches** | **Add target** → **Include default branch** |

4. В разделе **Rules** отметьте:

   | Правило | Значение |
   |---|---|
   | **Restrict deletions** | ✅ запрет удаления `main` |
   | **Require linear history** | ⬜ **не включать**: несовместимо с merge commit |
   | **Require a pull request before merging** | ✅ |
   | ↳ **Required approvals** | **1** |
   | ↳ **Dismiss stale pull request approvals when new commits are pushed** | ✅ рекомендуется |
   | ↳ **Require conversation resolution before merging** | ✅ рекомендуется |
   | ↳ **Allowed merge methods** | только **Merge** |
   | **Require status checks to pass** | ✅ рекомендуется включить после первого PR: **Add checks** → `build-and-test` |
   | **Block force pushes** | ✅ запрет force-push |

5. Нажмите **Create**.

✅ **Проверка, что защита работает.** Попробуйте отправить коммит прямо в `main`:

```bash
git commit --allow-empty -m "test: проверка защиты main"
```

```bash
git push origin main
```

GitHub должен отказать примерно так:

```text
remote: error: GH013: Repository rule violations found for refs/heads/main.
remote: - Changes must be made through a pull request.
 ! [remote rejected] main -> main (push declined due to repository rule violations)
```

Уберите пробный коммит из локальной `main` (других изменений у вас пока нет, поэтому это безопасно):

```bash
git reset --hard origin/main
```

<details>
<summary>Запасной вариант: классическое правило защиты ветки (если Rulesets недоступны)</summary>

**Settings** → **Branches** → **Add classic branch protection rule**:

- **Branch name pattern:** `main`;
- ✅ **Require a pull request before merging** → ✅ **Require approvals**: **1**;
- ✅ **Do not allow bypassing the above settings** — **обязательно**, иначе вы как владелец сможете влить PR без одобрения;
- ⬜ **Allow force pushes** и ⬜ **Allow deletions** — оставить выключенными;
- **Create**.

Классические правила преподаватель не видит, поэтому приложите скриншот этих настроек к описанию PR с планом.

</details>

---

## 8. Этап 2. План работ

1. Создайте ветку от актуальной `main`:

   ```bash
   git switch main
   ```

   ```bash
   git pull
   ```

   ```bash
   git switch -c docs/project-plan
   ```

2. Заполните [`docs/PLAN.md`](docs/PLAN.md) по шаблону: замените все `<...>`, подсказки в `<!-- -->` можно удалить. Требования к плану:
   - карта возможностей C# из брони, уточнённая до конкретных типов и методов;
   - **не меньше 5 этапов** разработки, каждый — отдельная ветка `feature/*`;
   - пункты проверяемые: «добавить `readonly struct Money` с операторами `+` и `-`», а не «сделать модели»;
   - план тестирования на **10 и больше** тест-кейсов с указанием вида (норма, граница, исключение, событие, итератор, IDisposable).
3. Закоммитьте и отправьте ветку:

   ```bash
   git add docs/PLAN.md
   ```

   ```bash
   git commit -m "docs(plan): план разработки проекта «Кошелёк»"
   ```

   ```bash
   git push -u origin docs/project-plan
   ```

4. Откройте Pull Request. На странице репозитория появится плашка с кнопкой **Compare & pull request** (или **Pull requests** → **New pull request** → base: `main` ← compare: `docs/project-plan`).
   - **Title:** `Этап 0: план разработки`;
   - описание заполните по шаблону, который подставится автоматически;
   - справа **Reviewers** → ⚙️ → `sa-teach`;
   - справа **Assignees** → **assign yourself**;
   - **Create pull request**.
5. Дождитесь ревью. Замечания исправляйте в той же ветке (`git commit` + `git push`, PR обновится сам), затем нажмите 🔄 **Re-request review** рядом с именем ревьюера.
6. Преподаватель нажмёт **Approve** и вольёт PR. После этого обновите локальную `main`:

   ```bash
   git switch main
   ```

   ```bash
   git pull
   ```

> ⛔ **Стоп-фактор №2.** Пока PR с планом не одобрен и не влит в `main`, не создавайте ветки `feature/*` и не пишите код в `src/` и `tests/`. Даты коммитов проверяются.

---

## 9. Этап 3. Разработка и Code Review

**Главный принцип: один этап плана = одна ветка = один Pull Request.**

Так должна выглядеть история `main` после нескольких этапов: каждый PR влит отдельным merge commit, все коммиты внутри веток сохранены.

```mermaid
gitGraph
    commit id: "шаблон"
    branch docs/project-plan
    checkout docs/project-plan
    commit id: "docs(plan): план"
    checkout main
    merge docs/project-plan
    branch feature/domain-models
    checkout feature/domain-models
    commit id: "feat: модели"
    commit id: "test: модели"
    commit id: "docs(plan): [x] этап 1"
    checkout main
    merge feature/domain-models
    branch feature/events
    checkout feature/events
    commit id: "feat: событие"
    commit id: "test: событие"
    commit id: "docs(plan): [x] этап 3"
    checkout main
    merge feature/events
```

### 9.1. Цикл одного этапа

1. **Обновите `main` и создайте ветку этапа** (имя ветки — как в плане):

   ```bash
   git switch main
   ```

   ```bash
   git pull
   ```

   ```bash
   git switch -c feature/domain-models
   ```

2. **Пишите код и тесты** небольшими осмысленными коммитами. Перед каждым коммитом проверяйте сборку и тесты:

   ```bash
   dotnet build csharp-workflow-lab.slnx
   ```

   ```bash
   dotnet test csharp-workflow-lab.slnx
   ```

   ```bash
   git add src tests
   ```

   ```bash
   git commit -m "feat(domain): добавить readonly struct Money"
   ```

3. **Опубликуйте ветку и откройте PR.** Можно сразу открыть его как черновик: стрелка у кнопки **Create pull request** → **Create draft pull request**.

   ```bash
   git push -u origin feature/domain-models
   ```

4. **Отметьте пункты плана отдельным коммитом.** Когда работа по этапу закончена, поменяйте `- [ ]` на `- [x]` у выполненных пунктов в `docs/PLAN.md`. В этом коммите только `docs/PLAN.md`, никакого кода:

   ```bash
   git add docs/PLAN.md
   ```

   ```bash
   git commit -m "docs(plan): отметить этап 1 выполненным"
   ```

   ```bash
   git push
   ```

5. **Проверьте CI.** У последнего коммита PR должна стоять зелёная галочка ✅ (вкладка **Checks**). Красный крестик ❌ — сначала исправьте сборку или тесты.
6. **Отдайте на ревью.** Нажмите **Ready for review** (если PR был черновиком) и назначьте **Reviewers** → `sa-teach`.
7. **Пройдите ревью** (раздел 9.2) и получите **Approve**.
8. **Влейте PR:** **Merge pull request** → проверьте, что выбрано **Create a merge commit** → **Confirm merge**. Если преподаватель уже влил PR сам, пропустите этот шаг.
9. **Приберитесь локально из интерфейса IDE или опять же командами:**

   ```bash
   git switch main
   ```

   ```bash
   git pull
   ```

   ```bash
   git branch -d feature/domain-models
   ```

   ```bash
   git fetch --prune
   ```

10. **Переходите к следующему этапу.**

> Не держите открытыми больше двух PR одновременно. Если следующий этап зависит от кода из ещё не влитого PR, дождитесь вливания.

### 9.2. Как проходить Code Review

- Отвечайте на **каждый** комментарий: «Исправлено в `abc1234`» или аргументированно, почему оставили как есть. Молча закрывать обсуждения нельзя.
- Исправления — новыми коммитами в ту же ветку. **Не переписывайте историю** открытого PR (`rebase`, `commit --amend` + `push --force`): ревьюер теряет контекст.
- После исправлений нажмите **Resolve conversation** у закрытых обсуждений и 🔄 **Re-request review**.

**Правка через suggestion.** Если преподаватель оставил комментарий с блоком *Suggested change* (кнопка **Insert a suggestion**):

1. На вкладке **Files changed** под предложением нажмите **Commit suggestion**. Если предложений несколько, нажимайте **Add suggestion to batch** у каждого, а затем **Commit suggestions**.
2. Коммит появится в вашей ветке, и GitHub сам добавит преподавателя в соавторы.
3. **Обязательно** подтяните этот коммит к себе, прежде чем работать дальше:

   ```bash
   git pull
   ```

**Правка по итогам консультации.** Если исправление появилось после разбора с преподавателем (на занятии, в Discussions, на консультации), добавьте в коммит трейлер соавторства. Это последняя строка сообщения, отделённая пустой строкой:

```text
fix(events): отписываться от событий в Dispose

Co-authored-by: Andrei Shpatovich <shpatovichad@ithub.ru>
```

Из командной строки (одинаково в bash, PowerShell и cmd): второй ключ `-m` добавляет пустую строку и трейлер.

```bash
git commit -m "fix(events): отписываться от событий в Dispose" -m "Co-authored-by: Andrei Shpatovich <shpatovichad@ithub.ru>"
```

Или ключом `--trailer` (Git 2.32 и новее):

```bash
git commit -m "fix(events): отписываться от событий в Dispose" --trailer "Co-authored-by: Andrei Shpatovich <shpatovichad@ithub.ru>"
```

В Visual Studio или Rider введите в поле сообщения коммита заголовок, пустую строку и строку трейлера.

✅ **Проверка:** в списке коммитов на GitHub у такого коммита два аватара.

> Трейлер ставится только на коммиты, которые действительно появились после разбора с преподавателем. Соавторство «на всякий случай» считается фальсификацией (см. [`docs/GRADING.md`](docs/GRADING.md)).

### 9.3. Если план меняется

Планы меняются, это нормально. Правку `docs/PLAN.md` (новый пункт, перенос между этапами) делайте отдельным коммитом `docs(plan): ...` в PR текущего этапа и коротко объясните её в описании PR. Удалять пункты задним числом нельзя, их зачёркивают:

```markdown
- [ ] ~~Экспорт отчёта в JSON~~ — перенесено в этап 6, см. PR #7
```

### 9.4. Последний этап: README вашего проекта

Последний PR (ветка `docs/readme`) заменяет этот README описанием **вашего** проекта. Инструкция останется в шаблоне по ссылке. Главный раздел нового README — «Карта возможностей C#» со ссылками на файлы: по ней преподаватель быстро найдёт каждую возможность.

<details>
<summary><b>📄 Шаблон README вашего проекта (раскройте)</b></summary>

````markdown
# <Название проекта>

> Итоговый проект по дисциплине «Язык программирования C#».
> Автор: <Фамилия Имя> (@<логин>). Создан из шаблона [sa-teach/csharp-workflow-lab](https://github.com/sa-teach/csharp-workflow-lab).

## О проекте
<!-- 3–5 предложений: предметная область, кто пользователь, что умеет приложение. -->

## Запуск
```bash
dotnet run --project src/WorkflowLabApp
```

```bash
dotnet test
```

## Пример работы
```text
<!-- Фрагмент реального сеанса из консоли: меню, ввод, вывод, сообщение об ошибке ввода. -->
```

## Карта возможностей C#
| Требование | Где реализовано |
|---|---|
| `record` | [`Domain/Transaction.cs`](src/WorkflowLabApp/Domain/Transaction.cs) |
| `struct` | |
| `enum` | |
| `interface` | |
| Перегрузки | |
| Обобщения + `where` | |
| `event` + лямбды | |
| LINQ | |
| `yield return` | |
| Свои исключения | |
| `IDisposable` + `using` | |
| Тесты | [`tests/WorkflowLabApp.Tests`](tests/WorkflowLabApp.Tests) — N тестов |

## История разработки
План: [`docs/PLAN.md`](docs/PLAN.md). Pull Request'ы по этапам: <ссылки>.
````

</details>

---

## 10. Этап 4. Вопросы и сдача

### 10.1. Вопросы — только в Discussions

- **Где:** [Discussions курса](https://github.com/ithub-csharp-2026-autumn/course-hub/discussions), категория **Q&A**. Личные сообщения, почта и мессенджеры для вопросов по проекту не используются: ответ в Discussions полезен всем.
- **Сначала поиск.** Возможно, на ваш вопрос уже ответили.
- **Заголовок** — суть вопроса с меткой темы:
  - `[C#] Как правильно отписаться от события в Dispose?`
  - `[Тесты] Как проверить событие в xUnit?`
  - `[Git] Отклонён push после Commit suggestion`
- **Текст:** что делали → что ожидали → что получили. Код — в блоке ` ```csharp `, текст ошибки — текстом, а не скриншотом, плюс ссылка на PR или строку кода.
- **Решение получено** — нажмите **Mark as answer** под ответом, который помог. Нашли решение сами — опишите его ответом в треде и отметьте его.

### 10.2. Сдача проекта

Сдавать можно, когда:

- все пункты `docs/PLAN.md` отмечены `[x]`, все PR влиты, открытых PR нет;
- CI на `main` зелёный;
- пройден [чеклист перед сдачей](#13-чеклист-перед-сдачей).

Создайте тред в **Q&A**:

- **Заголовок:**

  ```text
  [Сдача проекта] Фамилия Имя — https://github.com/<логин>/csharp-workflow-lab-<фамилия>
  ```

- **Текст:**

  ```markdown
  **Репозиторий:** https://github.com/<логин>/csharp-workflow-lab-<фамилия>
  **Бронь темы:** <ссылка на тред [Бронь темы]>
  **Проект:** <название>

  ### Pull Request'ы
  - Этап 0, план: <ссылка>
  - Этап 1, <название>: <ссылка>
  - ...

  ### Тесты
  `dotnet test`: <число> тестов, все зелёные.

  ### Самопроверка
  - [ ] Все пункты docs/PLAN.md отмечены [x]
  - [ ] Все PR влиты через merge commit, прямых коммитов в main нет
  - [ ] Сборка: 0 ошибок, 0 предупреждений
  - [ ] README заменён описанием проекта с картой возможностей C#
  ```

**Что дальше.** Преподаватель проверит проект и ответит в треде: либо замечаниями на доработку, либо итоговыми баллами. Доработки делаются новым PR из ветки `fix/...` по тем же правилам, после этого ответьте в треде. Когда преподаватель опубликует итоговое сообщение с баллами, нажмите **Mark as answer** под ним. На этом сдача завершена.

---

## 11. Шпаргалка по веткам и коммитам

**Ветки** — латиницей, строчными буквами, слова через дефис:

| Префикс | Когда | Примеры |
|---|---|---|
| `docs/` | План, README, документация | `docs/project-plan`, `docs/readme` |
| `feature/` | Этап плана, новая функциональность | `feature/domain-models`, `feature/linq-iterators`, `feature/unit-tests` |
| `fix/` | Исправление вне этапа, доработка после сдачи | `fix/empty-input-crash` |

**Сообщения коммитов** — в стиле [Conventional Commits](https://www.conventionalcommits.org/ru/v1.0.0/): `тип(область): что сделано`.

| Тип | Когда | Пример |
|---|---|---|
| `feat` | Новая функциональность | `feat(services): событие BudgetLimitExceeded` |
| `fix` | Исправление ошибки | `fix(storage): закрывать файл при ошибке разбора` |
| `test` | Тесты | `test(domain): граничные случаи для Money` |
| `refactor` | Улучшение кода без изменения поведения | `refactor(repo): вынести IRepository<T> в Abstractions` |
| `docs` | План, README, комментарии | `docs(plan): отметить этап 2 выполненным` |
| `chore` | Настройки, зависимости | `chore(tests): перейти на NUnit` |

Один коммит — одно логическое изменение. Сообщения `fix`, `upd`, `123`, `asdf` и коммит «всё сразу» снижают баллы.

**Полезные команды:**

| Задача | Команда |
|---|---|
| Где я и что изменено | `git status` |
| История с ветками | `git log --oneline --graph --all` |
| Подтянуть свежую `main` в свою ветку | `git fetch origin`, затем `git merge origin/main` |
| Отменить незакоммиченные изменения в файле | `git restore <файл>` |
| Посмотреть изменения перед коммитом | `git diff` |

---

## 12. Оценивание

Подробные критерии, способ проверки и шкала — в [`docs/GRADING.md`](docs/GRADING.md).

| Блок | Баллы |
|---|---:|
| A. Git и GitHub Flow | 4 |
| B. Возможности C# и .NET 10 | 10 |
| C. Модульные тесты | 3 |
| D. Code Review, Discussions и документация | 3 |
| **Итого** | **20** |

**Грубые нарушения, при которых баллы аннулируются** (полный список — в `GRADING.md`):

- плагиат или невозможность объяснить собственный код;
- фальсификация ревью или соавторства;
- проект не собирается на чистом клоне;
- нарушение стоп-фактора, прямые коммиты в `main`, force-push в `main`: обнуляется блок A;
- фиктивные тесты: обнуляется блок C;
- отключение Nullable или подавление его предупреждений: обнуляется критерий B1.

---

## 13. Чеклист перед сдачей

**Процесс**

- [ ] Бронь темы утверждена, отмечена **Mark as answer**.
- [ ] Репозиторий создан из шаблона (`generated from`), публичный, `sa-teach` в Collaborators.
- [ ] Ruleset `protect-main` активен, bypass list пуст, разрешён только merge commit.
- [ ] PR с планом влит **до** первого коммита с кодом.
- [ ] Каждый этап — отдельная ветка и PR, все влиты через **Create a merge commit**.
- [ ] В каждом feature-PR есть отдельный коммит с отметкой `[x]` в `docs/PLAN.md`.
- [ ] На все комментарии ревью есть ответы, обсуждения закрыты.

**Код**

- [ ] `dotnet build`: 0 ошибок, 0 предупреждений. CI на `main` зелёный.
- [ ] Нет `#nullable disable`, `#pragma warning disable`, необоснованных `!`.
- [ ] Есть `record`, `struct`, `enum`, `interface`, 2+ перегрузки, собственный generic с `where`.
- [ ] Собственное `event`, подписка лямбдой, метод с параметром-делегатом.
- [ ] 3+ LINQ-запроса (фильтрация, сортировка, группировка, агрегация) и свой итератор `yield return`.
- [ ] Иерархия собственных исключений; ошибки ввода и файлов обработаны; программа не падает на плохом вводе.
- [ ] Свой `IDisposable`-класс для работы с файлом, используется через `using`.

**Тесты и документация**

- [ ] `dotnet test`: 10+ осмысленных тестов, все зелёные; есть границы, исключения, событие, итератор, IDisposable.
- [ ] README заменён описанием проекта с картой возможностей C# и ссылками на файлы.
- [ ] Тред `[Сдача проекта]` создан по шаблону.

---

## 14. Частые проблемы (FAQ)

<details>
<summary><b>push отклонён: <code>GH013: Repository rule violations</code></b></summary>

Вы отправляете коммиты прямо в `main`, а она защищена. Так и задумано. Перенесите коммиты в ветку. Сначала закоммитьте все изменения: `git reset --hard` удаляет незакоммиченную работу.

```bash
git switch -c feature/<название-этапа>
```

```bash
git push -u origin feature/<название-этапа>
```

```bash
git switch main
```

```bash
git reset --hard origin/main
```

Новая ветка забрала ваши коммиты, а локальная `main` вернулась к состоянию GitHub. Откройте PR из новой ветки.

</details>

<details>
<summary><b>Не получается назначить sa-teach ревьюером</b></summary>

Преподаватель ещё не принял приглашение. Проверьте **Settings** → **Collaborators**: статус должен смениться с *Pending invite* на обычный. Если приглашение висит долго, напишите в Discussions.

</details>

<details>
<summary><b>После Commit suggestion не получается сделать push</b></summary>

На GitHub в вашей ветке появился коммит, которого нет у вас локально. Подтяните его, при необходимости разрешите конфликт и отправьте снова:

```bash
git pull
```

```bash
git push
```

</details>

<details>
<summary><b>main ушла вперёд, в PR конфликт или «This branch is out-of-date»</b></summary>

Влейте свежую `main` в свою ветку (merge, а **не** rebase + force-push: так не ломается ревью):

```bash
git switch feature/<ваша-ветка>
```

```bash
git fetch origin
```

```bash
git merge origin/main
```

Разрешите конфликты, если они есть (`git status` покажет файлы), затем закоммитьте и отправьте:

```bash
git push
```

Можно и кнопкой **Update branch** в PR: выберите **Update with merge commit**.

</details>

<details>
<summary><b>Тесты не видят мои классы</b></summary>

- Класс должен быть `public` (по умолчанию классы `internal`). Альтернатива — добавить в `src/WorkflowLabApp/WorkflowLabApp.csproj` строку `<InternalsVisibleTo Include="WorkflowLabApp.Tests" />` внутри `<ItemGroup>`.
- Добавьте `using` нужного пространства имён в файл теста, например `using WorkflowLabApp.Domain;`.
- Проверьте, что в `tests/WorkflowLabApp.Tests/WorkflowLabApp.Tests.csproj` есть `<ProjectReference ... WorkflowLabApp.csproj />`.

</details>

<details>
<summary><b>Забыл добавить Co-authored-by</b></summary>

- Коммит **ещё не отправлен** — исправьте сообщение: `git commit --amend` (откроется редактор, добавьте пустую строку и трейлер).
- Коммит **уже отправлен** — не переписывайте историю. Напишите в PR комментарий, что правка сделана по итогам консультации, и не забывайте трейлер в следующий раз.

</details>

<details>
<summary><b>Нет кнопки Mark as answer</b></summary>

- Кнопка есть только в категории **Q&A** и только у ответов (комментариев), а не у самого вопроса.
- Нажать её может автор треда. Проверьте, что вы вошли в свой аккаунт.
- Если тред создан не в той категории, попросите преподавателя перенести его.

</details>

<details>
<summary><b>Хочу NUnit вместо xUnit</b></summary>

Сделайте это отдельным PR в начале разработки, например в ветке `feature/test-framework`:

```bash
cd tests/WorkflowLabApp.Tests
```

```bash
dotnet remove package xunit
```

```bash
dotnet remove package xunit.runner.visualstudio
```

```bash
dotnet add package NUnit
```

```bash
dotnet add package NUnit3TestAdapter
```

```bash
dotnet add package NUnit.Analyzers
```

В `WorkflowLabApp.Tests.csproj` замените `<Using Include="Xunit" />` на `<Using Include="NUnit.Framework" />`, удалите `UnitTest1.cs`. Атрибуты: `[Test]` вместо `[Fact]`, `[TestCase(...)]` вместо `[Theory]` + `[InlineData(...)]`.

</details>

<details>
<summary><b>dotnet не находит .NET 10</b></summary>

Выполните `dotnet --list-sdks`. Если строки `10.0.…` нет, установите .NET 10 SDK: <https://dotnet.microsoft.com/download/dotnet/10.0>. После установки перезапустите терминал и IDE.

</details>

<details>
<summary><b>Кто нажимает Merge?</b></summary>

PR с планом (этап 2) вливает преподаватель. PR этапов разработки можете влить вы сами после **Approve**, всегда через **Create a merge commit**. Если преподаватель влил PR сам, просто обновите локальную `main`.

</details>

<details>
<summary><b>Можно ли пользоваться ИИ-ассистентами и примерами из интернета?</b></summary>

Вы отвечаете за каждую строку своего проекта. Преподаватель может попросить объяснить любой фрагмент кода в PR, в Discussions или устно. Если автор не может объяснить ключевые части своего решения, проект не засчитывается (см. `GRADING.md`). Заимствованный фрагмент помечайте комментарием со ссылкой на источник.

</details>

---

Удачи! Аккуратный процесс — такой же профессиональный навык, как чистый код, и он пригодится уже на первой работе. Вопросы — в [Discussions](https://github.com/ithub-csharp-2026-autumn/course-hub/discussions).

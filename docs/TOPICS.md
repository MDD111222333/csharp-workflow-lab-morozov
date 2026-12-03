# 20 вариантов темы итогового проекта

## Правила выбора

- **Одна тема — один студент.** Тема закрепляется за вами, когда бронь в Discussions утверждена и отмечена ✅ Answered. Приоритет у более раннего треда.
- **Можно предложить свою тему**, если в неё органично ложатся все требования из README (раздел 5). Преподаватель может попросить доработать идею.
- Название, детали и набор сценариев можно адаптировать. Таблицы ниже — **идеи**, а не готовое ТЗ: конкретные типы и методы вы проектируете сами в брони и в `docs/PLAN.md`.
- «★ Усложнение» необязательно, но делает проект интереснее и помогает получить максимум за архитектуру.

## Что общее для всех тем

Эти возможности одинаково подходят любой теме, поэтому в карточках не повторяются:

- **`interface` + обобщения:** `IEntity`, `IRepository<T> where T : class, IEntity`, `InMemoryRepository<T>`, `IValidator<T> where T : notnull`, `IReportWriter`.
- **Перегрузки:** `Find(Guid id)` / `Find(string name)`; полный и короткий конструктор через `: this(...)`; `Money.From(decimal)` / `Money.Parse(string)`; операторы для `struct`.
- **Делегаты:** `Find(Func<T, bool> predicate)`, `Sort(Comparison<T> comparison)`, обработчики событий лямбдами в `Program.cs`.
- **Ввод и файлы:** `TryParse` для ввода, обработка `FileNotFoundException`, `UnauthorizedAccessException`, `IOException`.

> ⚠️ Не называйте свои типы так же, как типы из пространств имён, подключённых через `ImplicitUsings`: `Task`, `TaskStatus`, `HttpMethod`, `File`, `Path`, `Timer`, `Monitor`, `Index`. Иначе получите ошибки неоднозначности. Поэтому ниже, например, `WorkItemStatus` вместо `TaskStatus`.

## Сводная таблица

| № | Тема | Ключевая `struct` | Ключевое событие |
|---:|---|---|---|
| 1 | [«Кошелёк» — личные финансы](#1-кошелёк--учёт-личных-финансов) | `Money` | `BudgetLimitExceeded` |
| 2 | [«Библиотека» — каталог и выдача книг](#2-библиотека--каталог-и-выдача-книг) | `Isbn` | `LoanOverdue` |
| 3 | [«Склад» — учёт товаров](#3-склад--учёт-товаров-и-остатков) | `Quantity` | `LowStock` |
| 4 | [«Kanban» — трекер задач команды](#4-kanban--трекер-задач-команды) | `StoryPoints` | `WipLimitExceeded` |
| 5 | [«Кинозал» — бронирование мест](#5-кинозал--бронирование-мест-в-кинотеатре) | `Seat` | `ScreeningSoldOut` |
| 6 | [«Отель» — бронирование номеров](#6-отель--бронирование-номеров) | `DateRange` | `OverbookingAttempted` |
| 7 | [«Каршеринг» — аренда автомобилей](#7-каршеринг--аренда-автомобилей) | `GeoPoint` | `FuelLow` |
| 8 | [«Электронный журнал» — успеваемость](#8-электронный-журнал--успеваемость-студентов) | `Grade` | `LowPerformanceDetected` |
| 9 | [«Кухня ресторана» — заказы](#9-кухня-ресторана--приём-и-выполнение-заказов) | `CookingTime` | `OrderDelayed` |
| 10 | [«Метеостанция» — журнал измерений](#10-метеостанция--журнал-измерений-датчиков) | `Temperature` | `ThresholdExceeded` |
| 11 | [«Курьер» — служба доставки](#11-курьер--служба-доставки) | `Weight` | `DeliveryLate` |
| 12 | [«Приют» — пристройство животных](#12-приют--пристройство-животных) | `Age` | `AnimalReadyForAdoption` |
| 13 | [«Турнир» — спортивная лига](#13-турнир--спортивная-лига) | `Score` | `LeaderChanged` |
| 14 | [«Парковка» — платная парковка](#14-парковка--платная-парковка) | `ParkingSpot` | `ParkingFull` |
| 15 | [«Helpdesk» — заявки техподдержки](#15-helpdesk--заявки-техподдержки) | `SlaTimer` | `SlaBreached` |
| 16 | [«Медиатека» — треки и плейлисты](#16-медиатека--треки-и-плейлисты) | `TrackLength` | `PlaylistChanged` |
| 17 | [«Анализатор логов» — журналы веб-сервера](#17-анализатор-логов--журналы-веб-сервера) | `HttpStatus` | `ErrorSpikeDetected` |
| 18 | [«Фитнес-дневник» — тренировки](#18-фитнес-дневник--тренировки-и-прогресс) | `Weight` | `PersonalRecordSet` |
| 19 | [«Аптека» — сроки годности](#19-аптека--учёт-лекарств-и-сроков-годности) | `Dosage` | `BatchExpiringSoon` |
| 20 | [«Портфель инвестора» — сделки и котировки](#20-портфель-инвестора--сделки-и-котировки) | `Money` | `PriceAlertTriggered` |

---

### 1. «Кошелёк» — учёт личных финансов

Пользователь ведёт доходы и расходы по категориям, задаёт месячные лимиты и смотрит отчёты.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Money`: сумма и валюта; операторы `+`, `-`, сравнение; сложение разных валют запрещено |
| `record` | `Transaction(Guid Id, DateOnly Date, Money Amount, TransactionType Type, string Category, string? Note)` |
| `enum` | `TransactionType { Income, Expense }`, `Currency { Rub, Usd, Eur }` |
| `event` | `BudgetLimitExceeded`: расходы по категории за месяц превысили лимит |
| `yield return` | `ReadStatement(path)`: ленивое построчное чтение CSV-выписки с пропуском битых строк |
| LINQ | Расходы по категориям за месяц, топ-5 трат, сальдо по месяцам, средний чек |
| Исключения | `CurrencyMismatchException`, `BudgetNotFoundException`, `InvalidTransactionException` |
| `IDisposable` | `TransactionJournal`: дозапись операций в файл журнала через `StreamWriter` |

★ **Усложнение:** импорт выписки с отчётом об ошибочных строках (номер строки и причина).

### 2. «Библиотека» — каталог и выдача книг

Библиотекарь ведёт каталог, выдаёт и принимает книги, следит за просрочками.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Isbn`: проверка формата и контрольной цифры ISBN-13; `LoanPeriod` (дата выдачи, срок) |
| `record` | `Book(Isbn Isbn, string Title, string Author, int Year)`, `Loan(Guid Id, Isbn Isbn, string ReaderId, LoanPeriod Period)` |
| `enum` | `CopyStatus { Available, Loaned, Reserved, Lost }` |
| `event` | `LoanOverdue` при проверке просрочек, `BookReturned` при возврате |
| `yield return` | `OverdueLoans(DateOnly today)`: ленивый обход просроченных выдач; постраничный вывод каталога |
| LINQ | Популярные авторы, должники и число дней просрочки, книги по десятилетиям |
| Исключения | `BookNotAvailableException`, `LoanLimitExceededException`, `InvalidIsbnException` |
| `IDisposable` | `LoanReportWriter`: отчёт о выдачах в файл |

★ **Усложнение:** очередь резервирования книги, при возврате книга уходит первому в очереди.

### 3. «Склад» — учёт товаров и остатков

Кладовщик оформляет приход, отгрузку и списание, видит остатки и товары, которые пора заказать.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Quantity`: значение и единица измерения (шт, кг), отрицательный остаток невозможен; `Sku` |
| `record` | `Product(Sku Sku, string Name, string Category, decimal Price, Quantity MinStock)`, `StockMovement(...)` |
| `enum` | `MovementType { Receipt, Shipment, WriteOff }`, `UnitOfMeasure { Piece, Kilogram, Liter }` |
| `event` | `LowStock`: остаток опустился ниже минимального |
| `yield return` | `ReadWaybill(path)`: построчное чтение накладной; `ProductsBelowMinimum()` |
| LINQ | Остатки по категориям, стоимость склада, товары без движения 30 дней |
| Исключения | `InsufficientStockException`, `UnknownSkuException`, `UnitMismatchException` |
| `IDisposable` | `InventoryAuditLog`: журнал движений в файл |

★ **Усложнение:** инвентаризация — сравнение фактических остатков из файла с учётными.

### 4. «Kanban» — трекер задач команды

Команда ведёт доску задач с колонками, WIP-лимитами и историей переходов.

| Возможность | Идея реализации |
|---|---|
| `struct` | `StoryPoints`: допустимы только 1, 2, 3, 5, 8, 13 |
| `record` | `WorkItem(Guid Id, string Title, Priority Priority, StoryPoints Points, string? Assignee)`, `StatusChange(...)` |
| `enum` | `WorkItemStatus { Backlog, InProgress, Review, Done }`, `Priority { Low, Medium, High, Critical }` |
| `event` | `WorkItemMoved` при смене колонки, `WipLimitExceeded` при превышении лимита |
| `yield return` | `History(Guid id)`: история переходов задачи; обход доски по колонкам |
| LINQ | Нагрузка по исполнителям (сумма StoryPoints), просроченные задачи, скорость команды |
| Исключения | `InvalidStatusTransitionException` (нельзя из Backlog сразу в Done), `WipLimitException` |
| `IDisposable` | `BoardExporter`: экспорт доски в Markdown-файл |

★ **Усложнение:** таблица допустимых переходов статусов (конечный автомат).

### 5. «Кинозал» — бронирование мест в кинотеатре

Кассир создаёт сеансы, продаёт и бронирует места, смотрит заполняемость.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Seat`: ряд и место, `ToString()` в виде «Р5 М12» |
| `record` | `Screening(Guid Id, string Movie, DateTime Start, int Hall)`, `Booking(Guid Id, Guid ScreeningId, Seat Seat, ...)` |
| `enum` | `SeatCategory { Standard, Vip, Accessible }`, `BookingStatus { Reserved, Paid, Cancelled }` |
| `event` | `SeatsBooked`, `ScreeningSoldOut` |
| `yield return` | `FreeSeats(Guid screeningId)`: обход схемы зала; поиск N свободных мест рядом |
| LINQ | Заполняемость сеансов в процентах, выручка по фильмам, популярные ряды |
| Исключения | `SeatAlreadyTakenException`, `ScreeningAlreadyStartedException` |
| `IDisposable` | `TicketPrinter`: печать билетов в текстовый файл |

★ **Усложнение:** схема зала в консоли символами (свободно / занято / VIP).

### 6. «Отель» — бронирование номеров

Администратор бронирует номера на даты, заселяет и выселяет гостей, выставляет счета.

| Возможность | Идея реализации |
|---|---|
| `struct` | `DateRange`: заезд и выезд, число ночей, метод `Overlaps(DateRange other)` |
| `record` | `Room(int Number, RoomType Type, decimal PricePerNight)`, `Reservation(Guid Id, int Room, string Guest, DateRange Stay)` |
| `enum` | `RoomType { Single, Double, Suite }`, `ReservationStatus { Booked, CheckedIn, CheckedOut, Cancelled }` |
| `event` | `ReservationCreated`, `OverbookingAttempted` |
| `yield return` | `EachNight(DateRange range)`: перебор ночей; свободные номера на заданные даты |
| LINQ | Загрузка по дням, выручка по типам номеров, постоянные гости |
| Исключения | `RoomUnavailableException`, `InvalidDateRangeException` |
| `IDisposable` | `InvoiceWriter`: счёт гостю в файл |

★ **Усложнение:** сезонные цены — стоимость ночи зависит от даты.

### 7. «Каршеринг» — аренда автомобилей

Оператор управляет автопарком, клиенты бронируют машины, система считает стоимость поездок.

| Возможность | Идея реализации |
|---|---|
| `struct` | `GeoPoint`: широта и долгота, `DistanceTo(GeoPoint other)` |
| `record` | `Car(string Plate, CarClass Class, GeoPoint Location, int FuelPercent)`, `Trip(Guid Id, string Plate, DateTime Start, DateTime? End)` |
| `enum` | `CarClass { Economy, Comfort, Business }`, `CarState { Free, Booked, InTrip, Service }` |
| `event` | `TripFinished`, `FuelLow` |
| `yield return` | `NearestCars(GeoPoint point, double radiusKm)`: ленивый поиск в радиусе; чтение GPS-трека из файла |
| LINQ | Выручка по классам, активные клиенты, машины, которым пора на ТО |
| Исключения | `CarNotAvailableException`, `DriverNotVerifiedException` |
| `IDisposable` | `TelemetryLogReader`: чтение журнала телеметрии через `StreamReader` |

★ **Усложнение:** поминутный тариф с ночной скидкой.

### 8. «Электронный журнал» — успеваемость студентов

Преподаватель выставляет оценки, смотрит средние баллы и отстающих.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Grade`: значение от 2 до 5 (или от 0 до 100) с проверкой диапазона |
| `record` | `Student(Guid Id, string FullName, string Group)`, `GradeRecord(Guid StudentId, string Subject, Grade Grade, DateOnly Date)` |
| `enum` | `AssessmentType { Homework, Test, Exam }`, `AttendanceStatus { Present, Absent, Excused }` |
| `event` | `LowPerformanceDetected`: средний балл упал ниже порога |
| `yield return` | `StudentsAtRisk()`: ленивый отбор отстающих; чтение оценок из CSV |
| LINQ | Средний балл по группам и предметам, рейтинг, распределение оценок |
| Исключения | `InvalidGradeException`, `StudentNotFoundException` |
| `IDisposable` | `ReportCardWriter`: табель успеваемости в файл |

★ **Усложнение:** веса оценок (экзамен ×2, тест ×1,5).

### 9. «Кухня ресторана» — приём и выполнение заказов

Официанты принимают заказы, кухня их готовит, система следит за временем и стоп-листом.

| Возможность | Идея реализации |
|---|---|
| `struct` | `CookingTime` (минуты, сложение), `Money` |
| `record` | `MenuItem(string Code, string Name, Money Price, CookingTime Time, DishCategory Category)`, `OrderLine(...)` |
| `enum` | `OrderStatus { Accepted, Cooking, Ready, Served, Cancelled }`, `DishCategory` |
| `event` | `OrderReady`, `OrderDelayed` (готовится дольше нормы) |
| `yield return` | `KitchenQueue()`: очередь заказов по приоритету; чтение меню из файла |
| LINQ | Выручка по официантам, топ блюд, средний чек, среднее время приготовления |
| Исключения | `DishUnavailableException` (блюдо в стоп-листе), `OrderAlreadyServedException` |
| `IDisposable` | `ReceiptPrinter`: печать чека в файл |

★ **Усложнение:** стоп-лист обновляется автоматически при нехватке ингредиентов.

### 10. «Метеостанция» — журнал измерений датчиков

Станция собирает показания датчиков, предупреждает об опасных значениях и строит сводки.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Temperature`: градусы Цельсия, `ToFahrenheit()`, операторы сравнения |
| `record` | `Reading(string SensorId, DateTime Timestamp, Temperature Temperature, double Humidity, double Pressure)` |
| `enum` | `SensorType { Temperature, Humidity, Pressure }`, `AlertLevel { Normal, Warning, Danger }` |
| `event` | `ThresholdExceeded`: заморозок, жара, резкое падение давления |
| `yield return` | `ReadSensorLog(path)`: потоковое чтение большого журнала; `MovingAverage(int window)` |
| LINQ | Минимум, максимум, среднее по суткам; аномальные значения; самые холодные дни |
| Исключения | `SensorDataCorruptedException` (с номером строки), `UnknownSensorException` |
| `IDisposable` | `SensorLogReader`: чтение журнала через `StreamReader` |

★ **Усложнение:** генератор тестовых данных с выбросами для проверки аналитики.

### 11. «Курьер» — служба доставки

Диспетчер принимает посылки, распределяет их по курьерам и отслеживает доставку.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Weight` (кг, не меньше нуля), `GeoPoint` |
| `record` | `Parcel(string TrackingNumber, Weight Weight, GeoPoint Destination, string Recipient)`, `DeliveryRoute(...)` |
| `enum` | `ParcelStatus { Created, InTransit, Delivered, Returned }` |
| `event` | `ParcelStatusChanged`, `DeliveryLate` |
| `yield return` | `RouteStops(DeliveryRoute route)`: обход точек маршрута; `TrackingHistory(string trackingNumber)` |
| LINQ | Доставки по курьерам, доля опозданий, средний вес по районам |
| Исключения | `OverweightException`, `InvalidTrackingNumberException` |
| `IDisposable` | `WaybillWriter`: путевой лист курьера в файл |

★ **Усложнение:** жадный маршрут «следующая — ближайшая точка».

### 12. «Приют» — пристройство животных

Волонтёры ведут учёт животных, карантина, прививок и заявок на пристройство.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Age`: годы и месяцы, сравнение; `Weight` |
| `record` | `Animal(Guid Id, string Name, Species Species, Age Age, DateOnly ArrivedOn)`, `AdoptionRequest(...)` |
| `enum` | `Species { Dog, Cat, Other }`, `AnimalStatus { Arrived, Quarantine, Available, Adopted }` |
| `event` | `AnimalReadyForAdoption` (окончен карантин), `AdoptionApproved` |
| `yield return` | `AvailableAnimals(int pageSize)`: постраничный каталог; `VaccinationSchedule(Animal animal)` |
| LINQ | Животные по видам и возрасту, среднее время до пристройства, долгожители приюта |
| Исключения | `AdoptionNotAllowedException` (животное на карантине), `AnimalNotFoundException` |
| `IDisposable` | `AdoptionContractWriter`: договор о пристройстве в файл |

★ **Усложнение:** подбор животного под анкету будущего хозяина с весами критериев.

### 13. «Турнир» — спортивная лига

Организатор составляет календарь, вносит результаты матчей и публикует турнирную таблицу.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Score`: голы хозяев и гостей, свойства `IsDraw`, `Winner` |
| `record` | `Team(Guid Id, string Name, string City)`, `Match(Guid Id, Guid Home, Guid Away, DateOnly Date, Score? Result)` |
| `enum` | `MatchResult { HomeWin, AwayWin, Draw }`, `TournamentStage` |
| `event` | `MatchFinished`, `LeaderChanged` (сменился лидер таблицы) |
| `yield return` | `RoundRobinSchedule(IReadOnlyList<Team> teams)`: генерация календаря «каждый с каждым» |
| LINQ | Турнирная таблица (очки → разница мячей → забитые, `ThenBy`), лучшие атаки и защиты |
| Исключения | `MatchAlreadyPlayedException`, `TeamNotInTournamentException` |
| `IDisposable` | `StandingsExporter`: таблица в CSV-файл |

★ **Усложнение:** при равенстве очков учитываются личные встречи.

### 14. «Парковка» — платная парковка

Шлагбаум фиксирует въезд и выезд, система ищет свободные места и считает оплату.

| Возможность | Идея реализации |
|---|---|
| `struct` | `ParkingSpot` (уровень и номер), `LicensePlate` (проверка формата номера) |
| `record` | `ParkingSession(Guid Id, LicensePlate Plate, ParkingSpot Spot, DateTime EnteredAt, DateTime? LeftAt)` |
| `enum` | `VehicleType { Car, Motorcycle, Truck }`, `SpotType { Regular, Disabled, Electric }` |
| `event` | `ParkingFull`, `LongStayDetected` |
| `yield return` | `FreeSpots(VehicleType type)`: обход уровней; `HourlyCharges(ParkingSession session)` |
| LINQ | Загрузка по часам, выручка за день, постоянные клиенты |
| Исключения | `NoFreeSpotException`, `VehicleNotFoundException`, `InvalidLicensePlateException` |
| `IDisposable` | `GateLog`: журнал въездов и выездов в файл |

★ **Усложнение:** абонементы и бесплатные первые 15 минут.

### 15. «Helpdesk» — заявки техподдержки

Пользователи создают заявки, инженеры их решают, система следит за сроками SLA.

| Возможность | Идея реализации |
|---|---|
| `struct` | `SlaTimer`: время реакции и решения, метод `IsBreached(DateTime now)` |
| `record` | `Ticket(Guid Id, string Title, TicketPriority Priority, DateTime CreatedAt, string? Engineer)`, `TicketComment(...)` |
| `enum` | `TicketPriority { Low, Normal, High, Critical }`, `TicketStatus { New, Assigned, InProgress, Resolved, Closed }` |
| `event` | `SlaBreached`, `TicketEscalated` |
| `yield return` | `TicketsByUrgency()`: очередь заявок; `Timeline(Guid ticketId)`: хронология заявки |
| LINQ | Среднее время решения по инженерам, доля нарушений SLA, проблемные категории |
| Исключения | `TicketClosedException`, `InvalidTicketTransitionException` |
| `IDisposable` | `TicketArchiveWriter`: архив закрытых заявок в файл |

★ **Усложнение:** автоназначение заявки наименее загруженному инженеру.

### 16. «Медиатека» — треки и плейлисты

Пользователь ведёт коллекцию треков, собирает плейлисты и смотрит статистику прослушиваний.

| Возможность | Идея реализации |
|---|---|
| `struct` | `TrackLength` (формат мм:сс, сложение), `Rating` (от 0 до 10) |
| `record` | `Track(Guid Id, string Title, string Artist, Genre Genre, TrackLength Length)`, `Playlist(...)` |
| `enum` | `Genre { Rock, Pop, Jazz, Classical, Electronic }`, `RepeatMode { Off, One, All }` |
| `event` | `PlaylistChanged`, `TrackPlayed` |
| `yield return` | `Shuffle(Playlist playlist, int seed)`: перемешанный поток треков; `Play(RepeatMode mode)` |
| LINQ | Топ по рейтингу в жанре, длительность плейлиста, статистика прослушиваний |
| Исключения | `DuplicateTrackException`, `PlaylistLimitExceededException` |
| `IDisposable` | `M3uPlaylistWriter`: экспорт плейлиста в файл `.m3u` |

★ **Усложнение:** «умный плейлист» по условию `Func<Track, bool>`.

### 17. «Анализатор логов» — журналы веб-сервера

Утилита разбирает большие файлы журналов веб-сервера и строит отчёты.

| Возможность | Идея реализации |
|---|---|
| `struct` | `HttpStatus`: код ответа, свойства `IsSuccess`, `IsClientError`, `IsServerError` |
| `record` | `LogEntry(DateTime Timestamp, string Ip, RequestMethod Method, string Path, HttpStatus Status, TimeSpan Elapsed)` |
| `enum` | `RequestMethod { Get, Post, Put, Delete }`, `Severity { Info, Warning, Error }` |
| `event` | `ErrorSpikeDetected`: больше N ответов 5xx за минуту |
| `yield return` | `ParseLines(path)`: ленивый разбор многомегабайтного файла; `SlidingWindows(TimeSpan size)` |
| LINQ | Топ-10 URL, распределение кодов ответов, самые медленные запросы, активность по часам |
| Исключения | `LogFormatException` (с номером строки), `LogSourceNotFoundException` |
| `IDisposable` | `LogFileReader`: чтение через `StreamReader`; `ReportWriter` для отчёта |

★ **Усложнение:** разбор продолжается при «битых» строках, в конце выводится сводка ошибок.

### 18. «Фитнес-дневник» — тренировки и прогресс

Спортсмен записывает тренировки, отслеживает прогресс и личные рекорды.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Weight` (кг, сложение и сравнение), `Pace` (мин/км) |
| `record` | `Workout(Guid Id, DateOnly Date, WorkoutType Type, IReadOnlyList<ExerciseSet> Sets)`, `ExerciseSet(string Exercise, int Reps, Weight Weight)` |
| `enum` | `WorkoutType { Strength, Cardio, Stretching }`, `MuscleGroup` |
| `event` | `PersonalRecordSet`: новый личный рекорд в упражнении |
| `yield return` | `WeeklyPlan(DateOnly start)`: генерация плана по дням; тренировки за период |
| LINQ | Тоннаж по неделям, прогресс по упражнению, частота нагрузки по группам мышц |
| Исключения | `InvalidWorkoutException`, `ExerciseNotFoundException` |
| `IDisposable` | `WorkoutLogWriter`: дневник тренировок в файл |

★ **Усложнение:** расчёт одноповторного максимума (1ПМ) по формуле Эпли.

### 19. «Аптека» — учёт лекарств и сроков годности

Фармацевт принимает партии, отпускает препараты, следит за сроками годности.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Dosage`: количество и единица (мг, мл); `BatchNumber` |
| `record` | `Medicine(string Code, string Name, string ActiveIngredient, DosageForm Form, bool PrescriptionOnly)`, `Batch(BatchNumber Number, string MedicineCode, int Quantity, DateOnly ExpiresOn)` |
| `enum` | `DosageForm { Tablet, Syrup, Injection, Ointment }` |
| `event` | `BatchExpiringSoon`, `StockDepleted` |
| `yield return` | `PickBatchesFefo(string code, int quantity)`: выдача из партий с ближайшим сроком; `ExpiringBatches(int days)` |
| LINQ | Списания по месяцам, остатки по формам выпуска, препараты под заказ |
| Исключения | `PrescriptionRequiredException`, `ExpiredBatchException`, `InsufficientStockException` |
| `IDisposable` | `WriteOffActWriter`: акт списания в файл |

★ **Усложнение:** поиск аналогов по действующему веществу.

### 20. «Портфель инвестора» — сделки и котировки

Инвестор записывает сделки, загружает котировки и смотрит доходность портфеля.

| Возможность | Идея реализации |
|---|---|
| `struct` | `Money`, `Ticker` (1–5 латинских букв в верхнем регистре) |
| `record` | `Trade(Guid Id, Ticker Ticker, TradeSide Side, int Quantity, Money Price, DateTime At)`, `Quote(Ticker Ticker, DateOnly Date, Money Close)` |
| `enum` | `TradeSide { Buy, Sell }`, `AssetClass { Stock, Bond, Fund }` |
| `event` | `PriceAlertTriggered`: цена пересекла заданный порог |
| `yield return` | `ReadQuotes(path)`: поток котировок из CSV; `DailyReturns(IEnumerable<Quote> quotes)` |
| LINQ | Стоимость портфеля, доли по классам активов, лучшие и худшие позиции, прибыль и убыток |
| Исключения | `InsufficientSharesException` (продажа больше, чем есть), `UnknownTickerException` |
| `IDisposable` | `TradeJournal`: журнал сделок в файл |

★ **Усложнение:** средняя цена покупки и учёт по FIFO.

# Правила расчёта стоимости в Megatec

Эталон для сравнения с TravelCore по исходникам Megatec на ревизии `7f89dfe451`.
[Общий путь от загрузки цен до поиска](MEGATEC-CALCULATION-ANALYSIS.md).

Здесь описан расчёт одной услуги в MasterTourService и его вызов из TourSearchApi.
Границы применимости указываются рядом с правилом. Числа в конце документа рассчитаны
вручную по коду. Сверка на работающем стенде с настройками конкретного оператора
ещё предстоит. Ссылки открывают локальную копию в `K:\Work\Megatec`.
Идентификаторы правил и примеров можно использовать в тестах TravelCore.

## 1. Какую сумму сравниваем

**R01.** Для каждой услуги сохраняем различие между четырьмя результатами.
[CostComponentsResult](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/CostComponentsResult.cs#L186) · [GetPrice](file:///K:/Work/Megatec/Source/MasterTourService/Entity.POCO/ManualPOCO/CostParametrs.cs#L512) · [инициализация цен](file:///K:/Work/Megatec/Source/MasterTourService/Entity.POCO/ManualPOCO/CostParametrs.cs#L42)

| Метод | Содержание |
| --- | --- |
| `GetNetto()` | Самостоятельный расчёт закупочной цены, округлённый как стоимость услуги. Требует заполненного результата нетто. |
| `GetPureNetto()` | Сумма пересчитанных в валюту результата полей Netto тех строк, которые выбраны при расчёте брутто. Требует результата брутто. |
| `GetRealBrutto()` | Базовая продажная сумма с учётом изменений дневных цен и Profit, до компонентной наценки, доплат и скидок. |
| `GetTotalBrutto()` | Продажный итог услуги. При отсутствии результата брутто возвращается null. |

В обычном тарифе `GetPrice` читает соответствующее поле. При создании параметров
отсутствующее брутто и Profit получают 0. Подстановки нетто вместо брутто здесь нет.
Нужно различать нулевое значение поля, отсутствие подходящей строки и бесплатную услугу.

**R02.** Результат зависит от точки входа.

- [Поиск](file:///K:/Work/Megatec/Source/TourSearchApi/TourSearchLogic/ServiceCalculate/ServiceCostCalculator.cs#L84) считает брутто с гостиничными акциями, проверяет квоту,
  получает доплаты и наценку. В [сборке результата](file:///K:/Work/Megatec/Source/TourSearchApi/TourSearchLogic/ServiceCalculate/ServiceCostComponents.cs#L80)
  используется [конструктор без отдельного расчёта нетто](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/CostComponentsResult.cs#L80).
  Его пустое нетто не доказывает нулевую себестоимость.
- [Расчёт для фильтров](file:///K:/Work/Megatec/Source/TourSearchApi/TourSearchLogic/ServiceCalculate/SearchFilterCalculator.cs#L43) использует упрощённые параметры
  без акций, реальной проверки квоты, наценки и доплат. Результат требует проверки перед продажей.
- [Ветка бронирования](file:///K:/Work/Megatec/Source/MasterTourService/ReservationLogic/Reservation/FixedCommissionCalculateLayer.cs#L290) использует
  [построитель компонентов](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/CostComponentsCalculatorBuilder.cs#L36). Для нетто и брутто
  возможны отдельные формулы. При наличии только формулы брутто
  [поставщик нетто](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/ByCostFailFormulaSumProvider.cs#L17) сначала пробует обычный расчёт нетто,
  затем доступную формулу брутто. Это специальная ветка. Формула итогового брутто
  возвращает готовое значение на шаге R13.

## 2. Какие строки цен участвуют

**R03.** [FilterCosts](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L259) получает кандидатов по классу услуги, коду,
двум подкодам, партнёру и пакету. Состояние проверяется для требуемого вида суммы.
При отсутствии явной даты продажи действует следующая таблица
([состояния](file:///K:/Work/Megatec/Source/MasterTourService/Entity.POCO/Enums/CostOfferState.cs#L1), [проверка](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L295)).

| Состояние ЦБ | Нетто | Брутто |
| --- | --- | --- |
| 0 Новый | Нет | Нет |
| 1 Предактивирован | Только в режиме проверки | Только в режиме проверки |
| 2 Активирован для нетто | Да | Нет |
| 3 Активирован | Да | Да |
| 4 Деактивирован | Нет | Нет |

**R04.** При заданном моменте продажи `t` используются
[даты переходов состояния](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L406). Достаточно одной подходящей ветки.
Во всех ветках должно выполняться `t < закрытие`. Отсутствующий верхний предел
заменяется на DateTime.MaxValue. Начальная дата соответствующей ветки обязательна.

| Ветка | Условие |
| --- | --- |
| Обычная для обеих сумм | Полная активация строго раньше t |
| Дополнительно для нетто | Активация для нетто ≤ t ≤ полная активация |
| Дополнительно в режиме проверки | Предактивация ≤ t, t ≤ полная активация и t ≤ активация для нетто |

В точный момент полной активации обычная ветка ещё закрыта. Передача сегодняшней даты
вместо отсутствующей даты может изменить результат. Для теста сохраняем время.

**R05.** [Условия применимости](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L280) проверяются вместе.

- Период действия должен пересекаться с услугой. Отдельно проверяются дата заезда
  по диапазону заездов и дата продажи по окну продаж. Обе границы окон включены.
  Без явной продажи берётся текущая дата расчёта.
- Глубина продажи равна `(начало услуги − дата продажи.Date).Days`.
  Минимум и максимум включены. Это отдельное условие от окна продаж.
- Для перелёта границы длительности проверяются по TourDays. Для прочих услуг
  сначала проверяется минимум по Days, дальнейшие ограничения зависят от тарифа.
  При Days = 1 исключаются Week и AddNight.
- Если DateBeg отсутствует, требуются начало диапазона заезда и разрешённый день
  недели заезда. При заданном DateBeg маска проверяется для конкретных дат.
  В [проверке маски](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L471) индекс [понедельника равен 0](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/HelperType/CostLogicInfo.cs#L32), воскресенья — 6.
- PaxMin и PaxMax ограничивают общее число туристов, AgeMin и AgeMax — возраст
  текущей группы. Все четыре границы включены. На вход уже переданы возраста.
  Правило вычисления возраста по дате рождения этим методом не определяется.

## 3. Пересечение ценовых блоков

**R06.** [Настройка CostPriority](file:///K:/Work/Megatec/Source/TourSearchApi/TourSearchInjectModules/TourSearchInjectModules.cs#L1702)
задаёт первый критерий. Два специальных режима действуют для Hotel в странах
из CostPriorityCountryKeys. Пустой перечень охватывает все страны.

| Режим | Приоритет |
| --- | --- |
| ByCostOffer, по умолчанию | Сразу общий порядок |
| [BySpo](file:///K:/Work/Megatec/Source/MasterTourService/Entity.Repository/PartialRepository/tbl_Costs/Comparers/CostSortComparerSpo.cs#L20) | Сначала больший COSpoId |
| [ByBrutto](file:///K:/Work/Megatec/Source/MasterTourService/Entity.Repository/PartialRepository/tbl_Costs/Comparers/CostSortComparerBrutto.cs#L19) | Сначала меньшее поле Brutto строки до конвертации, акций и наценок |

При равенстве или вне области специального режима применяется
[общий порядок](file:///K:/Work/Megatec/Source/MasterTourService/Entity.Repository/PartialRepository/tbl_Costs/Comparers/CostSortComparer.cs#L12). Сравнение останавливается на первом различии.
Стрелка вниз означает, что большее значение идёт первым.

1. [Дата приоритета](file:///K:/Work/Megatec/Source/MasterTourService/Entity.Repository/PartialRepository/tbl_Costs/Comparers/CostSortComparer.cs#L138) ↓. Берётся полная активация, при её отсутствии — активация для нетто, иначе DateTime.MinValue.
2. AgeMax ↑, AgeMin ↓, PaxMin ↓, PaxMax ↑.
3. CheckinDateBeg ↓, CheckinDateEnd ↑, DateBeg ↓, DateEnd ↑.
4. LongMin ↓, LongMax ↑, DateSellBeg ↓, DateSellEnd ↑.
5. Числовой ByDay ↑, затем CostId ↓.

Для пустых нижних границ используются минимумы, для верхних — максимумы
соответствующих типов сравнения. Приоритет определяет очередность заполнения
календаря. Несколько блоков могут покрывать разные даты одной услуги.
Приоритет по идентификатору СПО и применение гостиничной акции в R09 — разные операции.

## 4. Календарь и туристы

**R07.** [PackingCostInService](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L538) строит календарь от начала услуги.
Для перелёта всегда одна позиция. Нулевая длительность заменяется единицей,
отрицательная также заменяется единицей вне Hotel и AddHotel. Для Hotel и AddHotel
при первой подходящей строке Day добавляется позиция на дату выезда.
Как только все даты заполнены, перебор останавливается.

| Тариф | Как заполняется календарь |
| --- | --- |
| [AllDay и Day](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L688) | Цена за каждую подходящую позицию в пределах LongMax. Проверяются дата, маска и минимум длительности. Возможна замена AddNight. До заполнения календаря строка может снять Period, если охватывает весь его занятый интервал. Для цен по заезду есть проверка связи с блоком первого дня. |
| [Period](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L774) | Первая занятая позиция получает всю сумму, остальные получают 0 и ссылку на строку. Число позиций ограничено LongMax. Если занято меньше LongMin, для услуги кроме перелёта заполнение этой строкой отменяется. Week защищён от замены периодом. |
| [Week](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L834) | При допустимой длительности и диапазоне минимум семь дней выбираются первые семь подходящих позиций. Цена ставится на самую раннюю, на остальные шесть ставится 0. Повторяется для следующих семёрок. В [GetSevenFreeDay](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L875) нет отдельной проверки непрерывности семи дат. |
| [AddNight](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L652) | Обход с конца до первой занятой позиции другого типа. Нужны дата строго после начала услуги и строго до начала плюс LongMax (по умолчанию 999), допустимый период и день недели. |

[Суммирование](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L917) требует непустого календаря с назначенной строкой на каждой позиции.
Нулевой день оплаченного периода покрыт. Пропущенная ночь делает расчёт недоступным.

**R08.** [По группам возраста](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L170) календарь строится для каждой пары
«возраст, количество». Если среди выбранных строк нет ByPax, метод возвращает
результат за услугу один раз. Иначе цена, комиссионная часть и связанное нетто
каждой группы умножаются на её численность и суммируются. При неуспехе расчёта
требуемой группы метод возвращает null. Смешанные ByPax и цены за номер требуют
отдельного теста с сохранением порядка групп из-за раннего возврата.

## 5. Гостиничные акции

**R09.** В [расчёте услуги](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L178) при включённом флаге и классе Hotel
акции меняют дневные цены после выбора строк, до суммирования и конвертации.
[Подбор](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L587) учитывает период, фактически выбранные блоки,
отель, размещение и питание. Кандидаты идут по убыванию даты активации, затем ключа.
Проверяются [применимость и пересечения](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L504)
и [совместимость](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L257). Учитываются уже обработанные даты и ключи.
Для [явно связанных акций](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L670) в ветке ByNameOrStockNumber
порядок группы — PayStay, EarlyBird, KickBack, внутри каждого типа по возрастанию
даты активации. Этот порядок относится именно к данной ветке.

| Акция | Действие |
| --- | --- |
| [PayStay](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/PayStayToCostsApplying.cs#L53) | Проверяются границы числа ночей. Варианты [выбора стоимости](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/PayStayToCostsApplying.cs#L277) включают первые, последние, средние по цене, самые дорогие или дешёвые ночи. [Поправка со знаком](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/PayStayToCostsApplying.cs#L222) записывается на последний день периода. Ночь, по которой определена скидка, может отличаться от даты её записи. |
| [EarlyBird](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/EarlyBirdToCostsApplying.cs#L55) | Глубина бронирования и длительность проверяются включительно. Условия перебираются от большего CheckInFrom. [Уменьшение](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/EarlyBirdToCostsApplying.cs#L246) на процент текущей цены дня или фиксированную величину. |
| [KickBack](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/KickBackToCostsApplying.cs#L219) | Процент прибавляется или вычитается от текущей цены дня. Для фиксированного Minus код сначала вычитает из положительной цены, затем отдельной проверкой прибавляет величину к отрицательному результату. |

Есть отдельная [обработка доплат акций](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L906).
Её результат нужно отделять от доплат тура R11. Полная матрица совместимости,
Upgrade и пересечения акций с несколькими ЦБ требуют контрольных данных.

## 6. Стоимость, валюта и комиссия

**R10.** В [SummResult](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L924) для брутто Profit первой позиции прибавляется
один раз за вызов до конвертации. При расчёте на туриста он попадает под умножение R08.
По каждой позиции конвертируются две величины — исходное Netto строки и текущая
цена позиции с учётом Profit. Если у строки выставлен Discount, конвертированная
цена входит в комиссионную часть C. Сам флаг не вычитает скидку.

Особый случай для проверки — Period и Week. На следующих позициях Price равна 0,
но для связанного нетто код по-прежнему читает Cost.Netto каждой позиции.
Поэтому GetPureNetto нельзя восстанавливать из общей суммы брутто или числа оплат.

- [Поиск курса](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ExchangeCost.cs#L100) сначала запрашивает прямую пару. Если у найденной записи
  Course пуст, используется 1. Если записи нет, берётся обратная пара с положительным
  курсом и вычисляется `1 / обратный курс`.
- [Пересчёт по коду](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ExchangeCost.cs#L201) и [по ID](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ExchangeCost.cs#L281) выполняется на календарную дату
  продажи или расчёта. Сумма делится на найденный курс. Одинаковые валюты сохраняют
  исходные суммы. Для пары нулей поиск курса не нужен.
- В обычной парной перегрузке нулевой курс даёт пару нулей, отсутствующий курс
  даёт nullable-результаты. [Другая реализация](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ExchangeCostWithoutRealCourses.cs#L42)
  при отсутствии курса бросает InvalidRealCoursesException. Поведение при ошибке
  нужно сверять с конкретной регистрацией калькулятора.

**R11.** [Доплаты тура](file:///K:/Work/Megatec/Source/MasterTourService/AddCostLogic/AddCostLogic/GetServiceAddCosts.cs#L293) подбираются
по туру, классу, городу, коду, подкодам, партнёру, дате начала тура, длительности,
питанию и при задании по классу доплаты. Для ряда признаков 0 означает любой.
Удалённый перелёт использует параметры базового рейса.
[Внутри каждого непустого ACNId](file:///K:/Work/Megatec/Source/MasterTourService/AddCostLogic/AddCostLogic/GetServiceAddCosts.cs#L263)
берётся одна запись с самой поздней CreateDate, затем с наибольшим Id.
Разные классы суммируются.

[Сумма строки](file:///K:/Work/Megatec/Source/MasterTourService/AddCostLogic/AddCostLogic/GetServiceAddCosts.cs#L222) равна Value × множитель длительности × множитель количества.

- При IsDay = true первый множитель равен 1. При false используются ServiceDays
  либо TourDays в зависимости от isDuration. Отсутствующее TourDays здесь даёт 0.
- Для Service второй множитель равен 1, для AdultAndChild — internalMainCount,
  иначе Men. Для [отеля](file:///K:/Work/Megatec/Source/MasterTourService/AddCostLogic/AddCostLogic/GetServiceAddCosts.cs#L116) internalMainCount
  берётся из RealPlaces размещения, при пустом или нулевом значении используется 1.
- [IsCommission](file:///K:/Work/Megatec/Source/MasterTourService/AddCostLogic/AddCostLogic/GetServiceAddCosts.cs#L171) разделяет две суммы.
  Валюта берётся из первой строки с заданным Rate. На этом шаге нет нормализации
  каждой доплаты в отдельности. Примеры ниже используют одну валюту.

**R12.** [Наценка](file:///K:/Work/Megatec/Source/MasterTourService/TourMarginLogic/GetTourMargin.cs#L68) сначала ищется для тура.
Если найденное правило ссылается на пакет (FromPacket = 1) и OnlyInTour выключен,
выполняется поиск для пакета. При отсутствии итогового правила наценка равна 0.
[Порядок отбора](file:///K:/Work/Megatec/Source/MasterTourService/TourMarginLogic/GetTourMargin.cs#L122) — конкретный класс услуги перед общим
(SVKey = 0), наличие ограничений длительности, затем более позднее начало действия.
Проверяются отсутствие удаления, окна продажи и заезда, день недели (1–7)
и при заданном списке длительностей значение TourDuration − 1. Берётся первое совпадение.
MarginType = 1 ограничивает наценку комиссионной частью.

## 7. Итоговое брутто услуги

**R13.** [Компонентный калькулятор](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/ComponentBruttoSumCalculator.cs#L28)
сразу возвращает Price готовой формулы итогового брутто, если она передана.
В стандартной ветке все суммы ниже выражены в одной валюте.

| Обозначение | Значение |
| --- | --- |
| B, C | Базовое брутто и входящая в него комиссионная часть |
| Ac, An | Комиссионные и некомиссионные доплаты до наценки |
| m, d, p | Наценка, процентная скидка партнёра и промоскидка в долях единицы |
| R | Округление услуги из R14 |

```text
M = (CommissionOnly ? C : B) × m
A = Ac × (1 + m) + An × (CommissionOnly ? 1 : 1 + m)
K = (C + Ac) × (1 + m)
D = R(K × d)
P = R(K × p)
Итого = R(B + M + A − D − P)
```

[Наценка M](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/TourMarginSumCalculator.cs#L10) и [доплаты A](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/ComponentAddCostsSumCalculator.cs#L12)
зависят от CommissionOnly. Обе [скидки](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/ComponentDiscountSumCalculator.cs#L13)
берутся от одной базы K и округляются независимо. Непроцентная скидка в этом
калькуляторе даёт 0. Отсюда нельзя вывести правила фиксированных комиссий всей системы.

В [низкоуровневом расчёте](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/ServiceCost.cs#L994) есть собственные параметры наценки и скидки.
[Поставщик базовой суммы](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Calculating/ByCostSumProvider.cs#L25) и [поиск](file:///K:/Work/Megatec/Source/TourSearchApi/TourSearchLogic/ServiceCalculate/ServiceCostCalculator.cs#L105)
передают туда нули. При воспроизведении этих вызовов наценка применяется один раз.

**R14.** Функции [RoundServiceCost](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/HelperType/CostLogicInfo.cs#L108) и
[RoundTotalPrice](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/HelperType/CostLogicInfo.cs#L42) имеют разные настройки.

| Настройка | Услуга | Общая цена |
| --- | --- | --- |
| Service | Вверх до целого | Вверх до целого |
| Price | Усечь до сотых | Вверх до целого |
| ServiceMath | До целого, половины от нуля | Так же |
| ServiceZeroFive | RoundZeroFive | RoundZeroFive |
| PriceZeroFive | Усечь до сотых | RoundZeroFive |
| Остальные | Усечь до сотых | Усечь до сотых |

[RoundZeroFive](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/HelperType/CostLogicInfo.cs#L137) для положительной суммы оставляет целую часть,
если она кратна пяти и дробная часть меньше 0,50. Иначе берётся следующее кратное пяти.
Отдельная функция [RoundDiscount](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/HelperType/CostLogicInfo.cs#L74) при NotWithDisc усекает до сотых,
иначе округляет до целого с половинами от нуля. В R13 для D и P вызывается именно R.

## 8. Перерасчёт на дату продажи

**R15.** Для повторения расчёта фиксируем момент продажи, даты и длительности тура
и услуг, состав туристов, ключи размещения и питания, валюту, режим проверки,
настройки приоритета и округления. Сверяем каждый источник по отдельности.

| Источник | Поведение на дату t |
| --- | --- |
| ЦБ и строки | Переходы по R04, окно продаж и глубина по R05. Сегодняшнее состояние само по себе недостаточно. |
| Акции | Для прошлой даты используется [поиск через SpecialsDbSearcher](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L607). Если дата активации позже t, есть [обращение к истории](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L519) и [проверка изменений активности](file:///K:/Work/Megatec/Source/MasterTourService/CostLogic/Specials/CalculateSpecialsLogic.cs#L1148). |
| Доплаты | [CreateDate ≤ t < DisableDate](file:///K:/Work/Megatec/Source/MasterTourService/AddCostLogic/AddCostLogic/GetServiceAddCosts.cs#L338). Вместо отсутствующего конца здесь подставлено 01.01.2072. Без t проверяется отсутствие DisableDate. |
| Валюта | Используется дата t без времени по R10. |
| Наценка | Окно продаж проверяется на дату t, но [DeleteDate должна быть пустой](file:///K:/Work/Megatec/Source/MasterTourService/TourMarginLogic/GetTourMargin.cs#L128) даже для прошедшей даты. |

Эти проверки не гарантируют воспроизведения выданной ранее цены после правок данных.
Для сверки с оригинальной продажей нужны исходные значения строк, курсов и настроек
либо сохранённая детализация. В частности, важно отличать пересчёт по исторической
дате от чтения зафиксированной суммы бронирования.

## 9. Контрольные примеры

Если не указано иное, валюта одна, тариф подходит по всем ограничениям, Profit,
акции, доплаты, наценки и скидки отсутствуют. R усекает до сотых. Для каждого
примера сравниваем промежуточные величины до сравнения итога.

| ID | Вход | Ожидаемый результат |
| --- | --- | --- |
| T01 · R01–R06 | Одна ночь. Старый активный ЦБ 100/130, новый только для нетто 110/145. У нового дата приоритета позже. ByCostOffer, без даты продажи, два расчёта | Нетто 110, связанное нетто 100, базовое и итоговое брутто 130. Без старого ЦБ продажной строки нет. |
| T02 · R04 | Активация для нетто 01.06, полная 03.06, закрытие 05.06. Все переходы в 10:00 | 01.06 в 10:00 только нетто. 03.06 в 10:00 ещё только нетто, в 10:00:01 обе суммы. 05.06 в 10:00 обе недоступны. |
| T03 · R06 | Отель в подходящей стране. Старый ЦБ Brutto 80, COSpoId 2. Новый Brutto 95, COSpoId 5 | ByCostOffer и BySpo выбирают 95, ByBrutto выбирает 80. При исключении страны из непустого списка ByBrutto выбирает 95. |
| T04 · R07 | Три ночи, AllDay по 100, 100 и 120 из двух ЦБ | 320. Без строки третьей ночи результата нет. Для единой ставки Day 100 на все четыре даты с выездом получается 400. |
| T05 · R07 | Сначала Week 630 на семь дат, затем AddNight 110 на две оставшиеся, LongMax ≥ 9 | 630 + 0 × 6 + 110 × 2 = 850. При Period 630 на первые семь дат итог тот же. |
| T06 · R05, R08 | Два взрослых по 80, ребёнок 11 лет по 50, AgeMax детской строки 11, ByPax | 210. При едином тарифе за номер 170 без ByPax итог 170. |
| T07 · R09 | Ночи 100, 150, 120. PayStay вычитает стоимость одной самой дешёвой ночи | Вычет 100 на последней дате. Дневные цены 100, 150, 20. Итого 270. |
| T08 · R09–R10 | Две ночи по 100, EarlyBird 10% на обе, Profit первой строки 10, прямой курс 2 | (90 + 10 + 90) / 2 = 95. При наличии только обратного курса 0,5 получается 95. |
| T09 · R11 | Один класс, старая ставка 8 и новая 10. IsDay = false, три дня услуги, AdultAndChild, два основных места | 10 × 3 × 2 = 60. При IsDay = true сумма 20. |
| T10 · R13 | B = 1000, C = 600, Ac = 100, An = 50, m = 10%, d = 5%, p = 2% | K = 770, D = 38,50, P = 15,40. Для всей цены M = 100, A = 165, итог 1211,10. При CommissionOnly M = 60, A = 160, итог 1166,10. |
| T11 · R14 | RoundZeroFive для 100,49, 100,50 и 101 | 100, 105 и 105 соответственно. При усечении 101,999 даёт 101,99. |
| T12 · R13–R14 | B = C = 19,99, d = p = 5% | Каждая скидка 0,99. Итог 18,01. Объединение процентов привело бы к 18,00. |

### Что проверить на стенде Megatec

Для каждого случая сохранить версию и настройки, запрос, идентификаторы ЦБ и строк
по датам и возрастам, цены до и после акций, курс, Profit, B, C, Ac, An, M, D, P
и все доступные результаты R01. Для недоступной цены сохранить причину отказа.

В первую очередь сверить T01, T02, T05 и T10. Затем добавить случаи смешанных
тарифов, повторной активации ЦБ, конфликтующих акций, нулевого курса, разных валют
доплат, формул оператора и фиксированной комиссии. Описанные особенности старого
кода требуют явного решения о совместимости перед переносом в TravelCore.

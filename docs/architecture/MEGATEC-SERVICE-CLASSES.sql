-- SQL Server. Только чтение. Числа по всем состояниям и датам, включая историю.
-- Совпадение ID в справочнике ещё не доказывает применимость тарифа.
SELECT s.SV_KEY, s.SV_NAME, s.SV_ISCITY, s.SV_ISSUBCODE1, s.SV_ISSUBCODE2,
       s.SV_IsDuration, s.SV_ISROUTE,
       (SELECT COUNT(*) FROM dbo.CostOffers WHERE CO_SVKey = s.SV_KEY) AS Blocks,
       (SELECT COUNT(*) FROM dbo.ServiceList WHERE SL_SVKEY = s.SV_KEY) AS ListItems,
       (SELECT COUNT(*) FROM dbo.TurService WHERE TS_SVKEY = s.SV_KEY) AS TourItems
FROM dbo.Service AS s
WHERE s.SV_KEY IN (4,5,6,7,8,9,10,12,13)
ORDER BY s.SV_KEY;

WITH Matches AS
(
    SELECT c.*, b.CO_State, b.CO_SVKey, b.CO_PartnerKey,
           CASE CS_SVKEY
               WHEN 4 THEN ED_KEY
               WHEN 7 THEN SH_KEY
               WHEN 8 THEN HD_KEY
               WHEN 9 THEN SH_KEY
               ELSE SL_KEY
           END AS MatchedCode,
           CASE CS_SVKEY
               WHEN 4 THEN TR_KEY
               WHEN 7 THEN CB_KEY
               WHEN 8 THEN HR_KEY
               WHEN 9 THEN CB_KEY
               WHEN 12 THEN FG_Id
               WHEN 13 THEN HAG_ID
               ELSE A1_KEY
           END AS MatchedFirst,
           CASE CS_SVKEY WHEN 7 THEN AC_KEY ELSE A2_KEY END AS MatchedSecond
    FROM dbo.tbl_Costs AS c
    LEFT JOIN dbo.CostOffers AS b ON CS_COID = CO_Id
    LEFT JOIN dbo.ExcurDictionary ON CS_CODE = ED_KEY
    LEFT JOIN dbo.Ship ON CS_CODE = SH_KEY
    LEFT JOIN dbo.HotelDictionary ON CS_CODE = HD_KEY
    LEFT JOIN dbo.ServiceList ON CS_CODE = SL_KEY AND CS_SVKEY = SL_SVKEY
    LEFT JOIN dbo.Transport ON CS_SUBCODE1 = TR_KEY
    LEFT JOIN dbo.Cabine ON CS_SUBCODE1 = CB_KEY
    LEFT JOIN dbo.HotelRooms ON CS_SUBCODE1 = HR_KEY
    LEFT JOIN dbo.FlightsGroup ON CS_SUBCODE1 = FG_Id
    LEFT JOIN dbo.HotelsAddcostsGroups ON CS_SUBCODE1 = HAG_ID
    LEFT JOIN dbo.AddDescript1 ON CS_SUBCODE1 = A1_KEY AND CS_SVKEY = A1_SVKEY
    LEFT JOIN dbo.Accmdmentype ON CS_SUBCODE2 = AC_KEY
    LEFT JOIN dbo.AddDescript2 ON CS_SUBCODE2 = A2_KEY AND CS_SVKEY = A2_SVKEY
    WHERE CS_SVKEY IN (4,5,6,7,8,9,10,12,13)
)
SELECT CS_SVKEY, COUNT(*) AS RowsTotal,
       COUNT(CASE WHEN CO_State = 3 THEN 1 END) AS InActiveBlocks,
       COUNT(CASE WHEN CO_SVKey <> CS_SVKEY THEN 1 END) AS WrongClass,
       COUNT(CASE WHEN CO_PartnerKey <> CS_PRKEY THEN 1 END) AS DifferentPartner,
       COUNT(MatchedCode) AS MatchedCodes,
       COUNT(CASE WHEN CS_SUBCODE1 > 0 THEN 1 END) AS Positive1,
       COUNT(CASE WHEN CS_SUBCODE1 > 0 THEN MatchedFirst END) AS Matched1,
       COUNT(CASE WHEN CS_SUBCODE2 > 0 THEN 1 END) AS Positive2,
       COUNT(CASE WHEN CS_SUBCODE2 > 0 THEN MatchedSecond END) AS Matched2,
       COUNT(CASE WHEN CS_BYDAY = 0 THEN 1 END) AS PeriodRows,
       COUNT(CASE WHEN CS_BYDAY = 1 THEN 1 END) AS Unit1Rows,
       COUNT(CASE WHEN CS_BYDAY = 2 THEN 1 END) AS DayRows,
       COUNT(CASE WHEN CS_TYPE = 1 AND (CS_AgeMin > 0 OR CS_AgeMax > 0
                   OR CS_PaxMin > 0 OR CS_PaxMax > 0) THEN 1 END) AS GroupWithLimits
FROM Matches
GROUP BY CS_SVKEY
ORDER BY CS_SVKEY;

-- Выполните после ExamShop.sql.
USE ExamShop;
GO

CREATE OR ALTER VIEW dbo.OrdersByMonth AS
SELECT DATEFROMPARTS(YEAR(o.CreatedAt), MONTH(o.CreatedAt), 1) AS MonthStart,
       COUNT(*) AS OrderCount,
       COUNT(DISTINCT o.CustomerId) AS CustomerCount,
       SUM(CONVERT(decimal(19, 4), o.Price) * o.ProductCount) AS Revenue
FROM dbo.Orders AS o
GROUP BY DATEFROMPARTS(YEAR(o.CreatedAt), MONTH(o.CreatedAt), 1);
GO

SELECT MonthStart, OrderCount, CustomerCount, Revenue
FROM dbo.OrdersByMonth
ORDER BY MonthStart;
GO

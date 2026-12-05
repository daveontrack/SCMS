-- Read-only integrity verification queries for SCMS.

-- Products with negative stock (should return no rows)
SELECT "Id", "Sku", "Name", "CurrentStock"
FROM "Products"
WHERE "CurrentStock" < 0;

-- Sale totals consistency (should return no rows)
SELECT s."Id", s."TotalAmount", COALESCE(SUM(si."LineTotal"), 0) AS items_total
FROM "Sales" s
LEFT JOIN "SaleItems" si ON si."SaleId" = s."Id"
GROUP BY s."Id", s."TotalAmount", s."DiscountAmount", s."TaxAmount"
HAVING s."TotalAmount" <> COALESCE(SUM(si."LineTotal"), 0) - s."DiscountAmount" + s."TaxAmount";

-- Payments exceeding sale total (should return no rows)
SELECT s."Id", s."TotalAmount", COALESCE(SUM(p."Amount"), 0) AS paid_total
FROM "Sales" s
LEFT JOIN "Payments" p ON p."SaleId" = s."Id" AND p."PaymentStatus" = 'Completed'
GROUP BY s."Id", s."TotalAmount"
HAVING COALESCE(SUM(p."Amount"), 0) > s."TotalAmount" + 0.0001;

-- Reconciliation: compare cached stock to ledger
SELECT p."Id", p."Sku", p."CurrentStock" AS cached_stock,
       COALESCE(SUM(sm."QuantityChange"), 0) AS ledger_stock
FROM "Products" p
LEFT JOIN "StockMovements" sm ON sm."ProductId" = p."Id"
GROUP BY p."Id", p."Sku", p."CurrentStock"
HAVING p."CurrentStock" <> COALESCE(SUM(sm."QuantityChange"), 0);

-- Duplicate reversals (should return no rows)
SELECT "ReversesMovementId", COUNT(*) AS cnt
FROM "StockMovements"
WHERE "ReversesMovementId" IS NOT NULL
GROUP BY "ReversesMovementId"
HAVING COUNT(*) > 1;
# SCMS Phase 9.6.4 – Customer Insights Verification Report

## 1. Financial calculation verification

Test data:
- 2 completed sales, each qty 2 @ unit price 10 ETB => 20 ETB each.
- 1 cancelled sale, qty 1 @ 10 ETB (excluded).

Expected completed revenue: 40 ETB.
Actual top customers: SuppCust totalRevenue=40.0, salesCount=2.
Average sale value: 20.0.
Repeat customer: SuppCust (2 completed sales).
Cancelled sale excluded (revenue not 50).
Split payment sale (10+10) counted once.

## 2. Historical price verification
- Product selling price changed from 10 to 999.
- Historical SaleItem unit price remained 10.0.

## 3. Pagination verification
- totalCount=3, page size 1 => 3 pages, 1 item each.
- Invalid page=0 clamped to page 1 after fix.
- Zero sales customer => totalCount 0.

## 4. Authorization verification
| Role | customer sales | top customers | repeat customers |
| Administrator | 200 | 200 | 200 |
| Manager | 200 | 200 | 200 |
| Cashier | 200 | 403 | 403 |
| InventoryStaff | 403 | 403 | 403 |
| Unauthenticated | 401 | 401 | 401 |

## 5. Date and timezone investigation
- DB timestamp type: timestamptz (UTC).
- Normalize converts date inputs to UTC midnight.
- Ethiopia business-day boundaries are not supported; sales near midnight may be misclassified.
- Recommendation: keep current semantics documented; future phase can add timezone-aware filtering.

## 6. Supabase verification
- Zero sales customer: totalCount 0.
- One completed sale: included.
- Multiple completed sales: counted.
- Cancelled sales: excluded from revenue.
- Split payments: no duplicate.

## 7. Regression verification
Commands executed:
- cd backend && dotnet test SCMS.sln -> Passed 118, Failed 0.
- cd frontend && npm test -> Test Files 9 passed, Tests 14 passed.
- cd frontend && npm run build -> succeeded.
- cd backend && dotnet build SCMS.sln -> 0 errors.

## 8. Final acceptance recommendation
Customer Insights backend and frontend are functionally correct. Minor timezone limitation documented. Accept for Phase 9.6.
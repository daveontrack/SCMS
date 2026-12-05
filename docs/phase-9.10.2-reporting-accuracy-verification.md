# SCMS Phase 9.10.2 – Reporting Accuracy Verification

## Findings
- Profitability endpoint returns PaymentSummaryResponse, which includes EstimatedGrossProfit. No dedicated profitability DTO.
- Financial calculations: completed sales only; cancelled excluded; COGS from UnitCostSnapshot.
- Timezone: uses UTC dates (DateTime.SpecifyKind Utc). No Africa/Addis_Ababa handling.

## Recommendations
- Add dedicated profitability response if needed.
- Consider timezone handling for business dates.
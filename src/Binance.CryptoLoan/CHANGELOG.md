# Changelog

## 1.0.1 - 2026-12-03

### Changed (2)

- Modified response for `GetFlexibleLoanLiquidationHistoryAsync()` (`GET /sapi/v2/loan/flexible/liquidation/history`):
  - `rows`.items: property `liquidationFeeCoin` added
  - `rows`.items: item property `liquidationFeeCoin` added

- Modified response field `rows`:
  - items: property `liquidationFeeCoin` added
  - items: item property `liquidationFeeCoin` added
  - affected events:
    - `GetFlexibleLoanLiquidationHistoryResponse`

## 1.0.0 - 2026-11-27

- Initial release.

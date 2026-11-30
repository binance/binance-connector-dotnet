# Changelog

## 1.1.0 - 2026-11-30

**Derivatives Trading Portfolio Margin**

### Added (6)

#### REST API

- `CancelAllCmAlgoOpenOrdersAsync()` (`DELETE /papi/v1/cm/algo/allOpenOrders`)
- `CancelCmAlgoOrderAsync()` (`DELETE /papi/v1/cm/algo/order`)
- `NewCmAlgoOrderAsync()` (`POST /papi/v1/cm/algo/order`)
- `QueryAllCurrentCmOpenAlgoOrdersAsync()` (`GET /papi/v1/cm/algo/openAlgoOrders`)
- `QueryCmAlgoOrderHistoryAsync()` (`GET /papi/v1/cm/algo/allAlgoOrders`)
- `QueryCurrentCmOpenAlgoOrderAsync()` (`GET /papi/v1/cm/algo/algoOrder`)

### Changed (6)

#### REST API

- Added response schema `queryCurrentCmOpenAlgoOrderResponse`
- Added response schema `cancelCmAlgoOrderResponse`
- Added response schema `queryCmAlgoOrderHistoryResponse`
- Added response schema `newCmAlgoOrderResponse`
- Added response schema `queryAllCurrentCmOpenAlgoOrdersResponse`
- Added response schema `cancelAllCmAlgoOpenOrdersResponse`

## 1.0.0 - 2026-11-27

- Initial release.

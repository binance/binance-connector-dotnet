# Changelog

## 4.0.0 - 2026-12-11

### Changed (2)

#### REST API

- Modified response for `MarginAccountNewOrderAsync()` (`POST /sapi/v1/margin/order`):
  - `marginBuyBorrowAmount`: type `integer` → `string`

- Modified response field `marginBuyBorrowAmount`:
  - type `integer` → `string`
  - affected events:
    - `MarginAccountNewOrderResponse`

## 3.0.0 - 2026-12-09

### Changed (3)

#### REST API

- Modified response for `QueryCrossIsolatedMarginCapitalFlowV2Async()` (`GET /sapi/v2/margin/capital-flow`):
  - type `array` → `object`
  - property `nextFromId` added
  - property `rows` added

- Added response field `nextFromId`
  - affected events:
    - `QueryCrossIsolatedMarginCapitalFlowV2Response`
- Added response field `rows`
  - affected events:
    - `QueryCrossIsolatedMarginCapitalFlowV2Response`

## 2.1.0 - 2026-12-03

### Added (1)

#### REST API

- `QueryCrossIsolatedMarginCapitalFlowV2Async()` (`GET /sapi/v2/margin/capital-flow`)

### Changed (1)

#### REST API

- Added response schema `QueryCrossIsolatedMarginCapitalFlowV2Response`

## 2.0.0 - 2026-12-02

**Margin Trading**

### Changed (1)

#### REST API

- Deleted parameter `listenKey`
  - affected methods:
    - `KeepaliveUserDataStreamV2Async()` (`PUT /sapi/v2/margin/listen-key`)

## 1.0.0 - 2026-11-27

- Initial release.

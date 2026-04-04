# TDD Practice - C# / NUnit

透過 cyber-dojo 題目練習測試驅動開發（TDD），使用 C# + NUnit 實作。

## 練習流程
1. 從 cyber-dojo 取得題目需求
2. 將所有測試情境整理為 `[TestCase]` 參數
3. 測試由簡單至難排序，逐一註銷
4. 逐一解開測試 → 實作 → 重構（Red → Green → Refactor）

## 環境
- .NET 10
- NUnit 3
- NUnit3TestAdapter

## 專案結構
```
TddPractice/
├── TddPractice.Core/      # 實作程式碼
└── TddPractice.Tests/     # 測試程式碼
```
## 題目清單
| 題目 | 來源 | 狀態 |
|------|------|------|
| AlignColumns | [cyber-dojo](https://github.com/cyber-dojo/exercises-start-points) | ✅ |


---
name: editorsheetview-public-api-review
description: Review whether public API, README, examples, and package metadata need to stay in sync for EditorSheetView changes.
---

# EditorSheetView Public API Review

## Overview

EditorSheetView の公開 Surface を変更したときに、コードだけでなく README、実装例、package metadata まで同期できているかを確認します。
判断結果は `PLANS.md` の Plan / Verification / Final Report に残してください。

## 対象に含めるもの

- `Assets/EditorSheetView/Runtime` の公開型、属性、既定値
- `Assets/EditorSheetView/Editor` と `Assets/EditorSheetView/Editor/Standard` の公開型、既定動作、導線
- `README.md`
- `Assets/EditorSheetView/package.json`
- `Assets/EditorSheetViewExamples` のサンプルコードとメニュー導線

## Workflow

1. 変更対象の公開 Surface を列挙します。
2. 利用者が README だけで気づくべき変更か、実装例でも見せるべき変更かを判定します。
3. `Assets/EditorSheetView/package.json` の version 更新要否を判断します。
4. 既存の実装例とメニュー導線が壊れていないかを確認します。
5. 破壊的変更や互換性リスクがあれば、Issue の Plan / Decision Log / Final Report に明示します。

## Review questions

- 新しい API や既定動作は README に追記すべきか
- 既存 README の説明が古くなっていないか
- 実装例を追加または更新しないと利用者が導線を理解できないか
- `Assets/EditorSheetView/package.json` の version を上げるべき変更か
- 既存利用者のコードや設定が壊れる可能性はあるか

## Output format

必要に応じて、次の観点で要約します。

- Public surface changes
- README updates
- Example updates
- Package version decision
- Compatibility risk

更新不要と判断した項目も、不要と判断した理由を残します。

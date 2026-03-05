# AGENTS.md

## Rules
- チャット内のやり取りには日本語を使うこと
- 不明点があれば憶測で行動せず、不明点として箇条書きで判断を仰ぐこと
- 不明点は重要度に関わらず必ず実装者に確認し、回答が得られるまで実装を開始しないこと（strict 固定）
- まず計画を作成し、内容が固まってから実装を開始すること
- 軽微な変更でも着手前にチャット内で短い計画を共有すること
- 作業 Issue の作成条件、更新ルール、完了報告フォーマット、PR/マージ運用は `PLANS.md` を正本として扱うこと
- このファイルには恒久的な最上位方針のみを置き、詳細手順は `PLANS.md` または `.agents/skills/` に置くこと

## Priority
- ルールが競合した場合は `AGENTS.md` を最優先とすること
- 次に `PLANS.md`、その次に `.agents/skills/*/SKILL.md` を優先すること
- `references/` は補助資料として扱い、上位ルールと競合する場合は上位ルールを優先すること
- 競合を解消できない場合は実装を止めて確認事項として判断を仰ぐこと

## Mandatory Skill Usage
- `editorsheetview-development`: `Assets/EditorSheetView` または `Assets/EditorSheetViewExamples` を変更するときに使うこと
- `editorsheetview-verification`: Runtime / Editor / Standard / Tests / Examples / `package.json` / user-facing README を変更したときに、完了前の確認導線として使うこと
- `editorsheetview-public-api-review`: 公開 API、既定動作、README、実装例、`Assets/EditorSheetView/package.json` の同期判断が必要なときに使うこと
- `editorsheetview-release-operations`: ブランチ運用方針の変更、リリース作業（version 更新 PR、`[RELEASE]` PR、タグ、GitHub Release）を実施または更新するときに使うこと
- `.agents/`、`.codex/`、`.github/ISSUE_TEMPLATE/`、`.github/pull_request_template.md` のみの変更で、動作や公開導線に影響しない場合は `editorsheetview-verification` を省略してよい

## References
- 作業 Issue の必須構成と更新ルールは `PLANS.md` を参照すること
- プロジェクト固有の開発手順と判断基準は `.agents/skills/editorsheetview-development/SKILL.md` を参照すること
- 検証手順は `.agents/skills/editorsheetview-verification/SKILL.md` を参照すること
- 公開 API とドキュメント同期の確認手順は `.agents/skills/editorsheetview-public-api-review/SKILL.md` を参照すること
- ブランチ・リリース運用と実施手順は `.agents/skills/editorsheetview-release-operations/SKILL.md` を参照すること
- 詳細なアーキテクチャ、実装規約、テスト方針、実装例の対応表は `.agents/skills/editorsheetview-development/references/` から必要なものだけ読むこと
- Skill の原本はリポジトリ内の `.agents/skills/` に置き、ここを正本として更新すること
- Codex の設定と rules は `.codex/` に置くこと
- 実装計画、作業メモ、作業レポートなどの作業中コンテキストは GitHub Issue で管理すること

## Project
- `EditorSheetView` は `UnityEditor.IMGUI.Controls.TreeView` を使って行データを表形式で表示、編集するための Unity Editor 拡張パッケージです
- 基盤実装と標準実装を分け、すぐに使いたい利用者と拡張したい利用者の両方をサポートします

## Packages
- `Jukey17Games.Utilities.EditorSheetView.Editor`: Editor 拡張の基盤実装です
- `Jukey17Games.Utilities.EditorSheetView.Runtime`: Runtime でも共有するデータ型や属性です
- `Jukey17Games.Utilities.EditorSheetView.Editor.Standard`: そのまま利用しやすい標準実装です
- `Jukey17Games.Utilities.EditorSheetView.Editor.Tests`: 基盤実装のテストです
- `Jukey17Games.Utilities.EditorSheetView.Editor.Tests.Standard`: 標準実装のテストです
- `EditorSheetViewExamples.Editor`: サンプルの Editor 実装です
- `EditorSheetViewExamples.Runtime`: サンプルの Runtime データ型です

## Naming
- `RowData`: 行のデータ本体を表す識別子に使うこと
- `Row`: TreeView 上の行概念を表す識別子に使うこと

## Public Surface
- 公開 API には `Assets/EditorSheetView/Runtime` の公開型と属性、`Assets/EditorSheetView/Editor` / `Assets/EditorSheetView/Editor/Standard` の公開型と既定動作を含めること
- 利用導線には `README.md`、`Assets/EditorSheetView/package.json`、`Assets/EditorSheetViewExamples` のサンプルコードとメニュー導線を含めること
- 公開 Surface を変更する場合は、利用者が何を変更する必要があるかを README または実装例で観測できる状態にすること

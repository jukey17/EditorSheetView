---
name: editorsheetview-development
description: Development workflow and repository-specific guidance for the EditorSheetView Unity package. Use when implementing features, refactoring code, adding tests, updating examples, or modifying Editor, Runtime, Standard, Undo, or example layers in this repository. EditorSheetView リポジトリで機能実装、リファクタリング、テスト追加、実装例更新、レイヤー整理を行うときに使うこと。
---

# EditorSheetView Development

## Overview

EditorSheetView リポジトリで実装を進めるための実行導線を定義します。
作業ルールの正本は `PLANS.md` です。必ず `AGENTS.md` と `PLANS.md` を先に確認してください。

## Start

1. 変更対象レイヤーを特定すること。
2. 公開 API、README、実装例、`Assets/EditorSheetView/package.json` への影響有無を先に判定すること。
3. `PLANS.md` と `assets/issue-workflow-template.md` をベースに、GitHub Issue へ計画を作成または更新すること。
4. 不明点があれば `PLANS.md` の strict 確認ルールに従い、判断待ちを解消するまで実装を開始しないこと。
5. 必要な参照資料だけを `references/` から読むこと。

## Workflow

### Context

- `Assets/EditorSheetView` と `Assets/EditorSheetViewExamples` のどちらを触る作業か切り分けること。
- 配置先や依存方向に迷ったら `references/architecture.md` を読むこと。
- コーディング規約やコメント規約を確認したいときは `references/implementation-rules.md` を読むこと。
- テスト追加先に迷ったら `references/testing-guide.md` を読むこと。
- 実装例の更新や追加が必要なら `references/examples-map.md` を読むこと。

### Implement

- 既存レイヤーの責務を崩さないこと。
- 新規実装では、利用側の導線が分かる実装例を合わせて用意すること。
- 公開 API や既定動作を変更する場合は `editorsheetview-public-api-review` を併用すること。
- 実装中に方針変更や判断待ちが発生したら、Issue の Plan / Decision Log / Work Log を更新すること。

### Verify

- コードを変更した場合は、変更に最も近い EditMode テストを追加または更新し、実行すること。
- コードや利用導線に影響する変更では `editorsheetview-verification` を使って確認手順を揃えること。
- 実行できたテストだけでなく、未実行の確認項目も明示すること。

### Deliver

- 報告と PR 作成は `PLANS.md` の「4. 報告」と「開発フローと Git 運用」に従うこと。

## References

| 読む資料 | 用途 |
|:--|:--|
| `PLANS.md` | 作業ルールの正本を確認するとき |
| `references/architecture.md` | 配置先、責務境界、依存方向を確認するとき |
| `references/implementation-rules.md` | コーディング規約、コメント規約、命名ルールを確認するとき |
| `references/testing-guide.md` | テスト追加先、粒度、確認観点を決めるとき |
| `references/examples-map.md` | 既存の実装例の使い分けや追加先を判断するとき |
| `assets/issue-workflow-template.md` | 作業 Issue の骨子を素早く作るとき |
| `assets/test-checklist.md` | 実装後のテスト観点を確認するとき |
| `assets/example-checklist.md` | 実装例の追加や更新漏れを防ぐとき |
| `.github/pull_request_template.md` | PR 作成時の必須記載を揃えるとき |
| `../editorsheetview-release-operations/SKILL.md` | ブランチ運用やリリース実施を進めるとき |

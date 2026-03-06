# Issue ベース作業ルール

このファイルは、このリポジトリで扱う作業 Issue の単一正本（single source of truth）です。
作業は GitHub Issue を起点に進め、計画から報告まで同一 Issue を更新し続ける前提で運用します。

## 運用原則

- strict 確認ルールを固定運用すること
  - 不明点は重要度に関わらず必ず確認事項として分離すること
  - 判断待ちが 1 件でも残っている間は実装を開始しないこと
  - 回答が得られたら Decision Log に再開条件の充足を記録して再開すること
- 作業ルールの詳細はこのファイルを正本とし、`AGENTS.md`・Skill・テンプレートはこのファイルへ参照すること
- 同一内容を複数ファイルへ重複記載しないこと

## いつ作業 Issue を使うか

- 複数ファイルまたは複数レイヤーにまたがる変更
- 新機能追加、既存仕様変更、リファクタリング
- 公開 API、既定動作、README、実装例、`Assets/EditorSheetView/package.json` に影響する変更
- 1 時間以上かかる見込みの作業
- 影響範囲や互換性リスクの見積もりが難しい作業

軽微な修正でも、チャット内の短い計画共有は必須です。

## 運用単位

- 1 作業につき 1 Issue を原則とすること
- 同一目的の継続作業では既存 Issue を再オープンして更新してよい
- 対象が変わる場合は Issue を分割し、相互リンクを残すこと

## 用語

- 作業メモ: 実行中および確認中に追記する記録
- 作業レポート: 報告フェーズでまとめる最終記録

## 4 フェーズ運用

### 1. 計画

- 開発者との対話内容を反映し、Issue に計画を記載すること
- 未確定事項は Decision Log に分離し、判断待ちを明示すること
- 互換性影響と公開導線の更新要否を先に書くこと
- テスト、実装例、README、package version の判断観点を計画に含めること

### 2. 実行

- 計画に沿って作業を進め、必要に応じて Issue を更新すること
- 実行中の記録は Work Log に追記し、方針変更時は Plan セクションへ反映すること
- 新たな不明点が出たら実装を停止し、Decision Log に判断待ちと再開条件を追記すること

### 3. 確認

- 実行したテストや目視確認を Verification に追記すること
- 未実施の確認は理由と残リスクをセットで記録すること
- Runtime / Editor / Standard / Tests / Examples / `package.json` / user-facing README の変更では、対応 Skill の確認導線に従うこと

### 4. 報告

- Final Report に実施内容、結果、残課題、未確認事項をまとめること
- 完了報告では少なくとも次を明示すること
  - 実施内容
  - 参照した Issue
  - 実行したテスト
  - 未確認事項と理由
  - README・実装例・`Assets/EditorSheetView/package.json` version 更新判断
- PR を作成し、Issue との紐付け（`Closes #<issue-number>`）を明記すること
- レビュー結果を PR に記録し、同一アカウント運用でもセルフレビュー記録を残すこと

## 開発フローと Git 運用

- 作業はトピックブランチで進め、`main` へ直接コミットしないこと
- コミットは 1 目的 1 コミットを原則とし、無関係変更を混在させないこと
- Git コミットメッセージは Conventional Commits（`type(scope): subject`）を使うこと
- PR は `.github/pull_request_template.md` の項目を埋めて作成すること
- フローは「コーディングエージェントがコミットと PR 作成 -> 開発者レビュー -> マージ」とすること
- マージ方式は `Create a merge commit` のみを使い、squash merge と rebase merge は使わないこと

## 必須セクション

### Overview

何を改善するか、最終的に何が観測できるようになるかを書くこと。

### Plan

作業の分割、影響範囲、互換性影響、公開導線の更新方針を書くこと。

### Work Log

作業メモとして、実行中と確認中の記録を時系列で追記すること。

### Verification

実行したテスト、未実施の確認、検証コマンドや確認方法を書くこと。

### Final Report

作業レポートとして、結果、残課題、未確認事項をまとめること。

### Pull Request and Merge

PR URL、レビュー結果、マージ方式、マージ後の状態を記録すること。

### Decision Log

- 大きな判断と理由を残すこと。
- 不明点や判断待ち項目を明示し、誰の判断が必要かを記録すること。
- 判断待ちが解消したときの再開条件を記録すること。

### Close Checklist

- クローズ前に満たすべき条件をチェックリストで管理すること。

## テンプレートと Skill の位置づけ

- `.github/ISSUE_TEMPLATE/implementation-workflow.md` は、このルールに沿った統合テンプレートとして扱うこと
- `.agents/skills/editorsheetview-development/assets/issue-workflow-template.md` は、チャット内で骨子共有するときの簡易テンプレートとして扱うこと
- `.github/pull_request_template.md` は、報告フェーズで使う PR テンプレートとして扱うこと
- `.agents/skills/*/SKILL.md` は実行導線と参照手順を提供する補助文書として扱うこと
- テンプレートや Skill に詳細を追加するときも、このファイルと矛盾する内容を置かないこと

## レビュー観点

- 利用者が受ける影響が明確か
- テスト、実装例、README、package version の判断が抜けていないか
- 互換性リスクが先に見えるようになっているか
- 後から再開する人が、Issue だけで流れを追えるか

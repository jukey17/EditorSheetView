---
name: editorsheetview-release-operations
description: Branch and release operations for EditorSheetView. Use when a developer asks the coding agent to prepare or execute a version release.
---

# EditorSheetView Release Operations

## Overview

EditorSheetView のブランチ運用とリリース運用を、コーディングエージェントが実行するための手順を定義します。
一般の計画・確認・報告ルールは `PLANS.md` を正本として従ってください。

## Use when

- 開発者から「リリース作業を進めてほしい」と指示があるとき
- バージョン更新 PR の作成、確認、更新を行うとき
- `[RELEASE] v...` PR のマージ後動作（タグ/Release）を確認するとき
- ブランチ運用ルールを変更または点検するとき

## Branch policy

- 運用モデル: `main + topic branch`
- トピックブランチ:
  - `feature/*` (機能開発)
  - `fix/*` (バグ修正)
- `main` への直接 push は禁止
- `main` への統合は PR のみ
- マージ方式は `Create a merge commit` のみ

## Release policy

- リリースごとに version 更新専用 PR を作成する
- PR タイトル形式: `[RELEASE] vX.Y.Z`
- pre-release 例: `[RELEASE] v1.2.3-preview.1`
- バージョン正本: `Assets/EditorSheetView/package.json` の `version`
- PR タイトルの version と `package.json` version は一致必須
- タグ形式: `v<version>`
- タグ付与先: リリース PR の merge commit
- GitHub Release ノートは自動生成

## Workflow

1. リリース対象 version を開発者指示で確定する。
2. version 更新専用ブランチ（通常は `fix/*`）を作成する。
3. `Assets/EditorSheetView/package.json` の `version` を更新する。
4. PR タイトルを `[RELEASE] v<version>` で作成する。
5. PR が `main` に merge commit でマージされることを確認する。
6. GitHub Actions により、タグ作成と GitHub Release が自動実行されることを確認する。

## Automation contract

対象 workflow:

- `.github/workflows/release-on-release-pr-merge.yml`

起動条件:

- `pull_request` `closed`
- `merged == true`
- `base.ref == main`
- PR タイトルが `[RELEASE] ` で始まる

実施処理:

1. merge commit を checkout
2. PR title version と `package.json` version の一致検証
3. 既存タグ重複チェック
4. annotated tag 作成と push
5. GitHub Release 自動生成（pre-release 判定を含む）

## Failure handling

- PR タイトル形式エラー: `[RELEASE] v...` 形式に修正する
- version 不一致: PR タイトルと `package.json` を一致させる
- タグ重複: 同一 version の再利用を避け、次 version で再実施する
- 権限エラー: repository の `contents: write` と branch protection を確認する

## Deliverable checklist

- ブランチ方針の変更有無
- version 更新対象ファイル
- 作成/更新した PR タイトル
- merge commit SHA
- 作成されたタグ名
- 生成された GitHub Release URL

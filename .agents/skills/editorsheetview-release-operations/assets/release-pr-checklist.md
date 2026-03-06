# Release PR Checklist

## Before PR

- `Assets/EditorSheetView/package.json` の `version` を更新した
- 変更が version 更新に限定されている
- 対象ブランチが `main` である

## PR

- PR タイトルが `[RELEASE] vX.Y.Z` 形式
- pre-release は `[RELEASE] vX.Y.Z-preview.N` 形式
- PR 説明にリリース対象と検証内容を記載

## Merge

- `Create a merge commit` でマージ
- merge commit SHA を記録

## After merge

- `v<version>` タグが作成された
- GitHub Release が作成された
- pre-release の場合は `Pre-release` になっている

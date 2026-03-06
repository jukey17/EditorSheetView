# Testing Guide

## Overview

テストは変更内容に最も近い EditMode アセンブリへ追加します。
既存テストがある場合は、同じ粒度と責務に合わせて拡張します。

## Placement

| 変更対象 | テスト追加先 |
|:--|:--|
| `Assets/EditorSheetView/Editor` の基盤実装 | `Assets/EditorSheetView/Tests/EditMode` |
| `Assets/EditorSheetView/Editor/Standard` の標準実装 | `Assets/EditorSheetView/Tests/EditMode/Standard` |
| テスト共通の補助コード | `Assets/EditorSheetView/Tests/EditMode/Shared` |
| `Assets/EditorSheetViewExamples` のサンプル実装 | `Assets/EditorSheetViewExamples/Tests/EditMode` |

## Coverage

- 基盤実装側には `SheetTreeViewTests.cs`、`SheetViewStateTests.cs`、`SheetUndoHandlerTests.cs` などがあります。
- 標準実装側には `ComposedSheetViewTests.cs`、`SheetColumnFactoryTests.cs` などがあります。
- サンプル側には `MinimalDataTests.cs` があります。

## Checks

- 新規機能では正常系だけでなく回帰しやすい境界条件も押さえること。
- リファクタリングでは、外部仕様を守るテストを先に確認すること。
- public API を増やした場合は、その API を直接確認するテストを追加すること。
- 実装例を追加した場合は、最低でも参照するデータ型や補助コードの整合を確認すること。

## Reporting

- 実行したテストは対象と結果を明示すること。
- 実行できなかったテストがある場合は、未確認として理由を書くこと。
- テストを省略した場合は、省略できる根拠を説明すること。

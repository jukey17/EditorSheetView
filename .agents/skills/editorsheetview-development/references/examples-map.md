# Examples Map

## Overview

既存サンプルは「標準導線」と「拡張導線」を分けて配置しています。
新しい実装例を追加するときは、どちらの導線を説明したいのかを先に決めます。

## Standard

| 役割 | ファイル |
|:--|:--|
| Runtime の行データ | `Assets/EditorSheetViewExamples/Scripts/Runtime/Composed/ComposedData.cs` |
| EditorWindow | `Assets/EditorSheetViewExamples/Scripts/Editor/Composed/ComposedSheetViewWindow.cs` |
| 補助実装 | `Assets/EditorSheetViewExamples/Scripts/Editor/Composed/ComposedDataRowDataCloner.cs` |
| 補助実装 | `Assets/EditorSheetViewExamples/Scripts/Editor/Composed/ComposedDataUndoSerializer.cs` |

## Extended

| 役割 | ファイル |
|:--|:--|
| Runtime の行データ | `Assets/EditorSheetViewExamples/Scripts/Runtime/Minimal/MinimalData.cs` |
| EditorWindow | `Assets/EditorSheetViewExamples/Scripts/Editor/Minimal/MinimalSheetTreeViewWindow.cs` |
| サンプルテスト | `Assets/EditorSheetViewExamples/Tests/EditMode/Minimal/MinimalDataTests.cs` |

## Placement

- 既定の使い方を説明したいなら `Composed` 系の実装例を優先すること。
- `SheetTreeView` を直接組み立てる使い方を示したいなら `Minimal` 系の実装例を優先すること。
- 既存サンプルの責務では説明しにくい場合だけ、新しいサンプル系統を増やすこと。

## Checks

- README やドキュメントに記載している導線名とずれないか確認すること。
- 実装例だけでしか成立しない前提を製品コードへ持ち込まないこと。
- 実装例を追加したら、対応するテストや確認手順も合わせて用意すること。

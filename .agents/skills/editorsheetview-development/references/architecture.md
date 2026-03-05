# Architecture

## Overview

EditorSheetView は基盤実装、標準実装、サンプル、テストを分けて構成します。
変更先に迷ったら、まず「どの責務を増減させる変更か」を基準に置き場を決めます。

## Layers

| パス | 主な責務 |
|:--|:--|
| `Assets/EditorSheetView/Runtime` | 属性、列定義に関わるメタデータ、Runtime 共有型 |
| `Assets/EditorSheetView/Editor` | TreeView ベースの基盤実装、Undo、内部制御 |
| `Assets/EditorSheetView/Editor/Standard` | すぐに使える標準導線 |
| `Assets/EditorSheetView/Tests/EditMode` | 基盤実装の EditMode テスト |
| `Assets/EditorSheetView/Tests/EditMode/Standard` | 標準実装の EditMode テスト |
| `Assets/EditorSheetViewExamples/Scripts/Runtime` | サンプル用の行データ、サンプル用 Runtime 型 |
| `Assets/EditorSheetViewExamples/Scripts/Editor` | サンプル用の EditorWindow や補助実装 |
| `Assets/EditorSheetViewExamples/Tests/EditMode` | サンプル実装の検証用テスト |

## Flows

### Standard

- `ComposedSheetView` 系は「すぐに使える導線」を表します。
- 既定の列生成やセル編集で十分な変更は、まず標準導線で表現できるかを確認します。

### Extended

- `SheetTreeView` 系は「高度な組み立てを前提にする導線」を表します。
- 列生成、状態管理、Undo、依存の組み立てを差し替えたい変更は、こちらの責務に寄せます。

## Placement

| 変更内容 | 置き場所の目安 |
|:--|:--|
| 属性や列対象のメタデータを追加する | `Runtime` |
| TreeView の描画、選択、コマンド、Undo を調整する | `Editor` |
| 既定の使い勝手を改善する | `Editor/Standard` |
| 利用手順を示すサンプルを追加する | `EditorSheetViewExamples` |
| 既存 API の回帰を防ぐ | 対応する `Tests/EditMode` |

## Dependencies

- `Runtime` は下位レイヤーとして扱い、Editor 側から参照します。
- `Editor/Standard` は `Editor` と `Runtime` の上に載せます。
- `Examples` はパッケージ利用側の立場を表すため、製品コード側から参照しません。
- `Tests` は対象レイヤーを検証するためのものであり、製品コードから参照しません。

## Notes

- 利用者が差し替えたい拡張点なら、基盤実装へ寄せることを優先します。
- 既定値や組み立ての簡便さを改善したいだけなら、標準実装で吸収できるかを先に検討します。
- サンプルは利用手順の説明責務を持つため、製品コードの内部事情をサンプルだけで補わないことを意識します。

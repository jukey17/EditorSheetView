# EditorSheetView

`EditorSheetView` は Unity の `UnityEditor.IMGUI.Controls.TreeView` を使って、
行データを表形式で表示・編集するための Editor 拡張パッケージです。

## 標準導線と拡張導線

### 標準導線: `ComposedSheetView<TRowData>`

`ComposedSheetView` は「すぐに使える標準ラッパー」です。
内部で `SheetCellEditorFactory` と `SheetColumnFactory` を生成し、依存の組み立てを隠蔽します。

- 想定用途: 既定の列生成/セル編集で十分なケース
- 特徴: 初期化の手数が少なく、`LoadState` / `Draw` / `AddRangeRowData` などの公開 API だけで運用できます
- 制約: `ISheetColumnFactory` / `ISheetCellEditorFactory` の差し替えは公開しません

### 拡張導線: `SheetTreeView<TRowData>` 直接利用

`SheetTreeView` は「高度カスタマイズ向けの本体」です。
列生成、検索、Undo、状態保存を必要に応じて組み立てます。

- 想定用途: 列定義を独自化したい、検索条件を厳密に制御したい、初期化順をカスタムしたいケース
- 特徴: `ISheetColumnFactory` / `ISheetUndoHandler` / `ISheetRowDataCloner` などを利用側で構成できます
- 注意点: 依存の初期化責務とライフサイクル管理は利用側が担います

## 使い分けの目安

| 要件 | 推奨導線 |
|:--|:--|
| まずは最小構成で使いたい | `ComposedSheetView` |
| 列ヘッダや列生成ルールを差し替えたい | `SheetTreeView` |
| 初期化手順や依存注入を明示的に管理したい | `SheetTreeView` |
| 既定の操作体験をそのまま使いたい | `ComposedSheetView` |

## 行表記統一ルール

- `RowData`: 行のデータ本体を表す識別子に使用します（例: `TRowData` / `rowData` / `AddRowData` / `GetRowData`）。
- `Row`: TreeView 上の行概念を表す識別子に使用します（例: `RowCount` / `RowItem` / `RowId` / `RemoveSelectedRows`）。

## 実装例

### 状態保存先の選択

- 既定: `EditorPrefs`（`SheetViewState` / `ComposedSheetView` の保存先未指定時）
- セッション限定: `SessionStateSheetViewStateStorage` を渡して保存先を切り替えできます

### 最小導線 (`ComposedSheetView`)

- 実装例: `Assets/EditorSheetViewExamples/Scripts/Editor/ExampleEditorWindow.cs`
- メニュー: `Window/EditorSheetViewExamples/Example Editor Window`

### 拡張導線 (`SheetTreeView`)

- 実装例: `Assets/EditorSheetViewExamples/Scripts/Editor/ExampleMinimalSheetTreeViewWindow.cs`
- メニュー: `Window/EditorSheetViewExamples/Example Minimal SheetTreeView Window`
- 利用データ: `MinimalExampleData`（`int Id` / `string Value` / `bool Check`）
- 内容: `SheetColumnFactory` と `SheetViewState` を明示的に組み立てて `SheetTreeView` を初期化します
- 内容: 行追加・削除・クリアだけを残し、最低限の利用導線を確認できます

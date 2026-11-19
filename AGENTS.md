# AGENTS.md — カオでババぬき

Unity 2022.3.62f3 のゲーム「カオでババぬき」のリポジトリです。仕様はすべて決まっていて、実装を担当してもらいます。

## 最初に読むもの（この順番で）
1. `Docs/SPEC.md`：全仕様。数値・色・文言・タイミングはここが唯一の正
2. `Docs/DIALOGUE.md`：全セリフ（ID付き）
3. `Docs/mockups/`：画面モック（PNG・SVG）と生成スクリプト `make_mockups.py`。`v1_kids/`・`v2_gekijo/`・`styles/` は没案なので見ない
4. `Docs/CODEX_HANDOFF.md`：作り方、フォルダ構成、マイルストーン、受け入れ基準

## 守ること
- 仕様を勝手に変えない。疑問・矛盾・改善案は `Docs/CHANGES.md` に書き、いちばん無難な解釈で仮実装して、コードに `// SPEC-QUESTION:` を付ける。
- `Docs/SPEC.md`、`Docs/DIALOGUE.md`、`Docs/mockups/` は編集しない（読むだけ）。
- 追加パッケージは `com.unity.ugui`、`com.unity.textmeshpro`、`com.unity.test-framework` だけ。DOTween などの外部アセットは使わない。
- 画像生成AIや外部サービスの画像は使わない。見た目は SPEC 7章と `make_mockups.py` から作る。
- ロジック（NervousSystem、FeatureSampler、OpponentBrain、PlayerHabitModel、MatchRules など）は MonoBehaviour にしない純粋なC#にし、EditModeテストを書く。
- 各マイルストーンの終わりに、EditModeテストと macOS ビルドを batchmode で実行し、結果を `Docs/PROGRESS.md` に書く（コマンドは CODEX_HANDOFF.md 5章）。
- マイルストーンごとに git でコミットする（メッセージ例：`M1: 顔のサンドボックス`）。push はしない。
- M3（検証版）が終わったら、止めて報告する。M4以降はユーザーの指示を待つ。

## 環境
- Unity の実行ファイル：`/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity`（他のバージョンも入っているので、必ずこのパス）
- エディタでプロジェクトを開いている間は batchmode が使えない。失敗したらログを見て、PROGRESS.md でユーザーに伝える。
- フォントは `Assets/KaoDeBabanuki/Fonts/` にユーザーが置く。無ければ仮フォントで進め、CHANGES.md に書く。

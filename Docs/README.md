# カオでババぬき　ドキュメント

| ファイル | 内容 |
|---|---|
| [SPEC.md](SPEC.md) | ゲームの全仕様（ルール、AI、キャラクター、画面、アート、操作感、エフェクト、サウンド） |
| [DIALOGUE.md](DIALOGUE.md) | ストーリーと全セリフ（ID付き） |
| [mockups/](mockups/) | 画面モック 01〜05（PNGとSVG）。スタイルは「切り絵の紙人形劇」。`python3 mockups/make_mockups.py` で再生成（PNGも書き出す）。`v1_kids/`（子ども向け）と `v2_gekijo/`（勝負番組風）は没になった旧スタイル、`styles/` はタッチの比較案5つ |
| [CODEX_HANDOFF.md](CODEX_HANDOFF.md) | Codexへの実装依頼書。7章に、最初に貼るメッセージがある |
| [CHANGES.md](CHANGES.md) | Codexからの仕様への質問・提案（回答はここに書く） |
| [PROGRESS.md](PROGRESS.md) | Codexの進み具合の報告 |
| [../AGENTS.md](../AGENTS.md) | Codexが自動で読む、守ることの要約 |

進め方：仕様はClaudeで決め、実装はCodexに任せます。仕様の変更提案は `CHANGES.md`、実装の進み具合は `PROGRESS.md` に、Codexが書きます。

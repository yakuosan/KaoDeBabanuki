# 実装の進み具合（Codexが書く）

マイルストーンごとに、次の形で追記してください。

```
## M0（日付）
- やったこと：
- テスト：EditMode n件 成功 / 失敗 n件（Logs/editmode.xml）
- macOSビルド：成功 / 失敗（Logs/build_macos.log）
- 未解決の点：
- ユーザーに確認してほしい点：
```

---

## M0（2026-11-20）
- Main シーン、正投影カメラ、CanvasScaler、4書体、紙片・影・乱数・保存・ビルド基盤を追加。
- EditMode 2件成功、失敗0件（Logs/M0.xml）。macOS Developmentビルド成功（Logs/M0-mac.log）。
- 紙の7層はエディタの KaoDeBabanuki/Paper samples から確認可能。質感の目視比較は未確認。

## M1（2026-11-20）
- カオルのワイプ、マウス・キー操作、ドキドキ・息、3段階の汗、口9枚＋開き2枚、まばたき、揺れを追加。開発用サンドボックスは N 長押しで圧迫を再現。
- EditMode 5件成功、失敗0件（Logs/M1.xml）。macOSビルド成功（Logs/M1-mac.log）。口のPNGの余白を修正して再ビルド。
- 実際のマウスホイール・トラックパッドでの感触はプレイ検証対象。

## M2（2026-11-20）
- ハルちゃんのチュートリアル・守り・攻め・シャッフル・決着・再戦を接続。口と眉の平均による判断、笑わせ、理由表示、効果音、個別の舞台・カード素材を追加。
- EditMode 13件成功、失敗0件（Logs/M2.xml）。Main シーンの PlayMode 起動もテスト内で確認。macOSビルド成功（Logs/M2-mac.log）。
- 実際の参加者による表情の読みやすさ・勝率の確認はM3のプレイ検証で行う。

## M3（2026-11-20）
ユーザーの検証：問題なし（2026-11-20）
- タイトルの「大会に出る」から、試合前会話、ハルちゃん・タクミ・トメばあちゃんとの対戦、勝負顔・称号・相手の手帳、再戦と次の試合へ進む流れを接続。タクミの信念・読み違い回数・次回の学習セリフ、大会進行、癖と称号を保存。
- EditMode 27件成功、失敗0件（Logs/M3.xml）。判断式、息切れ、口のヒステリシス、根拠、笑わせ、カード移動、再戦時の学習、称号、セリフID、結果画面とCSV出力を検証。
- Unity 2022.3.62f3 の batchmode で macOS と WebGL の Development ビルド成功（Logs/M3-mac.log、Logs/M3-web.log）。出力は Builds/macOS/KaoDeBabanuki.app と Builds/WebGL/。
- ChromeのローカルWebGLで日本語表示、チュートリアル、3人の守り・攻め・結果画面、トメ戦の「次へ」からのタイトル復帰を確認。進行確認には F2 の配り固定と F3 の人間モードを使用。
- 検証用のキーは F1 が特徴量・判断の表示、F2 が次の配りの左／右／ランダム切替、F3 が人間モード、F4 が時間倍率、F5 が現在の相手の学習リセット。macOSでは Application.persistentDataPath の playlog.csv に守り1回につき1行を保存し、試合終了時に勝敗を記入。
- 仕様の仮解釈3件は CHANGES.md に記載。参加者5人での勝率・読みやすさ、途中視聴での理解度は未計測。ここで実装を止め、CODEX_HANDOFF.md 6章のプレイ検証を待つ。

### M3 追補

- Q-001．タクミが口の信念を正方向に反転した後は、吹き出しに takumi_REASON_MOUTH_POS「{other}で口元が緩んでた。だから{chosen}」を表示する。手帳には「{other}で笑った」と記録する。
- Q-002．最後の根拠が brow の敗戦には「眉が跳ねた顔」を付与する。
- Q-003．トメ戦勝利後、大会進行が先頭に戻った状態で保存データを読み直し、haru・takumi・tome の撃破記録がすべて残ることを確認した。3件の SPEC-QUESTION コメントを削除した。
- Unity 2022.3.62f3 の batchmode で EditMode テスト29件成功、失敗0件（Logs/M3-addendum.xml）。タクミの学習後の台詞ID・本文と brow 敗戦の称号をテストに追加した。macOSビルド成功（Logs/M3-addendum-mac.log、Builds/macOS/KaoDeBabanuki.app）。

## M4（2026-11-20）

- 大会表、プロローグ、全6戦の試合前・勝敗別の会話、連敗ヒント、決勝後のエンディングを接続。M3の撃破記録から次の相手を選び、フリー対戦とミサキ撃破後の「本日の相手」にも反映する。
- ミサキの顔の動き・メガネ、ゲンさんの無表情判定・笑顔としゃぼん玉、鏡の癖モデル・学習と反応を実装。各相手の学習状態は再戦に持ち越す。
- 音量、文字速度、眉反転、手ぶれ、学習リセット確認、Escポーズを追加。息・脈動・学習・落款・鏡の登場などの紙芝居演出と仮SEを接続。BGMと結果ジングルはSPEC 10章に従い、差し替え用IDを用意し、音源未配置時は無音。
- PCの「画像を保存」は結果の紙を1200×675のPNGで persistentDataPath/Shots/ に書き出す。「Xに投稿」は相手名・ジョーカー回数・称号入りの投稿画面を開く。
- Unity 2022.3.62f3 の batchmode で EditMode 38件成功、失敗0件（Logs/M4.xml、Logs/M4-tests.log）。大会進行、日付シードとひねり、癖モデル・判断と学習、6人分の結果と保存、フリー・日替わり・設定・ポーズ、PNGの再読み込みと寸法、投稿URLの復号を確認。
- macOSビルド成功（Logs/M4-mac.log、Builds/macOS/KaoDeBabanuki.app）。WebGLビルド成功（Logs/M4-web.log、Builds/WebGL/）。
- ChromeのローカルWebGLで新規データからプロローグ・大会表・全6人の守りと攻め・結果・勝利後会話・エンディング・タイトル復帰を通した。画面進行の再現には F2 の配り固定と F3 の人間モードを使用。AIの判断はEditModeテストで別途確認した。
- 仕様の仮解釈は CHANGES.md の Q-004〜Q-006 に記録。

### M4 追補

- Q-004・Q-006 の回答に従い、本日の相手は鏡を除く5人から選び、旧セーブの守り回数は特徴ごとの観測回数の最大値から引き継ぐ。両箇所の仕様質問コメントを削除した。
- Q-005 の8行を DIALOGUE.md の原文どおりに取り込み、GameData の必須台詞IDに追加した。吹き出しでは鼻息専用の台詞を優先し、専用台詞がなければ通常の根拠台詞、それもなければ手帳の短文を使う。
- Unity 2022.3.62f3 の batchmode で EditMode テスト45件成功、失敗・スキップ0件（Logs/M4-addendum.xml）。追加7件で、6人それぞれの到達可能な特徴・符号（日替わりの目線と学習反転を含む）、鼻息の台詞選択、ゲンさんの口の反転後の台詞IDと本文を確認した。
- 同じ Unity の batchmode で macOS ビルド成功（Logs/M4-addendum-mac.log、Builds/macOS/KaoDeBabanuki.app）、WebGL ビルド成功（Logs/M4-addendum-web.log、Builds/WebGL/）。

## v1.3 調整（2026-11-21）

- 表情キー1〜4で口と眉を0.15秒の easeOutQuad で切り替える。同じキーで「ふつう」に戻り、ホイール・Q/A/W/Sの微調整で選択を解除する。眉の右ドラッグを廃止し、タイトル・守りの操作案内とハル戦の TUT_3 を更新した。
- 守りの指の訪問は3〜4回、滞在は1.6〜2.4秒。読み札には日替わりのひねりを適用した後の重みを使い、ドキドキゲージには0.35の汗の線を追加した。
- トメ戦の pressure を0.9に変更。初回の守りでは指を止め、鼻と汗の線を芥子色の揺れる枠で示す。2段階の説明が終わると表示済みを保存し、学習リセット後も保持する。大会の再戦前には1敗から HINT_tome を表示する。
- Unity 2022.3.62f3 の batchmode で EditMode テスト60件成功（追加15件、失敗・スキップ0件、Logs/v1.3.xml）。表情4種の値・補間・再押下と微調整、6人の読み札と日替わり目線、トメの説明フラグの再読込・学習リセット、1敗時のヒントを確認した。
- 元プロジェクトはエディターで開かれていたため最初の batchmode は起動時に終了した（Logs/v1.3-editor-lock.log）。同一の Assets・Packages・ProjectSettings の一時コピーでテスト、macOS・WebGL ビルドを実施。両ビルド成功（Logs/v1.3-mac.log、Logs/v1.3-web.log）。成果物を Builds/macOS/KaoDeBabanuki.app と Builds/WebGL/ に反映し、コピー元との一致を確認した。

## v1.4 調整（2026-11-21）

- 目線はマウス、表情はホイールの1軸（代替は矢印と Q/A）。口と眉を expr から求め、直近0.5秒の表情変化の総量と方向反転で変顔を判定する。設定にホイールの向きの反転を保存する。旧セーブでは初期値のオフになる。
- 守りのドキドキを目線と指の位置から計算し、相手の生理反応の根拠を汗と赤面に変更した。読み札の表記は「汗」。息ゲージ・深呼吸・鼻のふくらみ・ぷはっと、それら専用の音・演出・実況・根拠台詞を削除した。
- ハル戦のチュートリアル、トメ戦の初回説明と汗の強調枠、敗戦ヒント、勝利後の会話、タイトルと守りの操作案内を v1.4 に合わせた。
- Unity 2022.3.62f3 の batchmode で EditMode テスト68件成功、失敗・スキップ0件（Logs/v1.4.xml）。表情から口・眉への変換、補間と保持、目線と指の4通り、中央の目線境界、変顔の移動量・方向反転・判定の失効を確認した。
- トメ戦では、指の移動中は中央、滞在中は反対側のカードを見る操作を60fpsで再現した。訪問回数・滞在時間・訪問順を固定シードで変え、実装の判断式が返すジョーカー選択確率を左右各512回で平均すると、左94.27%、右94.63%だった。
- 元プロジェクトに Unity のロックがあったため、Assets・Packages・ProjectSettings の一致を確認した一時コピーで検証した。macOS・WebGL ともに batchmode ビルド成功（Logs/v1.4-mac.log、Logs/v1.4-web.log）。両成果物を Builds/macOS/KaoDeBabanuki.app と Builds/WebGL/ に反映し、ビルド元との一致を確認した。

## v1.5 スマホ対応（2026-11-21）

- 左パッドの相対目線移動と右つまみの表情操作、同時タッチ、選択と確定を分けた攻めのタップ、タッチ用操作案内・チュートリアル・一時停止札を追加した。合成マウスイベントを無効にした。
- 縦向きの案内中はゲーム時間を停止する。スマホは30fps、短辺600 CSS px未満では対象の文字を拡大し、スマホの結果には画像保存を表示しない。
- Unity 2022.3.62f3 の batchmode で EditMode 69件成功、失敗0件（Logs/v1.5.xml）。2本の指が境界をまたいでも役割を維持することを確認。macOS・WebGL ビルド成功（Logs/v1.5-mac.log、Logs/v1.5-web.log）。iOS・Androidの実機確認は未実施。

## v1.6 オンライン対戦（2026-11-21）

- タイトルから合言葉の部屋作成・数字札での入室・先着順マッチングに進める。相手の顔とカーソルを送受信し、配り、2〜15秒の選択期限、決定演出、シャッフル、勝敗、再戦をサーバーで進行する。ジョーカー位置は持ち主のみに送信する。
- オンライン結果には自分の守りの勝負顔、引かせた回数、独立した通算勝敗を表示。PCの画像保存・投稿画面、スマホの投稿画面を接続した。再接続中の時計と待合室の扱いは CHANGES.md の Q-007・Q-008 に記録した。
- Node.js 20.20.2 の node:test は5件成功。部屋・待ち行列、手札の秘匿、手番と結果、再戦、再接続の期限と時計復元、部屋の失効、バージョン、ping/pong、毎秒40通・512バイトの制限を確認した。公開手順は Server/README.md に記載。接続先は開発用の ws://localhost:8787。
- Unity 2022.3.62f3 の batchmode で EditMode 72件成功、失敗0件（Logs/v1.6.xml）。初回のオンライン配りでAI用プロフィールを参照していた問題を修正し、対戦画面を開く回帰テストを追加した。
- ローカルの Node.js 20 サーバー、Unity Editor のプレイモード（ClientWebSocket）、Chrome の WebGL ビルド（ブラウザの WebSocket）を同時に動かした。4桁の数字札からの合言葉対戦と「だれかと」の両方で、2画面が結果まで到達した。デスクトップ WebGL の保存ボタンから1200×675のPNGをダウンロードし、寸法を確認した。
- 両者の「もう一度」で再戦成立後に Chrome を終了。15.081秒後に Editor に「相手の通信が切れました。あなたの勝ちです」が表示され、通算に勝ちが1件加わった。検証用の Editor セーブは終了時に元の値に戻した（Logs/v1.6-peer.xml、Logs/v1.6-browser.log）。
- 最終版の macOS・WebGL ビルドは両方成功（Logs/v1.6-mac.log、Logs/v1.6-web.log）。Chrome のモバイルエミュレーション（850×390 CSS px）でもタップで会話・大会表・守りへ到達し、左パッドと右つまみの同時スワイプで目線が右へ動き、笑顔になった。小画面の得点札、縦向きの全面案内・横向き復帰、守りの一時停止札も画面で確認した（Logs/v1.6-mobile.log）。iOS Safari・Android Chrome の実機確認は未実施。

## v1.6.1 音の差し替え（2026-11-21）

- BGM・ジングル・SE は Resources/Audio の同名ファイルを優先し、音量は Resources/Data/audio.json の24個の ID で指定できる。シャッフル、汗、メガネ、しゃぼん玉、オンラインの残り5秒、マッチ成立の各場面に仮音を追加した。
- Unity 2022.3.62f3 の batchmode で EditMode 77件成功、失敗0件（Logs/v1.6.1-audio.xml）。一時 WAV を使って3種の差し替え・欠落時の動作、インポート設定、ID 別音量、0.5秒のクロスフェード、溜めの0.2秒での半減と0.4秒での復帰を検証した。
- macOS・WebGL の batchmode ビルドが成功した（Logs/v1.6.1-mac.log、Logs/v1.6.1-web.log）。本番音源を含まない WebGL 開発ビルドの全ファイルは合計57,362,270バイト（54.7 MiB）。両方のビルドでクレジットの収録を確認した。Docs/AUDIO_CREDITS.md は未提供のため、今回はフォント表記のみ。本番音源を使った聴感上の音量合わせは未実施。

## M5　公開準備（2026-11-21）

### 本番音源と音量

- 24点すべてで ID と同名の AudioClip が読み込まれること、BGM は Streaming、SE・ジングルは Decompress On Load、WebGL 品質は 0.5 であることを Unity の EditMode テストで確認した。
- 原音を Core Audio で16ビット PCM にデコードし、全チャンネルの最大絶対値をピーク、曲全体の二乗平均平方根を RMS として dBFS に換算した。右2列は ID 別ゲイン適用後の値。ゲーム内の音量設定を最大とした単音の値で、複数音の同時再生は含まない。
- 残響や前後の無音が長い効果音は全体 RMS だけで上げすぎないよう、50 ms 窓の RMS が最大窓の8%を超える部分も測定した。その区間の目標を BGM −23、ジングル −19、通常 SE −17 dBFS、カーソル・指・泡・時計は −22 dBFS とした。最終ゲインは BGM ピーク −12、ほかは −7 dBFS を上限とし、原音より増幅しない。

| ID | 原音ピーク dBFS | 原音 RMS dBFS | audio.json | 調整後ピーク dBFS | 調整後 RMS dBFS |
|---|---:|---:|---:|---:|---:|
| BGM_TITLE | 0.0 | -13.3 | 0.251 | -12.0 | -25.3 |
| BGM_MATCH | -0.1 | -18.0 | 0.254 | -12.0 | -29.9 |
| BGM_STORY | -0.2 | -16.4 | 0.258 | -12.0 | -28.1 |
| BGM_FINAL | 0.0 | -12.6 | 0.251 | -12.0 | -24.6 |
| JINGLE_WIN | -1.8 | -19.0 | 0.550 | -7.0 | -24.2 |
| JINGLE_LOSE | 0.0 | -22.0 | 0.447 | -7.0 | -29.0 |
| SE_CURSOR | -10.1 | -26.5 | 1.000 | -10.1 | -26.5 |
| SE_CLICK | -0.1 | -22.3 | 0.452 | -7.0 | -29.2 |
| SE_FINGER_MOVE | -12.4 | -34.8 | 1.000 | -12.4 | -34.8 |
| SE_TENSION | -6.5 | -19.3 | 0.942 | -7.0 | -19.8 |
| SE_DRAW | -5.8 | -39.3 | 0.870 | -7.0 | -40.6 |
| SE_JOKER | -5.0 | -20.0 | 0.594 | -9.5 | -24.5 |
| SE_PAIR | 0.0 | -23.4 | 0.447 | -7.0 | -30.4 |
| SE_LAUGH | -3.0 | -26.5 | 0.633 | -7.0 | -30.5 |
| SE_KACHI | 0.0 | -19.0 | 0.447 | -7.0 | -26.0 |
| SE_SHUTTER | -0.7 | -23.1 | 0.486 | -7.0 | -29.4 |
| SE_STAMP | -2.9 | -24.8 | 0.622 | -7.0 | -28.9 |
| SE_HEARTBEAT | -0.4 | -15.0 | 0.466 | -7.0 | -21.7 |
| SE_SHUFFLE | -6.0 | -35.5 | 0.891 | -7.0 | -36.5 |
| SE_SWEAT | -4.3 | -34.4 | 0.730 | -7.0 | -37.1 |
| SE_KUI | -8.6 | -23.9 | 1.000 | -8.6 | -23.9 |
| SE_BUBBLE | -11.8 | -33.6 | 1.000 | -11.8 | -33.6 |
| SE_TIMER | -2.6 | -31.2 | 0.601 | -7.0 | -35.7 |
| SE_MATCHED | -1.7 | -23.2 | 0.541 | -7.0 | -28.5 |

- タイトルと決勝のループ区間と再生方法は CHANGES.md の「M5　本番音源のループ区間」に記録。原音は準備コミットから変更していない。Chrome で初回の終端まで実時間再生し、タイトルは21.726秒、決勝は40.563秒へシークした。各シーク後も再生位置が進行し、同時に再生中のメディア要素は1つだった（`Logs/M5-identified-title.log`、`Logs/M5-identified-final.log`）。
- クレジットはフォント3書体の著作権表示と、音楽・効果音の作者・配布元・素材ページをページ送りで表示する。音源表24行の作者と URL をテストで照合し、ブラウザでフォントのページと音のページを撮影した。

### 公開ビルドの容量

- WebGL は開発オプションなし、Gzip、Decompression Fallback オフ。以下は unityroom に渡す前の `Builds/WebGL/` 全体の実ファイルサイズ。比較は同じ本番音源24点を含む。
- 従来の開発ビルド 65,722,233 バイト → Gzip のリリース 28,279,542 バイト（37,442,691 バイト減）→ 素材最適化後 **19,139,633 バイト（19.14 MB、18.25 MiB）**。素材最適化などでさらに 9,139,909 バイト、全体で 70.9% 削減した。
- 見出し用3フォントにゲームが使う文字を収録し、TTF 合計を 19,897,508 から 1,471,628 バイトへ縮小した。本文の Zen Kaku Gothic New Bold は全文字を保持し、見出しのフォールバックにも指定した。元 TTF を保持し、OFL ライセンス原文3点を両配布物の StreamingAssets/Licenses に同梱。動的 TMP アトラスには使用時に字形を追加する。
- 舞台照明テクスチャ2枚を WebGL で最大1024に制限した。Unity のビルド内訳では各7.9 MiB から各2.3 MiB。光の階調を保つため RGBA32 と配信用 Gzip を使い、文字・人物の紙素材は元の設定とした。音声は音質0.5で目安の30 MBを満たした。

| 配布ファイル | バイト |
|---|---:|
| `Build/WebGL.data.gz` | 13,866,121 |
| `Build/WebGL.framework.js.gz` | 74,197 |
| `Build/WebGL.loader.js` | 20,680 |
| `Build/WebGL.wasm.gz` | 5,144,347 |
| `StreamingAssets/Licenses/delagothicone_OFL.txt` | 4,392 |
| `StreamingAssets/Licenses/shipporiminchob1_OFL.txt` | 4,399 |
| `StreamingAssets/Licenses/zenkakugothicnew_OFL.txt` | 4,401 |
| `TemplateData/MemoryProfiler.png` | 665 |
| `TemplateData/favicon.ico` | 2,305 |
| `TemplateData/fullscreen-button.png` | 175 |
| `TemplateData/progress-bar-empty-dark.png` | 96 |
| `TemplateData/progress-bar-empty-light.png` | 109 |
| `TemplateData/progress-bar-full-dark.png` | 74 |
| `TemplateData/progress-bar-full-light.png` | 84 |
| `TemplateData/style.css` | 1,428 |
| `TemplateData/unity-logo-dark.png` | 3,042 |
| `TemplateData/unity-logo-light.png` | 3,077 |
| `TemplateData/webgl-logo.png` | 2,947 |
| `TemplateData/webmemd-icon.png` | 1,670 |
| `index.html` | 5,424 |
| **合計** | **19,139,633** |

### 画面とリリースの確認

- Chrome の WebGL で 1280×720、1920×1080、1280×800、1440×900、850×390 CSS px（Android のユーザーエージェント、タッチ、DPR 1）を確認した。撮影用ビルドから通常の画面生成処理を呼び、各解像度でタイトル、会話、大会表、守り、攻め、結果、クレジット、待合室の8画面と音のクレジットを保存した（`Logs/M5-screens/`）。スマホはブラウザのエミュレーション。
- タッチでは一時停止札が局ロゴを隠し、右のつまみが読み札とヒントの台紙にかかったため、装飾と台紙を移動した（Q-009）。再撮影で文字・操作札の収まりを確認した。16:10 は上下、横長スマホは左右に舞台の余白が出る。
- `online.json` の接続先は空。公開版タイトルでは「準備中」、エディタ・開発版では空のときだけローカル中継を使う。WebGL の配布データ内の IL2CPP メタデータと、両プラットフォームのゲームアセンブリで開発用 URL とプレイログの文字列、撮影・デバッグ機能の除外を確認した。待合室の写真は撮影用ビルドのもの。公開用ビルドでもタイトルの無効ボタンを押して同画面に留まること、設定から音のクレジットまで移動できることを別途確認した。
- Unity 2022.3.62f3 の batchmode で EditMode 80 件成功、失敗 0 件（`Logs/M5-tests.xml`）。macOS と WebGL のリリースビルドが成功（`Logs/M5-mac.log`、`Logs/M5-web-release.log`）。Windows 用ビルドサポートは未導入。成果物は `Builds/macOS/KaoDeBabanuki.app` と `Builds/WebGL/`。

## v1.6.2　鳴らす音を最低限に（2026-11-21）

Codex が実装とテスト・ビルドまで行い、使用上限に達したため、成果の確認・記録・コミットを Claude が引き継いだ。

- 鳴らす音を SPEC 10-4 の11個（BGM_TITLE、BGM_MATCH、JINGLE_WIN、JINGLE_LOSE、SE_CLICK、SE_DRAW、SE_PAIR、SE_JOKER、SE_LAUGH、SE_TIMER、SE_MATCHED）に限定した。廃止の13個は呼び出しを削除し、`SfxSynth` は audio.json に無い ID を仮音でも鳴らさない。汗・しゃぼん玉・メガネ・ハンコ・脈打ちなどの見た目の演出は残した。
- BGM は試合以外すべてで BGM_TITLE（画面が変わっても鳴らし直さない）、試合中（決勝・オンライン・日替わりの試合）は BGM_MATCH。結果ではジングルの前に BGM を止め、ジングル後は無音、次の画面で BGM をフェードイン。判断前に BGM を50%に下げる動きは残した。
- bon dance のループ区間（21.7〜83.7秒）は維持し、絵巻物のループ処理と SHA-256 照合を削除した。
- 廃止した13個の音声ファイルと .meta を削除し、audio.json とクレジット画面から外した。クレジットの見出しは「OpenTracks（旧 DOVA-SYNDROME）」のみ。
- 設定の初期値を BGM 6、SE 8 にした。音量の項目を持つ既存セーブはその値のまま、音量の項目が無い古いセーブは従来どおり10として読む。
- テスト・ビルドは、エディタが開いていて本体のプロジェクトを batchmode で開けなかったため（`Logs/v1.6.2-editor-lock.log`）、同じ内容のコピー（Assets・ProjectSettings の差分なしを確認）で実行した。
  - EditMode 84件成功、失敗0件（`Logs/v1.6.2-tests.xml`）
  - macOS・WebGL のリリースビルドが成功（`Logs/v1.6.2-mac.log`、`Logs/v1.6.2-web.log`）。成果物は `Builds/macOS/KaoDeBabanuki.app` と `Builds/WebGL/`
- WebGL の `Builds/WebGL/` 全体：M5 の 19,139,633 バイト → **13,822,909 バイト（13.82 MB）**、5,316,724 バイト減。
  - `Build/WebGL.data.gz` 13,866,121 → 8,552,040
  - `Build/WebGL.wasm.gz` 5,144,347 → 5,141,703
- 未確認：実際に耳で聞いた音量・静かさのバランス、スマホ実機。

## 対戦サーバーの接続先を設定（2026-11-21、Claude）

- ユーザーが Render（Free、サービス名 kao-server、GitHub の別リポジトリ `kao-server` に Server/ の8ファイル）に対戦サーバーを公開した。
- `Resources/Data/online.json` の `serverUrl` を `wss://kao-server.onrender.com` にした。
- サーバーの確認：`https://kao-server.onrender.com` が「KaoDeBabanuki online」を返す。Node の ws クライアント2つで `hello`（version 1）→ `queue_join` を送り、`matched`（seat 0 / 1）と `deal` まで届くことを確かめた。ゲーム側の hello も version 1 で一致。
- エディタが開いていたため、同期したコピー（Assets・Packages・ProjectSettings を rsync、差分なし）で batchmode のリリースビルドを実行し、`Builds/` に戻した。
  - WebGL：成功（`Logs/v1.6.3-web.log`）。`Builds/WebGL/` 全体 13,823,025 バイト。配布データに接続先が含まれることを確認
  - macOS：成功（`Logs/v1.6.3-mac.log`）
- 未確認：実際のゲーム画面どうしでの対戦（端末2台）、スマホ実機。Render の無料プランは使われないと止まり、最初の接続に50秒ほどかかる。

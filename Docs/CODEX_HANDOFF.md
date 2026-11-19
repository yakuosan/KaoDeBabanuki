# カオでババぬき　実装依頼書（Codex向け）

この文書は、仕様が決まったゲームの実装をCodexに依頼するためのものです。
仕様を決める作業はすでに終わっています。**ここで決めるのは「どう作るか」だけで、「何を作るか」は変えません。**

## 0．最初に読むもの（この順番で）
1. [SPEC.md](SPEC.md)：ゲームの全仕様。数値、色、文言、タイミングはすべてここに書いてあります
2. [DIALOGUE.md](DIALOGUE.md)：ストーリーと全セリフ（ID付き）
3. [mockups/](mockups/)：画面モック（PNGとSVG）と、モックを作ったスクリプト `make_mockups.py`。**`mockups/v1_kids/` と `mockups/v2_gekijo/` は没になった旧スタイル、`mockups/styles/` はタッチの比較案なので、参照しないでください。**
4. この文書：作り方、フォルダ構成、マイルストーン、受け入れ基準

### 守ってほしいこと
- SPEC.md と DIALOGUE.md に書かれた値を、そのまま使ってください。
- 仕様に穴や矛盾を見つけた場合、または変えたほうがよいと思った場合は、**実装で勝手に決めずに `Docs/CHANGES.md` に書いてください**。そのうえで、いちばん無難な解釈で仮実装し、コードに `// SPEC-QUESTION:` コメントを付けてください。
- 追加のパッケージ（DOTween、Odin、外部のアセットなど）は使わないでください。1-2に挙げたものだけを使います。
- 画像生成AIや外部サービスで作った画像は使わないでください。見た目はSPEC 7章の図形の指定と、`make_mockups.py` の描き方から作ります。

---

## 1．環境
| 項目 | 値 |
|---|---|
| Unity | 2022.3.62f3。実行ファイルは `/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity`（同じフォルダに 2022.3.62f2 と 6000.3 もあるので、必ずこのパスを使う） |
| プロジェクト | `~/Desktop/Unity系/KaoDeBabanuki`（作成済み、空のプロジェクト） |
| レンダリング | Built-in Render Pipeline。正投影カメラ、orthographicSize 5.4、カメラの背景色は段ボールの色 #B5864F |
| 基準解像度 | 1920×1080。CanvasScaler は Scale With Screen Size、Match 0.5 |
| 入力 | 旧Input Manager（ProjectSettings の activeInputHandler は0のまま） |
| ビルド先 | macOS Standalone（エディタに同梱）とWebGL（モジュールはインストール済み）。WindowsとAndroidのモジュールは入っていません |

### 1-1．現在のプロジェクトの状態
`-createProject` で作った直後の状態です。`Packages/manifest.json` には組み込みモジュールしか入っていません（ugui、TextMeshPro、Test Frameworkもまだありません）。

### 1-2．追加するパッケージ（これだけ）
- `com.unity.ugui`
- `com.unity.textmeshpro`（TMP Essential Resources もインポートする）
- `com.unity.test-framework`

バージョンは、Unity 2022.3.62f3 のPackage Managerで推奨されるものにしてください。

### 1-3．ユーザーが用意するもの
- 次の3つのフォント（すべて Google Fonts、SIL Open Font License）を、`Assets/KaoDeBabanuki/Fonts/` に置きます。
  - **Dela Gothic One**（`DelaGothicOne-Regular.ttf`）：見出し、テロップ、称号
  - **Zen Kaku Gothic New**（`ZenKakuGothicNew-Bold.ttf`、`ZenKakuGothicNew-Black.ttf`）：本文、ボタン、名前札
  - **Shippori Mincho B1**（`ShipporiMinchoB1-ExtraBold.ttf`）：一文字の札、タイトルの「ババ抜き」、手帳の見出し、吊り札
- **配置済み（2026-11-20）**：4つのTTFは `Assets/KaoDeBabanuki/Fonts/` に、各フォントの OFL ライセンス文は `Assets/KaoDeBabanuki/Fonts/Licenses/` にあります（入手元：github.com/google/fonts の ofl/）。M5 のクレジット画面には、このライセンス文の著作権表記を載せてください。
- フォントがまだ置かれていない場合：TMPのフォント設定を1か所（`FontProvider`）にまとめて仮のフォントで動くようにし、`CHANGES.md` にその旨を書いて先へ進んでください。WebGLでは日本語のフォントを同梱しないと文字が表示されません。

---

## 2．フォルダ構成
```
Assets/KaoDeBabanuki/
  Scenes/Main.unity              … シーンはこれ1つ。画面はUI/オブジェクトの出し入れで切り替える
  Scripts/
    Core/      GameRoot, ScreenRouter, SaveData, FontProvider, Rng
    Face/      FaceState, FaceRig, MouthSwapper, PuppetSway, PlayerFaceInput, NervousSystem, FeatureSampler
    AI/        OpponentProfile, OpponentBrain, PlayerHabitModel, TellController, ReasonFormatter
    Match/     MatchController, CardView, HandLayout, OpponentArm, SpeechBubble, Telop, Commentary
    Screens/   TitleScreen, BoardScreen, StoryScreen, ResultScreen, SettingsScreen, PauseOverlay, DailyScreen
    Fx/        FxManager, FxClock, Tween, ScreenShake, PaperSpriteFactory, PaperShadow
    Audio/     AudioManager, SfxSynth
    Share/     ResultCapture, ShareIntent
    Debug/     DebugOverlay, PlayLogger
  Resources/Data/   opponents.json, dialogue.json
  Art/              PNG（7-8 の SVG→PNG 書き出し結果）
  Fonts/            フォントとTMPフォントアセット
  Tests/EditMode/   KaoDeBabanuki.Tests.EditMode.asmdef と各テスト
  Editor/           BuildScript（Editor専用のasmdef）
Docs/art/           SVG原画と、書き出しスクリプト
```
- 実行時のコードはアセンブリ定義 `KaoDeBabanuki.asmdef`、テストは `KaoDeBabanuki.Tests.EditMode.asmdef` に分けます。
- 名前空間は `KaoDeBabanuki.<フォルダ名>` にします。

---

## 3．設計の方針

### 3-1．ロジックと見た目を分ける
次のクラスは **MonoBehaviour にしない、純粋なC#クラス** にして、EditModeテストで検証できるようにします。
- `FaceState`：SPEC 2-2 の値をまとめた構造体
- `NervousSystem`：SPEC 2-4 のドキドキ、息ゲージ、ぷはっ、汗と赤面の計算。`Tick(dt, onJoker, breathHeld)` で進める
- `FeatureSampler`：SPEC 3-2 の M/B/P/C[c] と G の集計
- `OpponentBrain`：SPEC 3-3 の判断、3-4 の根拠、3-5 の学習、2-5 の笑わせ。乱数は `Rng` を差し込む
- `PlayerHabitModel`：SPEC 3-6
- `ReasonFormatter`：根拠からセリフIDと置き換え文字列を作る
- `MatchRules`：手札の状態遷移（SPEC 2-1）

### 3-2．見た目は図形の組み合わせで作る
- 見た目は「切り絵の紙人形劇」です（SPEC 7-1）。すべての部品は1枚の紙で、輪郭線は描きません。
- **紙片の作り方**：`PaperSpriteFactory` が、形のマスク（円、楕円、角丸長方形、しずく、帯、多角形）から、SPEC 7-1 の層（Pb / P / Pm / Ps / Pxs / Pu / Pt）の値で「切り口のノイズ」と「けば（生成りの縁）」を焼き込んだテクスチャを作ります。
  - 切り口：マスクの距離場に、周波数0.05（px単位）のパーリンノイズで ±揺れ幅/2 のずれを加えてから二値化（1pxのアンチエイリアス）。
  - けば：同じマスクを「けばの幅」だけ膨らませ、別のノイズ（揺れ幅×1.6）でガタつかせた形を生成りで塗り、その上に本体を重ねる。
  - 生成したテクスチャは、形・大きさ・色・層の組み合わせでキャッシュします。
- **影**：`PaperShadow` が、スプライトのアルファをぼかしたテクスチャ（ボックスぼかし3回で、SPEC の標準偏差に近づける）を作り、#1E1208・層の濃さ・層のずれで後ろに置きます。PNGの素材にも同じ方法で影を付けます。影を動かすのは FX_HOVER（ずれ2倍）とボタンの押下（ずれ半分）だけです。
- 顔（SPEC 7-3）は、紙片を部品ごとに別の SpriteRenderer で重ねて作ります。口だけは、9枚＋開き2枚のスプライトを差し替えます（`MouthSwapper`：ヒステリシスとパタッのアニメーション）。まぶたは SpriteMask で白目の形にクリップします。`mockups/make_mockups.py` の `face()` と `mouth_piece()` が正確な描き方の見本です。
- 紙の粒子（FX_GRAIN）は、画面の最前面に置いたタイル状のノイズ画像（不透明度11%）です。
- 舞台の暗転（FX_DECIDE）の彩度40%は、カメラの `OnRenderImage` と簡単なシェーダーで実装します。照明の絞りは FX_SPOT の画像の拡大縮小と不透明度で表現します。Built-in RP なので Post Processing パッケージは使いません。
- コマ落とし（1秒12コマ）は、演出用の時間 `FxClock.Stepped = floor(t×12)/12` を1か所で提供し、演出と人形の揺れはそれを使います。顔のパーツの追従、カーソル、ボタンのホバーには使いません。
- 髪、服、カード、背景、ロゴなど形が複雑なものは、SVGで原画を作ってPNGに書き出します（4章）。
- Sorting Layer：`BG`、`Opponent`、`Kotatsu`、`Table`（腕とカード）、`Curtain`（舞台の幕と照明）、`Wipe`、`UI`、`Fx`、`Grain`。描画順はSPEC 7-5のとおりです。各紙片の影は、同じ Sorting Layer で order を1つ下げて置きます。
- UIは uGUI と TextMeshPro で作ります。ワイプ内の顔は、ワールド空間のスプライトで描きます（RenderTextureは使いません）。

### 3-3．アニメーション
- 自前の小さな `Tween`（コルーチンで、easeInOutSine / easeOutBack / easeInQuad を持つ）を使います。
- 画面の状態遷移はコルーチンの順次処理で書きます。各ステップの時間はSPEC 8章と9章の値を使います。

### 3-4．データ
- `opponents.json`：SPEC 4-1 の表をそのままJSONにします（重み、初期の信念、学習する特徴、閾値、laughWeak、pressure、ε、攻めのクセの種類）。
- `dialogue.json`：DIALOGUE.md の全IDを `{ "id": ..., "speaker": ..., "lines": [...] }` で持ちます。プールは配列にします。
- 起動時に、コードから参照しているIDがすべて存在するかを確認し、欠けていればエラーログを出します（テストでも確認します）。

### 3-5．保存
PlayerPrefs に、1つのキー `kdb_save_v1` でJSON文字列を保存します（SPEC 5-7 の項目）。

### 3-6．デバッグ機能（開発ビルドとエディタだけ）
| キー | 機能 |
|---|---|
| F1 | DebugOverlay：FaceState、nervous、各カードの特徴量、各特徴の寄与、E、pLeftJoker、信念と miss_k を表示 |
| F2 | 次の配りでJOKERを左に固定、もう一度押すと右に固定、3回目で解除 |
| F3 | 人間モード：守りでAIの代わりに、隣の人がクリックしてカードを引く（検証テスト1で使う）。指の動きはAIと同じ |
| F4 | 時間の速さを ×1 / ×2 / ×0.5 で切り替え |
| F5 | 現在の相手の学習状態をリセット |

`PlayLogger` は、守りが終わるたびに `Application.persistentDataPath/playlog.csv` に1行追記します。項目は、時刻、相手、M/B/P/C の左右の値、G、E、選んだ側、真実、根拠、笑わせの有無、試合の結果です。

---

## 4．アセットの作り方（SVG→PNG）
1. `Docs/art/make_art.py` を作ります。`Docs/mockups/make_mockups.py` の関数（`face`、`card`、`background`、`kotatsu_front` など）を import して流用し、SPEC 7-8 の一覧にある個別のアセットをSVGで書き出します。
   - 髪と服は、顔の座標系（頭の半径＝1）で描き、頭の中心が画像の中心に来るようにします。
   - 紙の表現は、`make_mockups.py` の `paper_filter()` から**影を除いた**フィルタ（`defs(shadow=False)`、`svg(..., shadow=False)`）で、切り口とけばだけをPNGに焼き込みます。**影は必ずUnity側（`PaperShadow`）で付けます。** PNGに影を焼き込まないでください。
   - 紙の層は SPEC 7-8 の表と 7-1 の層の表に合わせます（髪・服は P、口は Ps、カードは Pm など）。
   - けばが画像の端で切れないように、各PNGの周囲に「けばの幅＋揺れ幅」以上の透明な余白を取ります。
2. PNGへの書き出しには、このMacにある Google Chrome のヘッドレス機能を使います。
   ```
   "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" --headless=new --disable-gpu --hide-scrollbars --default-background-color=00000000 --window-size=<幅>,<高さ> --screenshot=<出力.png> file://<入力.svg>
   ```
3. 書き出したPNGは `Assets/KaoDeBabanuki/Art/` に置きます。インポート設定は Sprite (2D and UI)、Pixels Per Unit 100、Filter Bilinear、圧縮なしです。

---

## 5．マイルストーン
各マイルストーンの終わりに、次のことをしてください。
- EditModeテストをすべて通す
- EditModeテストとmacOSビルドを batchmode で実行し、結果を記録する。コマンドの例：
  ```
  U=/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity
  "$U" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml -logFile Logs/editmode.log
  "$U" -batchmode -quit -projectPath . -executeMethod KaoDeBabanuki.Editor.BuildScript.BuildMacOS -logFile Logs/build_macos.log
  ```
  - Unityのエディタを開いたままだと batchmode は起動できません（プロジェクトがロックされる）。失敗したらログを確認し、ユーザーにエディタを閉じるよう PROGRESS.md で伝えてください。
  - ビルドの出力先は `Builds/`（git の管理外）。
- `Docs/PROGRESS.md` に、やったこと、未解決の点、確認してほしい点を書く

### M0　土台（目安：半日）
- パッケージの追加、フォルダとasmdefの作成、`Main.unity`、カメラとCanvasの設定
- `FontProvider`、`PaperSpriteFactory`、`PaperShadow`、`FxClock`、`Tween`、`Rng`、`SaveData` の雛形
- エディタのメニュー `KaoDeBabanuki/Build macOS` と `KaoDeBabanuki/Build WebGL`。中身は `Assets/KaoDeBabanuki/Editor/BuildScript.cs`（Editor専用のasmdef）の static メソッド `KaoDeBabanuki.Editor.BuildScript.BuildMacOS()` / `BuildWebGL()` にして、batchmode の `-executeMethod` からも呼べるようにする。出力先は `Builds/macOS/` と `Builds/WebGL/`
- **受け入れ基準**：空の画面が段ボールの色 #B5864F で起動し、macOSビルドが通る。テスト用のシーンで、7つの層の紙片（円）が、モック（mockups/0X_*.png）と同じ見え方のけばと影で並ぶ

### M1　顔のサンドボックス（目安：1日）
- `FaceRig`（SPEC 7-3 のすべてのパーツ、口の差し替え、まばたき、追従のlerp、人形の揺れ）、`PlayerFaceInput`（SPEC 2-3）、`NervousSystem`（SPEC 2-4）
- 仮の画面：ワイプとカオルの顔、ドキドキゲージと息ゲージ。デバッグキー `N` を押している間は「指がJOKERの上にある」状態にする
- テスト：NervousSystem の数値（押しっぱなしの時間とnervous、ぷはっの発生、汗の閾値）、`MouthSwapper` の index の計算とヒステリシス（境界付近で値を細かく往復させても、0.08秒に1回より多く替わらない）
- **受け入れ基準**：
  - マウスとキーボードの両方で、目線、口、眉、深呼吸を操作できる
  - `N` を押し続けると、汗が3段階で出る
  - 深呼吸で鼻がふくらみ、3秒でぷはっが起きる
  - ホイールで口が9段階に「パタッ」と替わり、汗が糸に吊られて降りてくる

### M2　ハルちゃんとの1試合（目安：1〜2日）
- `MatchRules`、`MatchController`（守り、攻め、繰り返し、勝敗）、`CardView`、`HandLayout`、`OpponentArm`、`SpeechBubble`、`Telop`
- `FeatureSampler`、`OpponentBrain`（判断と根拠のみ、学習なし）、`TellController`（ハルちゃんの分）、笑わせ
- チュートリアル（SPEC 5-3）
- 背景、こたつ、カード、ハルちゃんの見た目（4章のSVG→PNG）
- 仮の効果音（`SfxSynth`、SPEC 10章）
- テスト：
  - 判断の式：特徴を固定したときの pLeftJoker が、手計算の値と一致する（3ケース以上）
  - 根拠の選び方
  - 笑わせの成立と、1試合1回の制限
  - 手札の状態遷移
- **受け入れ基準**：
  - SPEC 6-4、6-5 とモック 03、04 に近い画面で、ハルちゃんと最後まで対戦できる
  - ハルちゃんは、にこにこしていたほうを高い確率で引く
  - 根拠の吹き出しが毎回出る

### M3　検証版（目安：2日）← ここで一度止めて、ユーザーがテストします
- タクミとトメばあちゃん（見た目、AI、攻めのクセ、カチッ）
- 学習（SPEC 3-5）と、その保存
- 結果画面（SPEC 6-6）：称号、勝負顔（顔の状態を保存して、小さい FaceRig で再描画）、相手のメモ、次へ / もう一度
- タイトル（「大会に出る」だけ有効）と、3人の順番の進行。会話は試合前の数行だけ
- エフェクト：FX_HOVER / FX_SWEAT / FX_DECIDE（舞台の暗転：照明の絞り、彩度40%、黒い紙の三角片、吊り札「運命の一枚」） / FX_JOKER_DRAWN / FX_PAIR / FX_LAUGH / FX_KACHI / FX_SNAPSHOT / FX_MOUTH_SWAP
- 舞台の幕、照明、紙の粒子のオーバーレイ（SPEC 7-5、7-1）
- `DebugOverlay` と `PlayLogger`、人間モード（F3）
- テスト：学習（2回はずれたら反転、持ち越し）、称号の判定、セリフIDが全部そろっていること
- **受け入れ基準**：
  - 3人と続けて対戦でき、負けたら再戦できる
  - タクミに同じ目線の作戦を3回続けると、読み方が反転してセリフ takumi_LEARN_GAZE が出る
  - トメばあちゃんには表情の演技が効かず、深呼吸のタイミングで結果が変わる
  - playlog.csv に1守りにつき1行記録される
  - WebGLビルドが通り、日本語が表示される（フォントが置かれている場合）

### M4　完成版（目安：3〜4日）
- 残りの3人（ミサキ、ゲンさん、かがみのカオル）、PlayerHabitModel
- 大会表、会話画面（全ストーリー）、エンディング、ヒント
- フリー対戦、本日の相手、設定、ポーズ
- 残りのエフェクト（SPEC 9章すべて）と効果音
- 結果画像の保存と、Xへの投稿（SPEC 5-6）
- **受け入れ基準**：SPEC の全項目が実装され、タイトルからエンディングまで通しで遊べる

### M5　公開準備（目安：1日）
- WebGLビルドの最適化（圧縮はGzip、unityroomの容量制限内に収める）
- 解像度の違い（1280×720、1920×1080、16:10）でUIが崩れないことの確認
- クレジット画面（フォントのライセンス表記）

---

## 6．検証のテスト
M3が終わったら、ユーザーが次の3つのテストを行います。実装は、これらを行える状態にしてください。

1. **人間を相手にするテスト**：F3の人間モードで、隣の人が顔を読んでカードを引きます。人間が顔を読めるか、だませるか、表情パーツの表現力が足りるかを確かめます。
2. **AI相手のテスト**：5人に、3人の相手とそれぞれ10回ずつ守ってもらいます。playlog.csv から次の値を出します。
   - 守り側の勝率が40〜65%に収まるか
   - 試合中に作戦を変えた回数
   - 遊んだ後に「相手が何を見ていたか」を正しく言えた人が半数以上いるか（これは聞き取り）
3. **途中から見るテスト**：1分の録画を途中から見せて、状況が分かるかを確かめます。

---

## 7．Codexへの最初のメッセージ（このまま貼ってください）

起動のしかた（ユーザーが行う）：
```
cd ~/Desktop/Unity系/KaoDeBabanuki
codex -m gpt-6.2-astra
```
- リポジトリ直下の `AGENTS.md` を、Codexは自動で読みます（守ることの要約）。
- Unity の batchmode は `~/Library` の下（ライセンス、キャッシュ、ログ）にも書き込むため、標準のサンドボックス（workspace-write）では失敗することがあります。その場合は、Codexが求める許可を承認するか、`--sandbox danger-full-access` で起動してください。
- 作業を始める前に、Unity エディタでこのプロジェクトを閉じておいてください（batchmode がロックで失敗します）。

```
~/Desktop/Unity系/KaoDeBabanuki で、Unity 2022.3.62f3 のゲーム「カオでババぬき」を実装してください。

仕様はすべて決まっています。次の順に読んでから始めてください。
1. Docs/SPEC.md（全仕様。数値・色・文言・タイミングはここが正）
2. Docs/DIALOGUE.md（全セリフ）
3. Docs/mockups/（画面モックのPNGとSVG、生成スクリプト）
4. Docs/CODEX_HANDOFF.md（作り方、フォルダ構成、マイルストーン、受け入れ基準）
（要約はリポジトリ直下の AGENTS.md）

ルール：
- 仕様を勝手に変えないこと。疑問や改善案は Docs/CHANGES.md に書き、無難な解釈で仮実装してコードに // SPEC-QUESTION: を付けること。
- 追加パッケージは com.unity.ugui / com.unity.textmeshpro / com.unity.test-framework のみ。
- ロジック（NervousSystem、FeatureSampler、OpponentBrain、PlayerHabitModel、MatchRules）は純粋なC#にして、EditModeテストを書くこと。
- 各マイルストーンの終わりに、EditModeテストとmacOSビルドを batchmode で実行し、結果を Docs/PROGRESS.md に書くこと。
- マイルストーンごとに git でコミットすること（push はしない）。Docs/SPEC.md・DIALOGUE.md・mockups/ は編集しないこと。

まず M0〜M3（検証版）まで進めて、M3が終わったら止めて報告してください。
```

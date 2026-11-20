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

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

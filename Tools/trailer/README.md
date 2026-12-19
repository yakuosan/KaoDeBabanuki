# 紹介ムービーの作り方（Claude が 2026-11-22 に作成）

ゲーム本体には入れません。ビルド用の一時コピーにだけ入れて使います。

1. プロジェクトを一時フォルダにコピーする（Library ごと）
2. `TrailerInput.cs` と `TrailerDirector.cs` を `Assets/KaoDeBabanuki/Scripts/Trailer/` に、`TrailerBuild.cs` を `Assets/KaoDeBabanuki/Editor/` に置く
3. コピー側のコードに、台本から操作するためのフックを足す（`TrailerInput` を検索すると分かる箇所）
   - PlayerFaceInput.Tick（カーソルとホイール）、MatchController（Confirm、Deal、守りの指の訪問と決定、Boot）、SaveData.Load/Store（本物のセーブを使わない）、Verification の LogPath、SfxSynth.Play/Music（鳴った音の記録）
   - ムービーでは、ゲンさんのしゃぼん玉の線の太さを `.016f` にしている（FinalEffects.cs）
4. `-executeMethod KaoDeBabanuki.Editor.TrailerBuild.Build` で開発ビルドを作る
5. `Trailer.app/Contents/MacOS/カオでババぬき -batchmode -trailer -trailerOut <出力先>` で撮影（1920×1080、30fps の JPEG と events.tsv）
6. `python3 post.py <出力先> <プロジェクト>`：スマホの場面を足し、音を重ねる（mix.wav、framelist.txt）
7. `swiftc -O encode.swift -o encode` → `./encode framelist.txt mix.wav 出力.mp4`

## 締め動画（3〜5秒）の作り方（2026-11-22 追加）

流行っている動画の後ろ（ステッチ、引用）に付ける短い映像です。15秒版から「汗をかく顔 → ハルちゃんの根拠 → 題字」を切り出し、上下に文字の板を重ねます。Unity は使いません。

```
swiftc -O Tools/trailer/endcard.swift -o /tmp/endcard
python3 Tools/trailer/endcard_plate.py generic v /tmp/plate.png
/tmp/endcard Builds/promo/kao-de-babanuki_trailer_15s.mp4 /tmp/plate.png Builds/promo/endcard_generic_v.mp4 v
```

- 文字の種類：`generic`（その顔、ゲームなら読まれてます）、`gengoka`（あなたの顔、言語化されます）、`guilty`（その顔、ギルティ）、`notext`（文字なし）
- 向き：`v` は縦 1080×1920（TikTok・インスタ）、`h` は横 1920×1080（X）
- 文字を増やすときは `endcard_plate.py` の `HOOKS` に足す。フォントに無い文字（▶ など）があると止まる
- 切り出す区間は5番目の引数で変えられる（例：`"2.8-4.0,5.8-6.6,12.5-end"`）

## SNS の連載「もしも〜多摩川」の作り方（2026-11-22 追加）

ゲームの紙人形（FaceRig）と紙の部品（Stage.Paper）で、縦 1080×1920 の短い話を撮ります。台本は `EpisodeDirector.cs` に書きます（第1話）。

1. ビルド用コピーに `EpisodeDirector.cs` を `Assets/KaoDeBabanuki/Scripts/Trailer/` に置く
2. MatchController の Boot で、起動引数に `-episode` があれば TrailerDirector の代わりに EpisodeDirector を付ける
3. `-executeMethod KaoDeBabanuki.Editor.TrailerBuild.Build` でビルド
4. `Trailer.app/Contents/MacOS/カオでババぬき -batchmode -trailer -episode -trailerOut <出力先>` で撮影（frames/ と events.tsv）
5. `python3 ep_post.py <出力先> <プロジェクト>`（BGM_TITLE ＋ 効果音で mix.wav、framelist.txt）
6. `./encode framelist.txt mix.wav body.mp4`（encode.swift は1枚目の画像の大きさで書き出す）
7. `./concat 完成.mp4 body.mp4 Builds/promo/endcard_generic_v.mp4`（最後に締め動画をつなぐ）

舞台はゲーム画面の右（設計座標 x=5000）に作り、専用のカメラで撮るので、ゲーム画面とは重なりません。

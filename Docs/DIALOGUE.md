# カオでババぬき　ストーリーと全セリフ v1.1

- v1.1（2026-11-19）：登場人物の年齢を上げ（カオルとタクミは24歳、ミサキさんは35歳、ゲンさんは67歳）、大人寄りの口調と、普通の漢字かな交じりに書き直しました。IDはv1.0と同じです。

## 書き方の決まり
- 普通の漢字かな交じりで書きます。ハルちゃんの台詞だけ、ひらがなを多くします。
- `{chosen}` は相手が選んだカードの側、`{other}` はその反対側です。どちらも「右」か「左」が入ります。
- `{name}` は相手の名前、`{n}` は回数です。
- 「プール」と書いたものは、その中からランダムに1つ選びます。直前と同じ行は選びません。
- 実装では、この表をそのままJSON（`Assets/KaoDeBabanuki/Resources/Data/dialogue.json`）にします。IDはキーとして、表のとおりに使ってください。
- 話者：kaoru＝カオル、ana＝寿アナ、kaicho＝松田会長、ほかは相手のID
- 口調の方針：**大人が、ババ抜きの最後の一番に本気で挑んでいる**。台詞は真面目に、状況はばかばかしく。ツッコミは実況と解説が担当します。

---

## 1．ストーリーの流れ

### PROLOGUE（初めて「大会に出る」を選んだ時）
| ID | 話者 | 台詞 |
|---|---|---|
| PRO_01 | ana | こたつTV、生放送です。今年もこの夜がやってまいりました。第三十八回、町内年忘れ「顔ババ抜き大会」！ |
| PRO_02 | ana | ルールは一つ。ババ抜きの最後の一番だけを戦います。カードは選べません。ジョーカーを引かせる武器は……顔！ |
| PRO_03 | kaicho | 顔に出たら負け。顔で騙せたら勝ち。大人が本気でやるから面白いんですよ |
| PRO_04 | kaoru | 今年こそ優勝して、みかん一年分をもらう。……あと、顔に出るって言われるのを終わりにしたい |
| PRO_05 | ana | エントリーナンバー1番、カオルさん二十四歳！ 営業一年目、顔に出すぎて商談が一度もまとまっていません！ |
| PRO_06 | kaoru | 紹介が余計です。……顔には出さない。たぶん |

### 第1試合　ハルちゃん
| ID | 話者 | 台詞 |
|---|---|---|
| S1_PRE_01 | haru | カオルにいちゃん！ ハルね、にこにこしてるほうが いいカードって しってるの！ |
| S1_PRE_02 | kaoru | （作戦を全部言っちゃうんだ……） |
| S1_PRE_03 | ana | 第一試合は最年少、ハルちゃん五歳！ まずは顔の動かし方を確かめましょう！ |
| S1_WIN_01 | haru | えーん、にこにこしてたのにー！ |
| S1_WIN_02 | kaicho | ジョーカーの上で笑う。大人げない作戦ですねぇ。いい顔です |
| S1_LOSE_01 | haru | やったー！ にいちゃん、かおに ぜんぶ かいてあったよ！ |

### 第2試合　タクミ
| ID | 話者 | 台詞 |
|---|---|---|
| S2_PRE_01 | takumi | カオル。目は口ほどにものを言う。知ってるよな |
| S2_PRE_02 | kaoru | 知ってるけど、それが何？ |
| S2_PRE_03 | takumi | お前の目は、いつもジョーカーを見てる。十年分の観察結果だ |
| S2_PRE_04 | ana | 幼なじみ対決！ タクミさんは目線を読む男。本業はシステムエンジニアです！ |
| S2_WIN_01 | takumi | ……わざと見てたのか。俺のデータが古かったな |
| S2_WIN_02 | kaoru | 目は口ほどに嘘もつく |
| S2_LOSE_01 | takumi | ほらな。目は正直だ |

### 第3試合　トメばあちゃん
| ID | 話者 | 台詞 |
|---|---|---|
| S3_PRE_01 | ana | 第三試合は、大会十二連覇！ 町内最強の女王、トメばあちゃんの登場です！ |
| S3_PRE_02 | tome | あらまあ、カオルちゃん。立派になって。ネクタイ曲がってるよ |
| S3_PRE_03 | tome | ばあちゃんはね、顔なんて見ないの。汗を見るの。汗は正直だからねぇ |
| S3_PRE_04 | kaoru | （顔で騙せない……ってこと？） |
| S3_WIN_01 | tome | まあ……わざと汗をかいたのかい。ばあちゃん、参ったよ |
| S3_WIN_02 | kaicho | 十二連覇が止まりました。町内の歴史が変わりましたねぇ |
| S3_LOSE_01 | tome | ほら、おでこがぴかぴか。汗は正直だねぇ |

### 第4試合　ミサキさん
| ID | 話者 | 台詞 |
|---|---|---|
| S4_PRE_01 | misaki | カオルさん。過去十二年分の大会映像を集計しました。人はジョーカーの上で、顔が動きます |
| S4_PRE_02 | misaki | 動いたほうが怪しい。統計的に |
| S4_PRE_03 | kaoru | 町内会の予算で何をやってるんですか |
| S4_PRE_04 | ana | 町内会の会計係、ミサキさん！ 顔の「動き」を一円の誤差も見逃しません！ |
| S4_WIN_01 | misaki | ずっと動かれたら……データにならない。そんなの、ありですか |
| S4_WIN_02 | kaoru | ありでした |
| S4_LOSE_01 | misaki | 動いた。だから、ジョーカーじゃないほう。計算どおりです |

### 第5試合　ゲンさん
| ID | 話者 | 台詞 |
|---|---|---|
| S5_PRE_01 | gen | ふむ……事件の匂いがする |
| S5_PRE_02 | kaoru | ゲンさん、ババ抜きです |
| S5_PRE_03 | gen | 探偵は全てを見る。目、口、眉、汗、動き。そして……嘘の匂いもな |
| S5_PRE_04 | ana | 自称・名探偵のゲンさん！ 相手の顔の全てを読み、自分の顔は嘘だらけ！ |
| S5_WIN_01 | gen | ……この事件、ワシの負けだ |
| S5_WIN_02 | kaicho | ゲンさんのしゃぼん玉、正直でしたねぇ |
| S5_LOSE_01 | gen | 事件は解決した。犯人は……君の顔だ |

### 決勝　かがみのカオル
| ID | 話者 | 台詞 |
|---|---|---|
| S6_PRE_01 | ana | さあ、いよいよ決勝！ ……あれ？ 対戦相手がいません！ |
| S6_PRE_02 | kaicho | この大会にはね、決勝は奥の「鏡の間」でやる決まりがあるんですよ。三十八年前から |
| S6_PRE_03 | kaoru | 鏡の間？ |
| S6_PRE_04 | mirror | ……やっと来たね |
| S6_PRE_05 | kaoru | 僕が……いる？ |
| S6_PRE_06 | mirror | 僕は君の癖を全部知ってる。ここまでの試合、ずっと見てたから |
| S6_PRE_07 | ana | 決勝の相手は、カオルさん自身！ 自分の癖に勝てるのか！？ |
| S6_WIN_01 | mirror | ……癖を破ったね |
| S6_WIN_02 | mirror | 顔に出るのは悪いことじゃない。でも、出し方は選べる |
| S6_LOSE_01 | mirror | ほら。また同じ顔 |

### ENDING（決勝に勝った後）
| ID | 話者 | 台詞 |
|---|---|---|
| END_01 | ana | 優勝は、カオルさん！ 町内一「顔に出る男」が、町内一「顔で騙せる男」になりました！ |
| END_02 | kaicho | みかん一年分、どうぞ。重いですよ |
| END_03 | haru | にいちゃん、すごーい！ |
| END_04 | takumi | 来年までに、お前の新しい癖を集計しておく |
| END_05 | tome | いい顔になったねぇ |
| END_06 | kaoru | ありがとうございます。……あっ、今、顔に出てます？ |
| END_07 | ana | 全部出てまーす！ こたつTV、また来年！ |

### ヒント（同じ相手に2回続けて負けた時、次の試合の前に）
| ID | 話者 | 台詞 |
|---|---|---|
| HINT_haru | ana | ハルちゃんは、にこにこしているほうを引きます。ジョーカーの上で笑ってみては？ |
| HINT_takumi | ana | タクミさんは目線を読みます。わざと違うほうを見る手も……ただし、繰り返すとバレます！ |
| HINT_tome | ana | 指が♥7の上にある時にジョーカーを見つめて、わざと汗を！ 指がジョーカーに来たら、目をそらして！ |
| HINT_misaki | ana | ミサキさんは、動いたほうを怪しみます。ずっと動いていたら……？ |
| HINT_gen | ana | ゲンさんは全てを見ます。でも、ゲンさんの笑顔は嘘。しゃぼん玉をよく見て！ |
| HINT_mirror | ana | 相手はカオルさんの癖そのもの。いつもと違う顔をしてみましょう！ |

### チュートリアル（SPEC 5-3）
| ID | 台詞 |
|---|---|
| TUT_1 | マウスを動かすと、目線が動きます |
| TUT_2 | ホイールで表情。上に回して、笑ってみましょう |
| TUT_3 | ジョーカーを見つめると、ドキドキして汗が出ます。見つめてみましょう |
| TUT_4 | ホイールを素早く往復させると変顔。相手を笑わせると、そのカードを引きます |
| TUT_5 | ハルちゃんは笑っているほうを引きます。ジョーカーの上で笑ってみましょう |
| TUT_1_TOUCH | 画面の左側をなぞると、目線が動きます |
| TUT_2_TOUCH | 右のつまみで表情。上へなぞって、笑ってみましょう |
| TUT_4_TOUCH | つまみを素早く上下させると変顔。相手を笑わせると、そのカードを引きます |
| TUT_TOME_1 | トメばあちゃんは、汗をかいたほうをジョーカーだと思います |
| TUT_TOME_2 | 汗はジョーカーを見つめると出ます。指が♥7の上にある時にジョーカーを見つめて、わざと汗をかきましょう |

---

## 2．試合中の台詞（相手ごと）

各相手について、次のIDを用意します。`<id>` は相手のIDです。
- `<id>_HOVER`：指がカードの上にある時のつぶやき（プール）。2.0〜3.5秒ごとに出す
- `<id>_DECIDE`：判断前の溜め
- `<id>_REASON_<特徴>_<POS|NEG>`：根拠。POSは s=+1、NEGは s=−1 のとき
- `<id>_REASON_GUESS`：勘で選んだ時
- `<id>_GOT_JOKER`：相手がJOKERを引いた
- `<id>_GOT_SAFE`：相手が♥7を引いて上がった
- `<id>_ATK_IDLE`：攻めでプレイヤーが迷っている時（プール）。3秒ごと
- `<id>_YOU_JOKER`：プレイヤーがJOKERを引いた
- `<id>_YOU_SAFE`：プレイヤーが♥7を引いた
- `<id>_LAUGH`：笑わせが成功した
- `<id>_LAUGH_IMMUNE`：笑わせ成功の後、もう一度変顔をした時（1試合1回）
- `<id>_LEARN_<特徴>`：学習して信念を反転した

### ハルちゃん（haru）
| ID | 台詞 |
|---|---|
| haru_HOVER | 「どっちかな〜」/「にこにこ どこかな？」/「うーんとね……」/「ハル、わかっちゃうかも！」 |
| haru_DECIDE | 「こっち！」 |
| haru_REASON_MOUTH_NEG | {chosen}のほうが にこにこしてた！ |
| haru_REASON_BROW_POS | {other}で びっくりしてたもん！ |
| haru_REASON_GAZE_POS | {other}ばっかり みてたもん！ |
| haru_REASON_GUESS | わかんないから こっち！ |
| haru_GOT_JOKER | えっ、おばけ！？ やだー！ |
| haru_GOT_SAFE | そろったー！ ハルの かち！ |
| haru_ATK_IDLE | 「はやく ひいてー」/「ドキドキするー」 |
| haru_YOU_JOKER | やったー！ おばけ いった！ |
| haru_YOU_SAFE | あーん、とられたー |
| haru_LAUGH | ぶふっ！ にいちゃん、そのかお なにー！ |
| haru_LAUGH_IMMUNE | もう わらわないもん！ |

### タクミ（takumi）
| ID | 台詞 |
|---|---|
| takumi_HOVER | 「……ふうん」/「今、目が動いたな？」/「観察中」/「こっちを見たか？」 |
| takumi_DECIDE | 「……これだ」 |
| takumi_REASON_GAZE_POS | 目がずっと{other}を見てた。だから{chosen} |
| takumi_REASON_GAZE_NEG | わざと{chosen}を見てるな？ その手には乗らない……いや、乗る |
| takumi_REASON_MOUTH_POS | {other}で口元が緩んでた。だから{chosen} |
| takumi_REASON_MOUTH_NEG | {chosen}で口元が緩んでた |
| takumi_REASON_GUESS | データ不足だ。勘でいく |
| takumi_GOT_JOKER | ……しまった。目に騙された |
| takumi_GOT_SAFE | 目は正直だ |
| takumi_ATK_IDLE | 「……」/「迷ってるな」 |
| takumi_YOU_JOKER | よし。計算どおり |
| takumi_YOU_SAFE | くっ……俺の目、そっちを見てたか |
| takumi_LAUGH | ぶっ……！ その顔はずるいだろ！ |
| takumi_LAUGH_IMMUNE | 二度は効かない |
| takumi_LEARN_GAZE | ……さっきから逆を見てるな？ 読めてきたぞ |
| takumi_LEARN_MOUTH | 笑顔の意味が分かってきた |

### トメばあちゃん（tome）
| ID | 台詞 |
|---|---|
| tome_HOVER | 「じーっ」/「あらあら」/「おでこ、光ってないかい？」/「ゆっくりでいいよ」 |
| tome_DECIDE | 「これにしようかねぇ」 |
| tome_REASON_PHYS_POS | {other}で汗をかいてたねぇ |
| tome_REASON_PHYS_POS_NOSE | （v1.4 で廃止。使わない） |
| tome_REASON_GAZE_POS | {other}ばかり見てたねぇ |
| tome_REASON_GUESS | 今日は汗が読めないねぇ。えいっ |
| tome_GOT_JOKER | おや、まあ。ばあちゃんの目も曇ったかねぇ |
| tome_GOT_SAFE | はい、上がり。汗は正直だねぇ |
| tome_ATK_IDLE | 「ゆっくりお選び」/「ふふふ」 |
| tome_YOU_JOKER | あらあら、おばけを引いちゃったねぇ |
| tome_YOU_SAFE | まあ……よく見てたねぇ |
| tome_LAUGH | （笑わないので使わない） |

- `tome_REASON_PHYS_POS_NOSE` は v1.4 で廃止しました（鼻のふくらみが無くなったため）。

### ミサキさん（misaki）
| ID | 台詞 |
|---|---|
| misaki_HOVER | 「記録中」/「動きを計測しています」/「……有意な差です」/「じっとしていてください」 |
| misaki_DECIDE | 「結論。」 |
| misaki_REASON_CHANGE_POS | {other}で顔がよく動きました。だから{chosen} |
| misaki_REASON_CHANGE_NEG | {chosen}で、わざと動いていましたね。逆に怪しくない |
| misaki_REASON_BROW_POS | {other}で眉が上がりました |
| misaki_REASON_GAZE_POS | 視線が{other}に偏っていました。だから{chosen} |
| misaki_REASON_GUESS | 差が出ませんでした。……ランダムで |
| misaki_GOT_JOKER | データが……間違っていた？ |
| misaki_GOT_SAFE | 予測どおりです。 |
| misaki_ATK_IDLE | 「時間の無駄です」/「早く」 |
| misaki_YOU_JOKER | 計算どおりです。 |
| misaki_YOU_SAFE | ……私、メガネを触っていましたか |
| misaki_LAUGH | ふっ……ふふっ、待ってください、統計外です……！ |
| misaki_LAUGH_IMMUNE | 同じ手は記録済みです |
| misaki_LEARN_CHANGE | わざと動かしていますね。補正します |

### ゲンさん（gen）
| ID | 台詞 |
|---|---|
| gen_HOVER | 「ふむ……」/「事件の匂いだ」/「その眉……怪しいな」/「目撃者は君の顔だ」 |
| gen_DECIDE | 「犯人は……こいつだ！」 |
| gen_REASON_GAZE_POS | 目線が{other}に引っ張られていたぞ |
| gen_REASON_GAZE_NEG | わざと{chosen}を見ていたな。その手は古い |
| gen_REASON_MOUTH_NEG | {chosen}で口元が緩んだな |
| gen_REASON_MOUTH_POS | {other}で口元が緩んだ。だから{chosen}だ |
| gen_REASON_BROW_POS | {other}で眉が跳ねた |
| gen_REASON_BROW_NEG | {chosen}で眉を跳ねさせたな。わざとらしい |
| gen_REASON_PHYS_POS | {other}で汗。物証だ |
| gen_REASON_PHYS_NEG | {chosen}の汗は芝居だ。ワシは騙されん |
| gen_REASON_CHANGE_POS | {other}で顔が揺れた |
| gen_REASON_CHANGE_NEG | {chosen}でわざと顔を揺らしたな |
| gen_REASON_GUESS | 証拠不十分。勘でいく |
| gen_POKER | ずっと同じ顔……怪しいな。汗を見せてもらおう |
| gen_GOT_JOKER | ……ワシとしたことが |
| gen_GOT_SAFE | 事件は解決だ |
| gen_ATK_IDLE | 「にっこり」/「さあ、どっちだ？」/（しゃぼん玉を吹く） |
| gen_YOU_JOKER | ふっふっふ。ワシの笑顔に騙されたな |
| gen_YOU_SAFE | しゃぼん玉を……見ていたのか |
| gen_LAUGH | ぶはっ！ その顔は反則だ！ |
| gen_LAUGH_IMMUNE | 探偵に同じ手は効かん |
| gen_LEARN_ANY | なるほど、君の癖が見えてきた |

### かがみのカオル（mirror）
| ID | 台詞 |
|---|---|
| mirror_HOVER | 「……」/「その顔、知ってる」/「いつもの癖」/「僕ならこうする」 |
| mirror_DECIDE | 「……これ」 |
| mirror_REASON_ANY | 君は{other}で、いつもの顔をした |
| mirror_REASON_GUESS | ……今回は読めなかった |
| mirror_GOT_JOKER | ……癖を破った？ |
| mirror_GOT_SAFE | ほら。また同じ顔 |
| mirror_ATK_IDLE | 「……」/「僕の顔、読める？」 |
| mirror_YOU_JOKER | それも、君の癖 |
| mirror_YOU_SAFE | ……自分の顔、よく見てるね |
| mirror_LAUGH | （笑わないので使わない） |
| mirror_LAUGH_REPLY | ……それ、僕の顔だよ |
| mirror_LEARN_ANY | 新しい癖、覚えた |

- かがみのカオルは laughWeak が0なので、笑わせは発生しません。変顔の条件を満たした時に1回だけ `mirror_LAUGH_REPLY` を出します。

---

## 3．実況と解説（試合中に入る短いテロップ）
画面上部のテロップに2.5秒表示します。同じ試合で同じ行は1回まで。

| ID | 条件 | 話者 | 台詞 |
|---|---|---|---|
| ANA_DEF_START | 守りの開始 | ana | さあ、{name}の指が動く！ |
| ANA_ATK_START | 攻めの開始 | ana | 今度はカオルさんが引く番！ |
| ANA_NERVOUS | nervous > 0.8 が1秒続いた | ana | おーっと、カオルさん、汗がすごい！ |
| ANA_FUNNY | 変顔中になった | ana | なんだその顔は！？ 生放送です！ |
| ANA_BREATH | （v1.4 で廃止） | — | — |
| ANA_PUHA | （v1.4 で廃止） | — | — |
| ANA_DECIDE | 判断前の溜め | ana | 運命の一枚！ |
| ANA_GOT_JOKER | 相手がJOKERを引いた | ana | ジョーカー！ 騙したー！ |
| ANA_GOT_SAFE | 相手が上がった | ana | 揃ってしまったー！ |
| ANA_YOU_SAFE | プレイヤーが上がった | ana | カオルさんの勝利！ |
| ANA_YOU_JOKER | プレイヤーがJOKERを引いた | ana | カオルさん、おばけを引いたー！ |

---

## 4．結果画面の文言
| ID | 文言 |
|---|---|
| RES_WIN | 勝 |
| RES_LOSE | 負 |
| RES_VS | 対　{name} |
| RES_TITLE | 称号『{称号}』 |
| RES_PHOTO_HEADER | 証拠写真 |
| RES_FACE_CAPTION | {k}回目　{JOKER / ♥7} |
| RES_MEMO_TITLE | {name}の手帳 |
| RES_MEMO_LINE | {k}回目：{根拠の短文} → {chosen}を引いた（{結果}） |
| RES_MEMO_HIT | 当たり |
| RES_MEMO_MISS | 外れ |
| BTN_NEXT | 次へ |
| BTN_RETRY | もう一度 |
| BTN_SAVE | 画像を保存 |
| BTN_POST | Xに投稿 |

相手の名前の後ろに付ける肩書き（RES_VS用）：haru＝「（五歳）」、takumi＝「（幼なじみ）」、tome＝「（大会十二連覇）」、misaki＝「（町内会会計）」、gen＝「（自称・名探偵）」、mirror＝「（鏡の間）」

相手のひと言（結果画面の相手の顔の下、RES_OPP_<id>_<WIN|LOSE>。WINはプレイヤーが勝った時）：
| 相手 | プレイヤーが勝ち | プレイヤーが負け |
|---|---|---|
| haru | もういっかい！ | にいちゃん、よわーい |
| takumi | データを取り直す | 想定どおりだ |
| tome | 参ったねぇ | 汗は正直だねぇ |
| misaki | 再集計します | 誤差の範囲です |
| gen | 迷宮入りだ | 事件解決 |
| mirror | ……変わったね | ……変わらないね |

根拠の短文（手帳用）：
| 特徴 | s=+1 | s=−1 |
|---|---|---|
| gaze | {other}を見ていた | {chosen}をわざと見ていた |
| mouth | {other}で笑った | {chosen}で笑った |
| brow | {other}で眉が跳ねた | {chosen}で眉が跳ねた |
| phys | {other}で汗 | {chosen}で汗 |
| change | {other}でよく動いた | {chosen}でわざと動いた |
| 勘 | 勘 | 勘 |

## 5．メニューなどの文言
| ID | 文言 |
|---|---|
| MENU_STORY | 大会に出る |
| MENU_FREE | フリー対戦 |
| MENU_DAILY | 本日の相手 |
| MENU_ONLINE | オンライン対戦 |
| MENU_SETTINGS | 設定 |
| MENU_LOCKED | まだ遊べません |
| TITLE_SUB | その顔、読まれてますよ。 |
| BOARD_TITLE | 第三十八回　町内年忘れ　顔ババ抜き大会　対戦表 |
| PAUSE_TITLE | 一時中断 |
| PAUSE_RESUME | 続ける |
| PAUSE_RETRY | やり直す |
| PAUSE_TOTITLE | タイトルへ |
| DAILY_TWIST_GAZE | 本日は全員、目線を読みます |
| DAILY_TWIST_LAUGH | 本日は笑いのツボが浅めです |
| DAILY_TWIST_STRICT | 本日は全員、本気です |
| PHASE_DEF_SEAL | 守 |
| PHASE_DEF | ジョーカーを引かせろ |
| PHASE_ATK_SEAL | 攻 |
| PHASE_ATK | 安全なカードを引け |
| PHASE_PAIR_SEAL | 揃 |
| DECIDE_VERTICAL | 運命の一枚 |
| WIPE_LABEL | あなたの顔（相手に見えています） |
| SNAPSHOT_SEAL | 証拠 |
| HINT_CONTROLS | マウス：目線　ホイール：表情 |
| HINT_ATTACK | クリック：カードを引く |
| HINT_CONTROLS_TOUCH | 左をなぞる：目線　右のつまみ：表情 |
| HINT_ATTACK_TOUCH | タップで選ぶ　もう一度タップで引く |
| UI_ROTATE | 横向きにしてください |
| BTN_PAUSE | 一時停止 |
| SHARE_TEXT | #カオでババぬき {name}にジョーカーを{n}回引かせた\n称号『{称号}』 |

## オンライン対戦（SPEC 13章）
| ID | 文言 |
|---|---|
| ONLINE_TITLE | オンライン対戦 |
| ONLINE_ROOM_CREATE | 部屋を作る |
| ONLINE_ROOM_JOIN | 合言葉を入れる |
| ONLINE_RANDOM | だれかと遊ぶ |
| ONLINE_CODE_SHOW | 合言葉は {code}。相手に伝えてください |
| ONLINE_CODE_ENTER | 4桁の合言葉を入れてください |
| ONLINE_WAITING_ROOM | 相手が来るのを待っています… |
| ONLINE_SEARCHING | 相手を探しています…（{sec}秒） |
| ONLINE_CANCEL | やめる |
| ONLINE_MATCHED | 対戦相手が見つかりました！ |
| ONLINE_OPPONENT | 対戦相手 |
| ONLINE_TIMER | あと{sec}秒 |
| ONLINE_RECONNECT | 相手の通信を待っています… |
| ONLINE_OPPONENT_LEFT | 相手の通信が切れました。あなたの勝ちです |
| ONLINE_DISCONNECTED | 通信が切れました。タイトルに戻ります |
| ONLINE_ERR_NOROOM | その合言葉の部屋はありません |
| ONLINE_ERR_FULL | その部屋はもう満員です |
| ONLINE_ERR_VERSION | ゲームの版が違います。ページを読み込み直してください |
| ONLINE_NOT_READY | 準備中 |
| ONLINE_REMATCH_WAIT | 相手の返事を待っています… |
| ONLINE_RECORD | オンライン {win}勝 {lose}敗 |
| ONLINE_SHARE_TEXT | #カオでババぬき オンライン対戦で{result}！ ジョーカーを{n}回引かせた |

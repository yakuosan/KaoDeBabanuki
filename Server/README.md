# カオでババぬき 対戦サーバー

## ローカルで遊ぶ

Node.js 20 以上で、リポジトリのルートから実行します。

```sh
cd Server
npm ci
npm test
npm start
```

接続先は `ws://localhost:8787` です。`Assets/KaoDeBabanuki/Resources/Data/online.json` の `serverUrl` はビルドに含まれます。変更後は再ビルドしてください。空文字列にするとタイトルに「準備中」と表示します。スマホの localhost はスマホ自身を指すため、別端末での公開テストには次の WSS 接続先を使います。

## Render に公開する

1. Render の New → Web Service でこのリポジトリを選び、Root Directory を `Server` にします。
2. Runtime は Node、Build Command は `npm ci`、Start Command は `npm start`。インスタンス数を1にしてデプロイします。サーバーは Render が設定した `PORT` で待ち受けます。
3. 表示されたホスト名で `wss://サービス名.onrender.com` を設定し、WebGL 版を再ビルドします。[Render の Node デプロイ](https://render.com/docs/deploy-node-express-app)、[WebSocket の公開](https://render.com/docs/websocket)

## Fly.io に公開する

1. flyctl でログインし、`Server/` で `fly launch --no-deploy` を実行します。このディレクトリの Dockerfile を使います。
2. 生成された fly.toml の http_service で `internal_port = 8787`、`force_https = true` を指定します。
3. `fly deploy --ha=false` で公開し、`fly scale count 1` で1台に設定します。接続先を `wss://アプリ名.fly.dev` に変更して再ビルドします。[Fly.io のデプロイ](https://fly.io/docs/launch/deploy/)、[台数設定](https://fly.io/docs/launch/scale-count/)

部屋、待ち行列、再接続トークンは1プロセスのメモリに保持します。サーバー再起動で進行中の対戦は終了します。unityroom など HTTPS のページには WSS の接続先を設定してください。

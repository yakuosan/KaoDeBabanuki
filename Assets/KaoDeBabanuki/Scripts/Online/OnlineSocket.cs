using System;
using System.Collections.Concurrent;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
#endif

namespace KaoDeBabanuki.Online
{
    public interface IOnlineSocket : IDisposable
    {
        void Connect(string url);
        void Send(string json);
        string Poll();
    }
    // Transport lifecycle notifications share the FIFO with received JSON.
    public sealed class OnlineSocket : IOnlineSocket
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int KaoConnect(string url);
        [DllImport("__Internal")] static extern void KaoSend(int id,string text);
        [DllImport("__Internal")] static extern string KaoPoll(int id);
        [DllImport("__Internal")] static extern void KaoClose(int id);
        int id;
        public void Connect(string url){id=KaoConnect(url);}
        public void Send(string json)=>KaoSend(id,json);
        public string Poll()=>KaoPoll(id);
        public void Dispose(){KaoClose(id);}
#else
        readonly ClientWebSocket socket=new ClientWebSocket();
        readonly CancellationTokenSource cancel=new CancellationTokenSource();
        readonly ConcurrentQueue<string> inbox=new ConcurrentQueue<string>();
        readonly Queue<string> outbox=new Queue<string>();
        bool sending;
        public async void Connect(string url)
        {
            try{
                await socket.ConnectAsync(new Uri(url),cancel.Token).ConfigureAwait(false);
                inbox.Enqueue("open");
                var buffer=new byte[2048];
                using(var stream=new MemoryStream()){
                    while(socket.State==WebSocketState.Open){
                        var part=await socket.ReceiveAsync(new ArraySegment<byte>(buffer),cancel.Token).ConfigureAwait(false);
                        if(part.MessageType==WebSocketMessageType.Close)break;
                        stream.Write(buffer,0,part.Count);
                        if(stream.Length>8192)break;
                        if(part.EndOfMessage){inbox.Enqueue(Encoding.UTF8.GetString(stream.ToArray()));stream.SetLength(0);}
                    }
                }
            }catch(Exception){}finally{inbox.Enqueue("close");}
        }
        public void Send(string json)
        {
            lock(outbox){outbox.Enqueue(json);if(sending)return;sending=true;}
            Flush();
        }
        async void Flush()
        {
            try{
                while(true){
                    string message;
                    lock(outbox){
                        if(outbox.Count==0){sending=false;return;}
                        message=outbox.Dequeue();
                    }
                    var bytes=new ArraySegment<byte>(Encoding.UTF8.GetBytes(message));
                    await socket.SendAsync(bytes,WebSocketMessageType.Text,true,cancel.Token).ConfigureAwait(false);
                }
            }catch(Exception){inbox.Enqueue("close");}
        }
        public string Poll()=>inbox.TryDequeue(out var text)?text:null;
        public void Dispose(){cancel.Cancel();socket.Dispose();cancel.Dispose();}
#endif
    }
}

using System;

namespace KaoDeBabanuki.Online
{
    [Serializable] public sealed class OnlineConfig { public string serverUrl; }
    [Serializable] public sealed class Packet
    {
        public string type,code,token,match,card;
        public int version,seat,holder,turn,side,joker,given,winner,swaps;
        public bool pair,forfeit;
        public float elapsed,gazeX,gazeY,expr,sweat,blush,x,y;
        public Packet(string type){this.type=type;}
    }
    public enum TurnState { Lobby,Playing,Deciding,Shuffle,Finished }
    public sealed class MatchSession
    {
        public TurnState State{get;private set;}
        public bool Waiting;
        public int Seat,Holder,Turn,Joker=-1,Given,Winner;
        public string MatchId;
        public double Start;
        public bool Defense=>Holder==Seat;
        public bool CanPick(double now)=>State==TurnState.Playing&&!Waiting&&!Defense&&now-Start>=2&&now-Start<15;
        public int Remaining(double now)=>Math.Max(0,(int)Math.Ceiling(15-(now-Start)));
        public void Apply(Packet p,double now)
        {
            switch(p.type){
                case "matched":MatchId=p.match;Seat=p.seat;Waiting=false;break;
                case "deal":
                    MatchId=p.match;Seat=p.seat;Holder=p.holder;Turn=p.turn;Given=p.given;
                    Joker=Defense?p.joker:-1;Start=now-p.elapsed;Waiting=false;State=TurnState.Playing;break;
                case "waiting_peer":Waiting=true;break;
                case "decide":State=TurnState.Deciding;break;
                case "result":State=TurnState.Shuffle;break;
                case "finished":
                    MatchId=p.match;Seat=p.seat;Winner=p.winner;Given=p.given;
                    Waiting=false;State=TurnState.Finished;break;
            }
        }
    }
}

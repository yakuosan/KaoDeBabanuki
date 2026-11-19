using System;
using System.Collections.Generic;
using UnityEngine;
using KaoDeBabanuki.AI;
namespace KaoDeBabanuki.Core
{
    [Serializable] public class Line {public string id,speaker;public string[] lines;}
    [Serializable] public class Lines {public Line[] rows;}
    [Serializable] public class Profiles {public OpponentProfile[] rows;}
    public sealed class GameData
    {
        public readonly OpponentProfile[] profiles=JsonUtility.FromJson<Profiles>(Resources.Load<TextAsset>("Data/opponents").text).rows;
        readonly Dictionary<string,Line> lines=new Dictionary<string,Line>();
        readonly Dictionary<string,int> last=new Dictionary<string,int>();
        readonly Rng rng;
        public GameData(Rng rng)
        {
            this.rng=rng;
            foreach(var l in JsonUtility.FromJson<Lines>(Resources.Load<TextAsset>("Data/dialogue").text).rows)lines.Add(l.id,l);
        }
        public bool Has(string id)=>lines.ContainsKey(id);
        public string Speaker(string id)=>lines[id].speaker;
        public string Say(string id)
        {
            var pool=lines[id].lines;int index=rng.Next(0,pool.Length);
            if(pool.Length>1&&last.TryGetValue(id,out var prev)&&index==prev)index=(prev+1+rng.Next(0,pool.Length-1))%pool.Length;
            last[id]=index;return pool[index];
        }
    }
}

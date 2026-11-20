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
            ValidateIds();
        }
        void ValidateIds()
        {
            void Require(string id){if(!Has(id))Debug.LogError("Missing dialogue ID: "+id);}
            foreach(var p in profiles){
                foreach(string key in new[]{"HOVER","DECIDE","REASON_GUESS","GOT_JOKER","GOT_SAFE","ATK_IDLE","YOU_JOKER","YOU_SAFE"})
                    Require(p.id+"_"+key);
            }
            foreach(string key in "TUT_1 TUT_2 TUT_3 TUT_4 TUT_5 TUT_TOME_1 TUT_TOME_2 HINT_tome MENU_STORY MENU_FREE MENU_DAILY MENU_SETTINGS BTN_NEXT BTN_RETRY BTN_SAVE BTN_POST HINT_ATTACK HINT_CONTROLS RES_PHOTO_HEADER takumi_LEARN_GAZE takumi_LEARN_MOUTH haru_REASON_MOUTH_NEG haru_REASON_BROW_POS takumi_REASON_GAZE_NEG takumi_REASON_GAZE_POS takumi_REASON_MOUTH_POS takumi_REASON_MOUTH_NEG tome_REASON_PHYS_POS tome_REASON_PHYS_POS_NOSE".Split(' '))Require(key);
            foreach(string key in "gen_REASON_GAZE_NEG gen_REASON_MOUTH_POS gen_REASON_BROW_NEG gen_REASON_PHYS_NEG gen_REASON_CHANGE_NEG haru_REASON_GAZE_POS tome_REASON_GAZE_POS misaki_REASON_GAZE_POS".Split(' '))Require(key);
            foreach(string key in "gen_POKER gen_LEARN_ANY misaki_LEARN_CHANGE mirror_LAUGH_REPLY mirror_LEARN_ANY mirror_REASON_ANY BOARD_TITLE DAILY_TWIST_GAZE DAILY_TWIST_STRICT DAILY_TWIST_LAUGH SHARE_TEXT PRO_01 END_07".Split(' '))Require(key);
            foreach(string key in "DEF_START ATK_START NERVOUS FUNNY BREATH PUHA DECIDE GOT_JOKER GOT_SAFE YOU_JOKER YOU_SAFE".Split(' '))Require("ANA_"+key);
            for(int i=0;i<profiles.Length;i++){
                for(int j=1;j<=3;j++)Require($"S{i+1}_PRE_{j:00}");
                Require("RES_OPP_"+profiles[i].id+"_WIN");Require("RES_OPP_"+profiles[i].id+"_LOSE");
                if(profiles[i].laughWeak>0){Require(profiles[i].id+"_LAUGH");Require(profiles[i].id+"_LAUGH_IMMUNE");}
            }
        }
        public bool Has(string id)=>lines.ContainsKey(id);
        public string FindReasonId(string opponentId,Decision decision,bool nose)
        {
            if(nose){
                string noseId=decision.ReasonId(opponentId,true);
                if(Has(noseId))return noseId;
            }
            string id=decision.ReasonId(opponentId,false);
            return Has(id)?id:null;
        }
        public string Speaker(string id)=>lines[id].speaker;
        public string Say(string id)
        {
            var pool=lines[id].lines;int index=rng.Next(0,pool.Length);
            if(pool.Length>1&&last.TryGetValue(id,out var prev)&&index==prev)index=(prev+1+rng.Next(0,pool.Length-1))%pool.Length;
            last[id]=index;return pool[index];
        }
    }
}

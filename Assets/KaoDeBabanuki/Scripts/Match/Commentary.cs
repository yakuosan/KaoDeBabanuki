using System.Collections.Generic;
using UnityEngine;
using TMPro;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        readonly HashSet<string> broadcast=new HashSet<string>();
        TextMeshProUGUI subtitle;
        Transform strip;
        float subtitleEnd,tenseSeconds,breathSeconds;
        partial void MatchOpened()
        {
            broadcast.Clear();tenseSeconds=breathSeconds=0;
            strip=stage.Group("実況",958,210);stage.Paper(0,0,710,45,"1E1B18",164,Shape.Rect,strip);
            subtitle=stage.Label("",0,0,700,45,26,166,"F3E9D2",1,strip);strip.gameObject.SetActive(false);
        }
        void Announce(string id)
        {
            if(!broadcast.Add(id))return;
            subtitle.text=data.Say("ANA_"+id).Replace("{name}",profile.name);
            strip.gameObject.SetActive(true);subtitleEnd=Time.time+2.5f;
        }
        void UpdateBroadcast(float dt)
        {
            tenseSeconds=face.nervous>.8f?tenseSeconds+dt:0;
            breathSeconds=face.breath?breathSeconds+dt:0;
            if(Time.time>=subtitleEnd)strip.gameObject.SetActive(false);
            if(tenseSeconds>=1)Announce("NERVOUS");
            if(breathSeconds>=1)Announce("BREATH");
            if(face.Funny)Announce("FUNNY");
            if(nerves.Puha)Announce("PUHA");
        }
    }
}

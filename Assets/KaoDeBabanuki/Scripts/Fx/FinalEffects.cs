using System.Collections;
using UnityEngine;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        Transform wipeGroup;
        void HeartbeatEffect()
        {
            float pulse=face.nervous>.7f?.5f+.5f*Mathf.Cos(Mathf.PI*2*heartbeat/Mathf.Lerp(.9f,.5f,(face.nervous-.7f)/.3f)):0;
            screenFx.Heart=pulse*.2f;
            if(wipeGroup)wipeGroup.localScale=Vector3.one*(1+.02f*pulse);
        }
        IEnumerator Stamp(Transform seal)
        {
            var flakes=stage.Group("朱の紙吹雪",390,225);
            for(int i=0;i<6;i++)stage.Paper(0,0,14,9,"D2462F",203,Shape.Rect,flakes);
            bool landed=false;
            for(float t=0;t<.3f;t+=Time.deltaTime){
                seal.localScale=Vector3.one*(2-Tween.Quad(Mathf.Clamp01(t/.18f)));
                if(t>=.18f&&!landed){sound.Play("STAMP");landed=true;}
                for(int i=0;i<6;i++)flakes.GetChild(i).localPosition=new Vector3(Mathf.Cos(i),Mathf.Sin(i))*Mathf.Max(0,t-.18f)*1050;
                if(landed&&save.shake)Camera.main.transform.position=new Vector3(.06f*Mathf.Sin(t*150),0,-10);
                yield return null;
            }
            Camera.main.transform.position=new Vector3(0,0,-10);seal.localScale=Vector3.one;Destroy(flakes.gameObject);
        }
        IEnumerator AdditionalEffect(string id)
        {
            var g=stage.Group(id,0,0);float duration=.4f;
            if(id=="KUI"){
                sound.Play("KUI");duration=.5f;stage.Label("クイッ",1270,328,170,60,41,94,"FBF6EA",2,g);
                for(int i=0;i<2;i++)stage.Paper(1130+100*i,351,34,5,"FFFFFF",93,Shape.Rect,g).transform.localRotation=Quaternion.Euler(0,0,40);
            }else if(id=="BUBBLE"){
                duration=1.5f;float diameter=rng.Range(8,16);
                var line=g.gameObject.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=24;
                line.sharedMaterial=BubbleFilm;line.widthMultiplier=1.6f;line.sortingOrder=92;
                for(int i=0;i<24;i++){float angle=i*Mathf.PI/12;line.SetPosition(i,new Vector3(Mathf.Cos(angle),Mathf.Sin(angle))*diameter*.5f);}
            }else if(id=="MIRROR_ENTER"){
                duration=1.5f;stage.Paper(1180,172,2,345,"F3E9D2",83,Shape.Rect,g);
            }else if(id=="LEARN"){
                stage.Paper(1635,247,441,157,"D2462F",161,Shape.Rect,g);
                stage.Label("✦",1180,356,96,72,58,93,"FBF6EA",3,g);
            }
            for(float t=0;t<duration;t+=Time.deltaTime){
                float u=Mathf.Clamp01(Mathf.Floor(t*12)/12/duration);
                switch(id){
                    case "KUI":rival.GlassesLift(Mathf.Sin(Mathf.PI*u));break;
                    case "MIRROR_ENTER":rival.MirrorEntrance(u);screenFx.Blue=.28f*(1-u);break;
                    case "BUBBLE":g.localPosition=new Vector3(1245+16*Mathf.Sin(4*u),-440+130*u);break;
                }
                yield return null;
            }
            if(id=="BUBBLE")sound.Play("BUBBLE");
            if(id=="KUI")rival.GlassesLift(0);
            if(id=="MIRROR_ENTER"){rival.MirrorEntrance(1);screenFx.Blue=0;}
            Destroy(g.gameObject);
        }
        Material bubbleFilm;
        Material BubbleFilm=>bubbleFilm?bubbleFilm:(bubbleFilm=new Material(Shader.Find("Sprites/Default")));
    }
}

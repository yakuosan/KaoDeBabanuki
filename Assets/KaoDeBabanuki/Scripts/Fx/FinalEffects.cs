using System.Collections;
using UnityEngine;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        Transform breathPaper,wipeGroup;
        SpriteRenderer[] ribbons;
        void BreathEffects()
        {
            if(!breathPaper){
                breathPaper=stage.Group("深呼吸",315,803);
                ribbons=new SpriteRenderer[3];
                for(int i=0;i<3;i++)ribbons[i]=stage.Paper(40,i*13,56,4,"F3E9D2",159,Shape.Rect,breathPaper);
                stage.Paper(115,-48,2,108,"F3E9D2",157,Shape.Rect,breathPaper);
                stage.Paper(115,30,42,114,"F3E9D2",159,Shape.Rect,breathPaper);
                stage.Label("す\nぅ\nぅ\n…",115,30,40,118,21,161,"1E1B18",3,breathPaper);
            }
            breathPaper.gameObject.SetActive(face.breath);
            if(face.breath)for(int i=0;i<3;i++)ribbons[i].transform.localRotation=Quaternion.Euler(0,0,12*Mathf.Sin(FxClock.Stepped*16+i)-12+i*8);
            if(nerves.Puha)EventFx("PUHA",0);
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
            Transform[] pieces=new Transform[3];
            if(id=="KUI"){
                duration=.5f;stage.Label("クイッ",1270,328,170,60,41,94,"FBF6EA",2,g);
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
            }else{
                duration=.6f;stage.Label("ぷはっ",520,714,220,72,48,162,"FBF6EA",2,g);
                for(int i=0;i<3;i++)pieces[i]=stage.Paper(315,790,21-i*4,21-i*4,"FBF6EA",160,Shape.Ellipse,g).transform;
            }
            for(float t=0;t<duration;t+=Time.deltaTime){
                float u=Mathf.Clamp01(Mathf.Floor(t*12)/12/duration);
                switch(id){
                    case "KUI":rival.GlassesLift(Mathf.Sin(Mathf.PI*u));break;
                    case "MIRROR_ENTER":rival.MirrorEntrance(u);screenFx.Blue=.28f*(1-u);break;
                    case "BUBBLE":g.localPosition=new Vector3(1245+16*Mathf.Sin(4*u),-440+130*u);break;
                    case "PUHA":for(int i=0;i<3;i++)pieces[i].localPosition=new Vector3(315+(65+48*i)*u,-790+280*u*(1-u)-85*u*u);break;
                }
                yield return null;
            }
            if(id=="KUI")rival.GlassesLift(0);
            if(id=="MIRROR_ENTER"){rival.MirrorEntrance(1);screenFx.Blue=0;}
            Destroy(g.gameObject);
        }
        Material bubbleFilm;
        Material BubbleFilm=>bubbleFilm?bubbleFilm:(bubbleFilm=new Material(Shader.Find("Sprites/Default")));
    }
}

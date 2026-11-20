using System.Collections;
using UnityEngine;
using KaoDeBabanuki.Fx;
namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        StageLight screenFx;
        partial void EventFx(string id,int side)=>StartCoroutine(Effect(id,side));
        IEnumerator Effect(string id,int side)
        {
            if(id=="KUI"||id=="BUBBLE"||id=="LEARN"||id=="MIRROR_ENTER"||id=="PUHA"){
                yield return AdditionalEffect(id);yield break;
            }
            var group=stage.Group(id,0,0);float duration=.8f;
            Transform hanging=null;Vector3[] starts=null;Transform[] movers=null;
            switch(id){
                case "DECIDE":
                    screenFx.Point=Camera.main.WorldToViewportPoint(stage.root.TransformPoint(new Vector3(840+240*side,-785)));
                    screenFx.Focus=1;sound.Quiet=true;
                    for(int i=0;i<24;i++){
                        float x=i%2==0?150:1770,y=70+84*(i/2);
                        var tri=stage.Paper(x,y,38,310,"1E1B18",182,Shape.Triangle,group);
                        tri.transform.localRotation=Quaternion.Euler(0,0,i%2==0?-90+(y-500)*.028f:90-(y-500)*.028f);
                    }
                    hanging=stage.Group("吊り札",960,240,group);
                    stage.Paper(0,-185,2,300,"F3E9D2",184,Shape.Rect,hanging);
                    stage.Paper(0,0,95,350,"F3E9D2",186,Shape.Rect,hanging);
                    stage.Label("運\n命\nの\n一\n枚",0,0,88,340,51,188,"1E1B18",3,hanging);
                    break;
                case "JOKER":
                    movers=new Transform[3];starts=new Vector3[3];
                    for(int i=0;i<3;i++){
                        var ghost=stage.Group("おかめ",1050+i*125,255,group);movers[i]=ghost;starts[i]=ghost.localPosition;
                        stage.Paper(0,65,10,114,"C9A26B",172,Shape.Rect,ghost);
                        stage.Paper(0,0,85,100,"FBF6EA",174,Shape.Ellipse,ghost);
                        for(int j=-1;j<=1;j+=2){stage.Paper(j*23,12,20,13,"E28B7C",176,Shape.Ellipse,ghost);stage.Paper(j*17,-10,16,4,"1E1B18",176,Shape.Ellipse,ghost);}
                        stage.Paper(0,24,20,6,"8E2F2A",176,Shape.Ellipse,ghost);
                    }
                    break;
                case "PAIR":
                    duration=1;
                    for(int i=0;i<8;i++){
                        float a=i*Mathf.PI/4;var strip=stage.Paper(960+225*Mathf.Cos(a),540+225*Mathf.Sin(a),110,12,"C9A24A",170,Shape.Rect,group);
                        strip.transform.localRotation=Quaternion.Euler(0,0,-i*45);
                    }
                    for(int i=0;i<2;i++)stage.Art("CARD_HEART7",920+80*i,540,188,266,172+i*2,group,Layer.Pm).transform.localRotation=Quaternion.Euler(0,0,9-i*18);
                    stage.Paper(1120,585,126,130,"D2462F",178,Shape.Rect,group);stage.Label("揃",1120,585,128,130,88,180,"F3E9D2",3,group);
                    break;
                case "KACHI":
                    duration=.4f;hanging=stage.Group("カチッ",1260,445,group);
                    stage.Paper(0,0,147,52,"F3E9D2",172,Shape.Rect,hanging);stage.Label("カチッ",0,0,150,55,37,174,"1E1B18",2,hanging);
                    break;
                case "LAUGH":
                    duration=.7f;
                    for(int i=0;i<24;i++){
                        float a=i*Mathf.PI/12;
                        var tri=stage.Paper(1180+184*Mathf.Cos(a),375+185*Mathf.Sin(a),22,44,"1E1B18",88,Shape.Triangle,group);
                        tri.transform.localRotation=Quaternion.Euler(0,0,-i*15-90);
                    }
                    for(int i=0;i<2;i++){
                        stage.Paper(1130+i*100,358,68,57,"F6D6BC",90,Shape.Ellipse,group);
                        stage.Label(i==0?"＞":"＜",1130+i*100,358,76,62,46,92,"1E1B18",2,group);
                    }
                    stage.Label("ぶふっ",1320,285,250,80,58,94,"1E1B18",2,group);break;
                case "SNAPSHOT":
                    duration=.2f;var flash=stage.Paper(315,760,522,532,"FFFFFF",164,Shape.Rect,group);
                    stage.Paper(528,517,85,50,"D2462F",166,Shape.Rect,group);
                    stage.Label("証拠",528,517,83,50,30,168,"F3E9D2",1,group);
                    yield return new WaitForSeconds(.08f);flash.gameObject.SetActive(false);duration-=.08f;break;
                default:Destroy(group.gameObject);yield break;
            }
            for(float t=0;t<duration;t+=Time.deltaTime){
                float step=Mathf.Floor(t*12)/12;
                if(id=="DECIDE"){
                    hanging.localPosition=new Vector3(960,Mathf.Lerp(175,-240,Mathf.Clamp01(step/.3f)));
                    hanging.localRotation=Quaternion.Euler(0,0,4*Mathf.Sin(step*12));
                }
                if(id=="KACHI"){
                    hanging.localPosition=new Vector3(1260,-445+20*step/.4f);
                    hanging.localRotation=Quaternion.Euler(0,0,8);
                }
                if(id=="JOKER"){
                    for(int i=0;i<3;i++)movers[i].localPosition=starts[i]+Vector3.up*(95*Mathf.Sin(Mathf.Clamp01(step/.45f)*Mathf.PI*.65f));
                    Camera.main.transform.position=new Vector3(save.shake&&t<.25f?.08f*Mathf.Sin(step*50):0,0,-10);
                }
                yield return null;
            }
            if(id=="DECIDE"){screenFx.Focus=0;sound.Quiet=false;}
            Destroy(group.gameObject);
        }
    }
}

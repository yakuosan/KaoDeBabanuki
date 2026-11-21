using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using KaoDeBabanuki.Face;
using KaoDeBabanuki.Match;
using KaoDeBabanuki.Fx;

namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {
        enum GameMode { Story,Free,Daily }
        GameMode mode;
        DailyOpponent daily;
        List<string> storyIds;
        Action afterStory;
        string shownOpponent;
        Transform nextPhoto,overlay;
        bool paused;
        int resumeFrame=-1;
        float resumeSpeed=1;
        readonly int[] TextRates={15,30,60,0};
        List<string> Sequence(string prefix)
        {
            var ids=new List<string>();
            for(int i=1;data.Has(prefix+i.ToString("00"));i++)ids.Add(prefix+i.ToString("00"));
            return ids;
        }
        void EnterTournament()
        {
            mode=GameMode.Story;
            if(save.endingPending){Ending();return;}
            if(save.prologueSeen){Board(false);return;}
            Dialogue(0,Sequence("PRO_"),()=>{save.prologueSeen=true;save.Store();Board(false);});
        }
        void Ending()=>Dialogue(5,Sequence("END_"),()=>{save.endingPending=false;save.Store();Title();});
        void BeforeMatch(int index)
        {
            var ids=Sequence($"S{index+1}_PRE_");
            var hintId=Tournament.LossHint(data.profiles[index].id,save.losses[index]);
            if(hintId!=null)ids.Insert(0,hintId);
            Dialogue(index,ids,()=>StartMatch(index));
        }
        void RetryMatch()
        {
            if(mode==GameMode.Story)BeforeMatch(round);else StartMatch(round);
        }
        void AfterResult(bool win)
        {
            if(mode==GameMode.Free){Board(true);return;}
            if(mode==GameMode.Daily){DailyScreen();return;}
            Dialogue(round,Sequence($"S{round+1}_{(win?"WIN":"LOSE")}_"),()=>{
                if(win&&round==5)Ending();else Board(false);
            });
        }
        void Board(bool free)
        {
            ClearScreen();mode=free?GameMode.Free:GameMode.Story;screen=free?ScreenId.Free:ScreenId.Board;
            sound.Music("BGM_STORY");BaseScene(false,false,false);stage.Paper(960,530,1650,940,"9C7A55",95);
            stage.Paper(960,145,1430,90,"F3E9D2",98);
            stage.Label(data.Say(free?"MENU_FREE":"BOARD_TITLE"),960,145,1390,85,43,100,"1E1B18",3);
            foreach(int pin in new[]{285,1635})stage.Paper(pin,145,24,24,"C9A24A",101,Shape.Ellipse);
            int next=Tournament.Next(data.profiles,save.defeated);
            for(int i=0;i<6;i++){
                int index=i;var p=data.profiles[i];bool won=save.defeated.Contains(p.id);
                int x=540+(i%3)*420,y=382+(i/3)*335;
                var photo=stage.Group(p.name,x,y);var sheet=stage.Paper(0,0,260,300,"FBF6EA",103,Shape.Rect,photo);
                stage.Paper(0,-18,234,226,"5D6B73",105,Shape.Rect,photo);
                if(i==5&&!won){stage.Paper(0,-18,234,226,"1F3557",107,Shape.Rect,photo);stage.Label("？",0,-18,200,200,100,109,"F3E9D2",3,photo);}
                else Photo(default,p.id,0,-32,64,109,94,photo);
                stage.Label(i==5&&!won?"決勝":p.name,0,122,256,55,28,170,"1E1B18",1,photo);
                stage.Paper(0,-147,85,26,"EDE3C4",170,Shape.Rect,photo);
                if(won){stage.Paper(102,-98,58,60,"D2462F",171,Shape.Rect,photo);stage.Label("勝",102,-98,58,60,40,173,"F3E9D2",3,photo);}
                if(!free&&i==next)nextPhoto=photo;
                if((free&&won)||(!free&&(i==next||next==6))){
                    Action select=()=>{if(free)StartMatch(index);else BeforeMatch(index);};
                    tags.Add(new Tag{root=photo,paper=sheet,hit=new Rect(x-130,y-150,260,300),action=select,shadowOrigin=sheet.transform.GetChild(0).localPosition});
                }
            }
            TagButton(960,968,"タイトルへ",Title);
        }
        void DailyScreen()
        {
            ClearScreen();mode=GameMode.Daily;screen=ScreenId.Daily;BaseScene(false,true,false);
            sound.Music("BGM_MATCH");daily=new DailyOpponent(DateTime.Today,data.profiles);var p=data.profiles[daily.index];
            stage.Paper(960,230,900,103,"F3E9D2",91);stage.Label("本日の相手　"+p.name,960,230,860,100,55,93,"1E1B18",3);
            new FaceRig(stage,p.id,960,495,145,10);
            string key="DAILY_TWIST_"+daily.twist.ToString().ToUpperInvariant();
            stage.Paper(960,750,1100,85,"1E1B18",91);stage.Label(data.Say(key),960,750,1050,83,40,93,"F3E9D2");
            TagButton(740,931,"対戦する",()=>StartMatch(daily.index));TagButton(1180,931,"タイトルへ",Title);
        }
        void Settings(bool reset)
        {
            ClearScreen();screen=ScreenId.Settings;BaseScene(false,false,true);
            stage.Paper(960,525,1510,918,"F3E9D2",92);
            stage.Label(reset?"学習データをリセットしますか？":"設定",960,180,1300,110,60,94,"1E1B18",3);
            if(reset){
                TagButton(735,600,"リセットする",()=>{save.ResetLearning();SaveSettings();});
                TagButton(1185,600,"キャンセル",()=>Settings(false));return;
            }
            VolumeRow("BGM",315,save.bgmVolume,v=>save.bgmVolume=v);
            VolumeRow("効果音",455,save.seVolume,v=>save.seVolume=v);
            string[] speeds={"おそい","ふつう","はやい","いっしゅん"};
            stage.Label("文字の速さ",650,600,400,80,40,95);
            TagButton(1220,600,speeds[save.textSpeed],()=>{save.textSpeed=(save.textSpeed+1)%4;SaveSettings();});
            TagButton(620,755,"ホイールの向きの反転\n"+(save.invertWheel?"オン":"オフ"),()=>{save.invertWheel=!save.invertWheel;SaveSettings();});
            TagButton(1290,755,"手ぶれ　"+(save.shake?"オン":"オフ"),()=>{save.shake=!save.shake;SaveSettings();});
            TagButton(620,930,"学習リセット",()=>Settings(true));TagButton(1290,930,"タイトルへ",Title);
            TagButton(960,930,"クレジット",Credits);
        }
        void VolumeRow(string name,int y,int value,Action<int> set)
        {
            stage.Label(name+"　"+value,550,y,410,86,42,95);
            TagButton(960,y,"−",()=>{set(Math.Max(0,value-1));SaveSettings();});
            TagButton(1390,y,"＋",()=>{set(Math.Min(10,value+1));SaveSettings();});
        }
        void SaveSettings(){save.Store();sound.Volume=save.seVolume/10f;sound.MusicVolume=save.bgmVolume/10f;Settings(false);}
        void Pause()
        {
            paused=true;resumeSpeed=Time.timeScale;Time.timeScale=0;tags.Clear();AudioListener.pause=true;
            overlay=stage.Group("一時中断",0,0);
            stage.Paper(960,540,1480,590,"F3E9D2",285,Shape.Rect,overlay);
            stage.Label(data.Say("PAUSE_TITLE"),960,400,1280,130,80,288,"1E1B18",3,overlay);
            TagButton(550,670,data.Say("PAUSE_RESUME"),Resume,overlay);
            TagButton(960,670,data.Say("PAUSE_RETRY"),()=>{Resume();StartMatch(round);},overlay);
            TagButton(1370,670,data.Say("PAUSE_TOTITLE"),()=>{Resume();Title();},overlay);
        }
        void Resume()
        {
            paused=false;Time.timeScale=resumeSpeed;resumeFrame=Time.frameCount;AudioListener.pause=false;
            tags.Clear();overlay.gameObject.SetActive(false);Destroy(overlay.gameObject);
        }
        void Share(string title)
        {
            Application.OpenURL(ShareUrl(data.Say("SHARE_TEXT"),profile.name,rules.Given,title));
        }
        public static string ShareUrl(string template,string opponent,int given,string title)
        {
            string message=template.Replace("{name}",opponent).Replace("{n}",given.ToString()).Replace("{称号}",title);
            return "https://twitter.com/intent/tweet?text="+Uri.EscapeDataString(message);
        }
        void SaveShot()
        {
            string folder=Path.Combine(Application.persistentDataPath,"Shots");Directory.CreateDirectory(folder);
            WriteShot(Path.Combine(folder,DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff")+".png"));
            sound.Play("SHUTTER");
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern void KaoDownloadPng(string filename,byte[] bytes,int length);
#endif
        void WriteShot(string path)
        {
            var cam=Camera.main;var originalPos=cam.transform.position;float originalSize=cam.orthographicSize;
            var old=cam.targetTexture;var active=RenderTexture.active;
            var target=RenderTexture.GetTemporary(1200,675,24);var image=new Texture2D(1200,675,TextureFormat.RGB24,false);
            try{
                cam.targetTexture=target;cam.transform.position=new Vector3(0,.5f,-10);cam.orthographicSize=4.1f;
                cam.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,1200,675),0,0);image.Apply();
                var bytes=image.EncodeToPNG();File.WriteAllBytes(path,bytes);
#if UNITY_WEBGL && !UNITY_EDITOR
                KaoDownloadPng(Path.GetFileName(path),bytes,bytes.Length);
#endif
            }finally{cam.targetTexture=old;cam.orthographicSize=originalSize;cam.transform.position=originalPos;
                RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);Destroy(image);}
        }
    }
}

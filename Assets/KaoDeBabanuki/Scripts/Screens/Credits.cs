using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace KaoDeBabanuki.Core
{
    public sealed partial class GameRoot
    {

#if UNITY_EDITOR
        public static string ReadCredits()
        {
            var sections=new List<string>{"フォント　SIL Open Font License 1.1"};
            const string licenses="Assets/KaoDeBabanuki/Fonts/Licenses";
            var paths=System.IO.Directory.GetFiles(licenses,"*.txt");
            Array.Sort(paths,StringComparer.Ordinal);
            foreach(string path in paths){
                foreach(string line in System.IO.File.ReadLines(path))
                    if(line.StartsWith("Copyright",StringComparison.OrdinalIgnoreCase)){sections.Add(line);break;}
            }
            const string audio="Docs/AUDIO_CREDITS.md";
            if(System.IO.File.Exists(audio)){
                var entries=new List<string>();
                foreach(string line in System.IO.File.ReadLines(audio)){
                    var row=line.Trim().Trim('|').Split('|');
                    if(row.Length<5){
                        string text=line.Trim().TrimStart('#').Trim();
                        if(text.Length>0 && text!="音のクレジット" && text!="音" && !text.StartsWith("```"))
                            entries.Add(text);
                        continue;
                    }
                    string id=row[0].Trim();
                    if(!(id.StartsWith("BGM_")||id.StartsWith("JINGLE_")||id.StartsWith("SE_")))continue;
                    string terms=row[row.Length-1].Trim();
                    if(System.Text.RegularExpressions.Regex.IsMatch(terms,@"(?:表記|掲載|クレジット)\s*[：:は]?\s*(?:不可|禁止)"))continue;
                    entries.Add(string.Join("　",Array.ConvertAll(row,cell=>cell.Trim())));
                }
                if(entries.Count>0){sections.Add("音");sections.AddRange(entries);}
            }
            return string.Join("\n\n",sections);
        }
#endif
        void Credits()
        {
            ClearScreen();screen=ScreenId.Credits;BaseScene(false,false,true);
#if UNITY_EDITOR
            string creditsText=ReadCredits();
#else
            string creditsText=Resources.Load<TextAsset>("Data/BuildCredits").text;
#endif
            stage.Paper(960,530,1620,932,"F3E9D2",92);
            stage.Label("クレジット",960,163,1300,100,58,94,"1E1B18",3);
            var body=stage.Label(creditsText,960,520,1400,540,35,94);
            body.alignment=TextAlignmentOptions.TopLeft;
            body.overflowMode=TextOverflowModes.Page;
            body.ForceMeshUpdate();
            if(body.textInfo.pageCount>1){
                TagButton(555,910,"前へ",()=>body.pageToDisplay=Math.Max(1,body.pageToDisplay-1));
                TagButton(1365,910,"次へ",()=>body.pageToDisplay=Math.Min(body.textInfo.pageCount,body.pageToDisplay+1));
            }
            TagButton(960,910,"設定へ",()=>Settings(false));
        }
    }
}

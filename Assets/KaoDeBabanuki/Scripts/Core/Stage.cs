using UnityEngine;
using TMPro;
using KaoDeBabanuki.Fx;

namespace KaoDeBabanuki.Core
{
    // Design space is measured in pixels from the top left of the stage.
    public sealed class Stage
    {
        public readonly Transform root;
        public readonly ArtCatalog art;
        readonly TMP_FontAsset[] fonts;
        public Stage(Font[] sources)
        {
            art=Resources.Load<ArtCatalog>("Paper");
            fonts=System.Array.ConvertAll(sources,FontProvider.Create);
            for(int i=1;i<fonts.Length;i++)fonts[i].fallbackFontAssetTable=new System.Collections.Generic.List<TMP_FontAsset>{fonts[0]};
            root=new GameObject("Stage").transform;
            root.position=new Vector3(-9.6f,5.4f);root.localScale=Vector3.one*.01f;
        }
        public void Clear()
        {
            foreach(Transform t in root){t.gameObject.SetActive(false);Object.Destroy(t.gameObject);}
        }
        public Transform Group(string name,float x,float y,Transform parent=null)
        {
            var t=new GameObject(name).transform;t.SetParent(parent??root,false);
            t.localPosition=new Vector3(x,-y);return t;
        }
        public static Color ColorOf(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
        public SpriteRenderer Draw(Sprite sprite,float x,float y,float w,float h,int order,Transform parent=null,Layer? shadow=null)
        {
            var t=Group(sprite.name,x,y,parent);
            var r=t.gameObject.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingOrder=order;
            t.localScale=new Vector3(w/sprite.bounds.size.x,h/sprite.bounds.size.y,1);
            if(shadow.HasValue)
            {
                var child=Group("Shadow",0,0,t);var sr=child.gameObject.AddComponent<SpriteRenderer>();
                sr.sprite=PaperShadow.Get(sprite,shadow.Value);sr.sortingOrder=order-1;
                var delta=PaperShadow.Offset(shadow.Value);
                child.localPosition=new Vector3(delta.x/t.localScale.x,delta.y/t.localScale.y);
            }
            return r;
        }
        public SpriteRenderer Art(string id,float x,float y,float w,float h,int z,Transform p=null,Layer? shadow=null)
            =>Draw(art.Get(id),x,y,w,h,z,p,shadow);
        public SpriteRenderer Paper(float x,float y,float w,float h,string color,int z,Shape shape=Shape.Rect,Transform parent=null,Layer layer=Layer.Pu)
        {
            var sprite=PaperSpriteFactory.Make(shape,ColorOf(color),layer);
            var paper=Draw(sprite,x,y,w*256/226,h*256/226,z,parent,layer);
            // Stretch only the middle of broad sheets; the torn edges remain pixel-sized.
            if(shape==Shape.Rect && ((w>350 && h>=36 && layer==Layer.Pu) || (w>900 && h>600)))
            {
                paper.transform.localScale=Vector3.one*100;
                paper.drawMode=SpriteDrawMode.Sliced;paper.size=new Vector2(w+30,h+30)/100;
                var sh=paper.transform.GetChild(0).GetComponent<SpriteRenderer>();
                sh.drawMode=SpriteDrawMode.Sliced;sh.size=paper.size;
                sh.transform.localPosition=(Vector3)PaperShadow.Offset(layer)/100;
            }
            return paper;
        }
        public TextMeshProUGUI Label(string value,float x,float y,float w,float h,float size,int z,string color="1E1B18",int font=0,Transform parent=null)
        {
            var go=new GameObject("Lettering",typeof(RectTransform),typeof(Canvas));
            var t=(RectTransform)go.transform;t.SetParent(parent??root,false);t.localPosition=new Vector3(x,-y);
            t.sizeDelta=new Vector2(w,h);
            var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.sortingOrder=z;
            var text=new GameObject("Text",typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.rectTransform.SetParent(t,false);text.rectTransform.anchorMin=Vector2.zero;text.rectTransform.anchorMax=Vector2.one;
            text.rectTransform.offsetMin=text.rectTransform.offsetMax=Vector2.zero;
            text.font=fonts[font];text.fontSize=size;text.alignment=TextAlignmentOptions.Center;text.color=ColorOf(color);
            text.raycastTarget=false;text.richText=false;text.text=value;
            return text;
        }
        public static Vector2 CursorPixel()=>Pixel(Input.mousePosition);
        public static Vector2 Pixel(Vector2 position)
        {
            var p=Camera.main.ScreenToWorldPoint(position);return new Vector2(p.x*100+960,540-p.y*100);
        }
    }
}

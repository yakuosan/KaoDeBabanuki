using System.Collections.Generic;
using UnityEngine;

namespace KaoDeBabanuki.Fx
{
    public enum Layer { Pb, P, Pm, Ps, Pxs, Pu, Pt }
    public enum Shape { Ellipse, Rect, Drop, Triangle }
    public static class FxClock { public static float Stepped => Mathf.Floor(Time.time*12)/12; }
    public static class Tween
    {
        public static float Sine(float t) => .5f-.5f*Mathf.Cos(Mathf.PI*t);
        public static float Quad(float t) => t*t;
        public static float Back(float t) { t-=1; return 1+t*t*(2.70158f*t+1.70158f); }
    }

    public static class PaperSpriteFactory
    {
        internal static readonly float[,] Layers = {
            {3,5,7,3,.30f,5},{4,10,14,4,.42f,6},{3,6,8,2.5f,.40f,4},
            {2.5f,3,4,1.5f,.38f,3.5f},{1.5f,2,3,1,.35f,2.5f},
            {3.5f,7,9,3,.42f,4},{4.5f,6,8,2,.45f,2.5f}};
        static readonly Dictionary<(Shape,Color32,Layer),Sprite> Cache = new Dictionary<(Shape,Color32,Layer),Sprite>();
        public static Sprite Make(Shape shape, Color32 color, Layer layer)
        {
            var key=(shape,color,layer);
            if(Cache.TryGetValue(key,out var sprite)) return sprite;
            int size=256, l=(int)layer;
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float u=x-127.5f,v=y-127.5f;
                float d;
                switch(shape)
                {
                    case Shape.Rect: d=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v))-113; break;
                    case Shape.Triangle: d=Mathf.Max(-v-105, Mathf.Abs(u)*.9f+v*.48f-53); break;
                    case Shape.Drop: d=v<0?Mathf.Sqrt(u*u+(v+34)*(v+34))-76:Mathf.Abs(u)+v*.62f-69; break;
                    default: d=Mathf.Sqrt(u*u+v*v)-113; break;
                }
                float n=(Mathf.PerlinNoise(x*.05f,y*.05f)-.5f)*Layers[l,5];
                float edge=Mathf.Clamp01(.5f-d+n);
                Color c=Color.Lerp(new Color32(251,246,234,255),color,edge);
                c.a=Mathf.Clamp01(.5f-d+Layers[l,0]+1.6f*n);
                pixels[y*size+x]=c;
            }
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
            tex.SetPixels32(pixels); tex.Apply();
            return Cache[key]=Sprite.Create(tex,new Rect(0,0,size,size),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,shape==Shape.Rect?Vector4.one*30:Vector4.zero);
        }
    }

    public static class PaperShadow
    {
        static readonly Dictionary<(Sprite,Layer),Sprite> Cache = new Dictionary<(Sprite,Layer),Sprite>();
        public static Vector2 Offset(Layer l) => new Vector2(PaperSpriteFactory.Layers[(int)l,1],-PaperSpriteFactory.Layers[(int)l,2]);
        public static Sprite Get(Sprite source,Layer layer)
        {
            if(Cache.TryGetValue((source,layer),out var shadow)) return shadow;
            var t=source.texture; int w=t.width,h=t.height;
            var pixels=t.GetPixels32(); var a=new float[w*h]; var b=new float[w*h];
            for(int i=0;i<a.Length;i++) a[i]=pixels[i].a;
            int radius=Mathf.Max(1,Mathf.RoundToInt(PaperSpriteFactory.Layers[(int)layer,3]));
            for(int pass=0;pass<6;pass++)
            {
                bool horizontal=pass%2==0; int count=horizontal?w:h,lines=horizontal?h:w;
                int stride=horizontal?1:w;
                for(int line=0;line<lines;line++)
                {
                    int start=horizontal?line*w:line; float sum=0;
                    for(int j=0;j<=Mathf.Min(radius,count-1);j++) sum+=a[start+j*stride];
                    for(int j=0;j<count;j++)
                    {
                        b[start+j*stride]=sum/(2*radius+1);
                        if(j>=radius) sum-=a[start+(j-radius)*stride];
                        if(j+radius+1<count) sum+=a[start+(j+radius+1)*stride];
                    }
                }
                var temp=a;a=b;b=temp;
            }
            for(int i=0;i<a.Length;i++) pixels[i]=new Color32(30,18,8,(byte)(a[i]*PaperSpriteFactory.Layers[(int)layer,4]));
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
            tex.SetPixels32(pixels);tex.Apply();
            return Cache[(source,layer)]=Sprite.Create(tex,source.rect,Vector2.one*.5f,source.pixelsPerUnit,0,SpriteMeshType.FullRect,source.border);
        }
    }
}

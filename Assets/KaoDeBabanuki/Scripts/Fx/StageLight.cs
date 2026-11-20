using UnityEngine;
namespace KaoDeBabanuki.Fx
{
    public sealed class StageLight : MonoBehaviour
    {
        Material material;Texture2D grain;
        public float Focus,Heart,Blue;
        public Vector2 Point=new Vector2(.5f,.25f);
        void Awake()
        {
            material=new Material(Resources.Load<Shader>("StageLight"));
            grain=new Texture2D(512,512,TextureFormat.RGBA32,false,true){wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Point};
            var rng=new System.Random(38);var pixels=new Color32[512*512];
            for(int i=0;i<pixels.Length;i++){byte n=(byte)rng.Next(256);pixels[i]=new Color32(n,n,n,255);}
            grain.SetPixels32(pixels);grain.Apply(false,true);material.SetTexture("_Grain",grain);
        }
        void OnRenderImage(RenderTexture src,RenderTexture dest)
        {
            material.SetFloat("_Heart",Heart);material.SetFloat("_Blue",Blue);material.SetFloat("_Focus",Focus);material.SetVector("_Point",Point);Graphics.Blit(src,dest,material);
        }
        void OnDestroy(){Destroy(material);Destroy(grain);}
    }
}

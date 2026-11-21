using UnityEngine;
using KaoDeBabanuki.Core;
using KaoDeBabanuki.Fx;

namespace KaoDeBabanuki.Face
{
    public sealed class FaceRig
    {
        readonly Stage stage;
        SpriteRenderer glasses,mirrorFrame;
        public void Remove(){pivot.gameObject.SetActive(false);Object.Destroy(pivot.gameObject);}
        public void GlassesLift(float amount){if(glasses)glasses.transform.localPosition=Vector3.up*(amount*.06f*r);}
        public void MirrorEntrance(float progress)
        {
            if(!mirrorFrame)return;
            mirrorFrame.transform.localPosition=new Vector3(0,(1-progress)*850-r*.23f);
            mirrorFrame.transform.localRotation=Quaternion.Euler(0,0,(1-progress)*150);
        }
        readonly Transform pivot,head;
        readonly SpriteRenderer[] pupils=new SpriteRenderer[2],lids=new SpriteRenderer[2],lashes=new SpriteRenderer[2],
            brows=new SpriteRenderer[2],cheeks=new SpriteRenderer[2];
        readonly SpriteRenderer[] drops=new SpriteRenderer[3],threads=new SpriteRenderer[3],streaks=new SpriteRenderer[3];
        readonly float[] descent=new float[3];
        readonly float[] sx={.90f,-.94f,.74f},sy={.42f,.28f,.86f};
        readonly SpriteRenderer mouth;
        readonly MouthSwapper swap=new MouthSwapper();
        readonly string who;
        readonly int depth;
        readonly float r,phase;
        float gazeX,gazeY,brow,blink;
        public FaceRig(Stage stage,string who,float x,float y,float radius,int order,Transform parent=null)
        {
            this.stage=stage;this.who=who;depth=order;r=radius;phase=Random.value*3.2f;
            pivot=stage.Group(who,x,y+2.2f*r,parent);head=stage.Group("Head",0,-2.2f*r,pivot);
            var big=r<120?Layer.Pm:Layer.P;
            Part(0,2.7f,.14f,1.2f,"C9A26B",0,Shape.Rect);
            stage.Art("CHR_BODY_"+who,0,1.79f*r,3.41f*r,1.71f*r,order+2,head,big);
            stage.Art("CHR_HAIR_"+who,0,0,3.4133f*r,3.4133f*r,order+4,head,big);
            string hair=who=="tome"?"A9A49A":who=="haru"?"4A3424":"2A2420";
            string lid=who=="tome"?"DCBCA0":who=="takumi"?"DDB799":who=="haru"?"EACBB3":"E6C3A5";
            if(who=="mirror"){hair="3E5478";lid="B6C6DB";}
            if(who=="misaki"){hair="3A2622";lid="E4C1A5";}
            if(who=="gen"){hair="4A3A2C";lid="CEA17C";}
            for(int i=0;i<2;i++)
            {
                int side=i*2-1,z=10+i*12;
                cheeks[i]=Part(side*.58f,.22f,.36f,.2f,"E28B7C",6);
                var eye=Part(side*.36f,-.12f,.44f,.34f,"FFFDF6",z);
                var mask=eye.gameObject.AddComponent<SpriteMask>();mask.sprite=eye.sprite;mask.isCustomRangeActive=true;
                mask.backSortingOrder=order+z;mask.frontSortingOrder=order+z+6;
                pupils[i]=Part(side*.36f,-.12f,.17f,.17f,"1E1B18",z+2);
                lids[i]=Part(side*.36f,-.3f,.56f,.42f,lid,z+4,Shape.Rect);
                lashes[i]=Part(side*.36f,-.23f,.47f,.045f,"1E1B18",z+6);
                foreach(var piece in new[]{pupils[i],lids[i],lashes[i]})
                    foreach(var renderer in piece.GetComponentsInChildren<SpriteRenderer>())renderer.maskInteraction=SpriteMaskInteraction.VisibleInsideMask;
                brows[i]=Part(side*.36f,-.5f,.44f,.08f,hair,36);
                Part(side*.055f,.15f,.044f,.044f,"1E1B18",40);
                if(who=="tome"||who=="gen") Part(side*.24f,.36f,.035f,.31f,"B59A83",38).transform.localRotation=Quaternion.Euler(0,0,side*16);
            }
            if(who=="mirror")mirrorFrame=stage.Art("MIRROR_FRAME",0,.23f*r,4.48f*r,5.2f*r,order,head);
            if(who=="gen")stage.Art("GEN_PIPE",0,0,3.4133f*r,3.4133f*r,order+43,head);
            if(who=="misaki")glasses=stage.Art("MISAKI_GLASSES",0,0,3.4133f*r,3.4133f*r,order+34,head);
            if(who=="takumi")stage.Art("GLASSES",0,0,3.4133f*r,3.4133f*r,order+34,head);
            if(who=="kaoru"){
                var tape=Part(.4f,-.5f,.18f,.09f,"F6EEC8",38,Shape.Rect);
                tape.transform.SetParent(brows[1].transform,true);tape.color=new Color(1,1,1,.55f);
            }
            Part(0,.015f,.20f,.32f,"CBA889",38,Shape.Triangle);
            mouth=stage.Art("CHR_MOUTH_4",0,.5f*r,.8533f*r,.8533f*r,order+42,head,Layer.Ps);
            if(who=="mirror")mouth.color=Stage.ColorOf("869EC2");
            for(int i=0;i<3;i++)
            {
                threads[i]=Part(sx[i],-1.75f,.008f,1,"F3E9D2",44,Shape.Rect);
                drops[i]=Part(sx[i],-sy[i],.22f,.30f,"9CCBE0",46,Shape.Drop);
                streaks[i]=Part((i-1)*.18f,-.52f,.036f,i==1?.26f:.2f,"9CCBE0",44,Shape.Rect);
            }
            blink=Random.Range(3f,5f);Pose(default,0);
        }
        SpriteRenderer Part(float x,float y,float w,float h,string color,int z,Shape shape=Shape.Ellipse)
        {
            if(who=="mirror"){
                switch(color){
                    case "FFFDF6":color="BFD0E6";break;
                    case "1E1B18":case "CBA889":case "E28B7C":color="3E5478";break;
                }
            }
            return stage.Paper(x*r,y*r,w*r,h*r,color,depth+z,shape,head,r<120?Layer.Pxs:Layer.Ps);
        }
        public System.Action SweatDrop;
        public void Pose(FaceState f,float dt)
        {
            float k=1-Mathf.Exp(-18*dt);
            gazeX=Mathf.Lerp(gazeX,f.gazeX,k);gazeY=Mathf.Lerp(gazeY,f.gazeY,k);
            brow=Mathf.Lerp(brow,f.brow,k);
            pivot.localRotation=Quaternion.Euler(0,0,.6f*Mathf.Sin((FxClock.Stepped+phase)*2*Mathf.PI/3.2f));
            blink-=dt;if(blink<-.12f)blink=Random.Range(3f,5f);
            float lid=who=="tome"?.55f:Mathf.Clamp((who=="haru"?.08f:.35f)-brow*.3f,0,.7f);
            if(blink<0)lid=Mathf.Lerp(lid,1,1-Mathf.Abs(blink+.06f)/.06f);
            for(int i=0;i<2;i++)
            {
                int side=i*2-1;float ex=side*.36f,edge=-.29f+.34f*lid;
                Pos(pupils[i],ex+gazeX*.12f,-.12f-gazeY*.09f);
                Pos(lids[i],ex,edge-.21f);Pos(lashes[i],ex,edge);
                Pos(brows[i],ex,-.5f-brow*.14f);brows[i].transform.localRotation=Quaternion.Euler(0,0,-side*brow*18);
                float blush=Mathf.Clamp01(f.blush+(who=="haru"?.45f:0));
                cheeks[i].gameObject.SetActive(blush>.05f);
                Size(cheeks[i],.36f*(.45f+.55f*blush),.2f*(.45f+.55f*blush));
            }
            swap.Tick(f.mouth,f.open,dt);
            var sprite=stage.art.Get("CHR_MOUTH_"+swap.Index);
            if(mouth.sprite!=sprite){mouth.sprite=sprite;mouth.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite=PaperShadow.Get(sprite,Layer.Ps);}
            var scale=mouth.transform.localScale;scale.y=scale.x*Mathf.Max(.001f,swap.Scale);mouth.transform.localScale=scale;
            for(int i=0;i<3;i++)
            {
                bool wet=f.sweat>.15f+i*.30f;
                if(wet&&descent[i]==0&&dt>0)SweatDrop?.Invoke();
                descent[i]=Mathf.MoveTowards(descent[i],wet?1:0,dt/(wet?.25f:.2f));
                float t=descent[i],length=(1.75f-sy[i])*t;
                drops[i].gameObject.SetActive(t>0);threads[i].gameObject.SetActive(t>0);
                Pos(drops[i],sx[i],-1.75f+length);Pos(threads[i],sx[i],-1.75f+length/2);Size(threads[i],.008f,length);
                drops[i].transform.localRotation=Quaternion.Euler(0,0,(8-5*t)*Mathf.Sin(FxClock.Stepped*14+i));
                streaks[i].gameObject.SetActive(f.sweat>.6f);
            }
        }
        public void OnlineTie()
        {
            Part(0,1.35f,.23f,.48f,"3E5A7A",6,Shape.Triangle);
            Part(0,1.10f,.20f,.13f,"3E5A7A",8,Shape.Rect);
        }
        public Vector3 TutorialSweatPosition=>drops[0].gameObject.activeSelf?drops[0].transform.position:
            head.TransformPoint(new Vector3(sx[0]*r,sy[0]*r));
        static Sprite clipSprite;
        public void ClipTo(float x,float y,float width,float height)
        {
            if(!clipSprite){
                var tex=Texture2D.whiteTexture;
                clipSprite=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),Vector2.one*.5f,1);
            }
            // Each eye already owns a private stencil range. Clip the surrounding
            // parts to the TV without opening up those stencils to the whole TV.
            void MaskRange(int back,int front)
            {
                var t=stage.Group("TV mask",x,y);
                t.localScale=new Vector3(width/clipSprite.bounds.size.x,height/clipSprite.bounds.size.y,1);
                var mask=t.gameObject.AddComponent<SpriteMask>();mask.sprite=clipSprite;
                mask.isCustomRangeActive=true;mask.backSortingOrder=depth+back;mask.frontSortingOrder=depth+front;
                foreach(var sr in pivot.GetComponentsInChildren<SpriteRenderer>(true))
                    if(sr.sortingOrder>mask.backSortingOrder && sr.sortingOrder<=mask.frontSortingOrder)
                        sr.maskInteraction=SpriteMaskInteraction.VisibleInsideMask;
            }
            MaskRange(-2,8);MaskRange(29,48);
        }
        public void Dim(bool dim)
        {
            foreach(var r in pivot.GetComponentsInChildren<SpriteRenderer>(true))
                r.color=dim?new Color(.62f,.62f,.66f,r.color.a):new Color(1,1,1,r.color.a);
        }
        public void TrimBody(float bottom)
        {
            // A photo or TV can end halfway through the jacket. Clip its texture
            // in local space so the bamboo and collar stay inside the print.
            for(int i=0;i<2;i++){
                var piece=head.GetChild(i);
                foreach(var sr in piece.GetComponentsInChildren<SpriteRenderer>()){
                    float height=sr.sprite.bounds.size.y*piece.localScale.y;
                    float center=-piece.localPosition.y,top=center-height/2;
                    float fraction=Mathf.Clamp01((bottom-top)/height);
                    if(fraction<=0){sr.enabled=false;continue;}
                    if(fraction>=1)continue;
                    var old=sr.sprite;var rect=old.rect;rect.y+=rect.height*(1-fraction);rect.height*=fraction;
                    sr.sprite=Sprite.Create(old.texture,rect,new Vector2(.5f,1-.5f/fraction),old.pixelsPerUnit,0,SpriteMeshType.FullRect);
                    sr.gameObject.AddComponent<CroppedPaper>().sprite=sr.sprite;
                }
            }
        }
        void Pos(SpriteRenderer s,float x,float y)=>s.transform.localPosition=new Vector3(x*r,-y*r);
        void Size(SpriteRenderer s,float w,float h)=>s.transform.localScale=new Vector3(w*r/2.26f,h*r/2.26f,1);
    }
}

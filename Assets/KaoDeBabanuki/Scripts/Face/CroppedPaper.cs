using UnityEngine;
namespace KaoDeBabanuki.Face
{
    // A photograph owns its cropped sprite, while its source texture is shared.
    public sealed class CroppedPaper : MonoBehaviour
    {
        public Sprite sprite;
        void OnDestroy(){if(sprite)Destroy(sprite);}
    }
}

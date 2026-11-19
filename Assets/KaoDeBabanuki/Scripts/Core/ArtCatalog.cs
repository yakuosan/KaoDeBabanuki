using System;
using UnityEngine;
namespace KaoDeBabanuki.Core
{
    public sealed class ArtCatalog : ScriptableObject
    {
        public Sprite[] pieces;
        public Sprite Get(string id) => Array.Find(pieces,s=>s.name==id) ?? throw new InvalidOperationException("Missing paper: "+id);
    }
}

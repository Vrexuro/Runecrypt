using UnityEngine;

namespace Runecrypt.Game
{
    // Renderer yang dibuat dari kode hanya mendapat material Sprite-Lit di Editor; di exe ia memakai
    // Sprites-Default dan mengabaikan Light2D. Shader ikut build karena dipakai prefab.
    public static class LitRenderer
    {
        public const string ShaderName = "Universal Render Pipeline/2D/Sprite-Lit-Default";
        static Material material;

        public static T AddLit<T>(this GameObject go) where T : Renderer
        {
            if (material == null) material = new Material(Shader.Find(ShaderName));
            var r = go.AddComponent<T>();
            r.sharedMaterial = material;
            return r;
        }
    }
}

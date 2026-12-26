using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastLecture
{
    public static class WorldSign
    {
        static Font font;
        static Material material;
        const int Resolution=128;

        static void Initialize()
        {
            if(material) return;
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            string chars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789- .:<>/+";
            for(int i=0x410;i<=0x44f;i++) chars+=(char)i;
            chars+="Ёё";
            font.RequestCharactersInTexture(chars,Resolution,FontStyle.Normal);
            material=new Material(Resources.Load<Shader>("Shaders/SignText"));
            material.mainTexture=font.material.mainTexture;
        }

        public static GameObject Create(string text,Vector3 position,Quaternion rotation,float height,Color color,Transform parent)
        {
            Initialize();
            var glyphs=new List<CharacterInfo>();
            float width=0, bottom=0, top=0;
            foreach(char c in text)
            {
                if(!font.GetCharacterInfo(c,out CharacterInfo g,Resolution,FontStyle.Normal)) continue;
                glyphs.Add(g); width+=g.advance;
                bottom=Mathf.Min(bottom,g.minY); top=Mathf.Max(top,g.maxY);
            }
            float scale=height/Mathf.Max(1,top-bottom), x=-width/2, middle=(top+bottom)/2;
            var vertices=new List<Vector3>(); var uv=new List<Vector2>();
            var colors=new List<Color>(); var triangles=new List<int>();
            foreach(var g in glyphs)
            {
                int n=vertices.Count;
                vertices.Add(new Vector3((x+g.minX)*scale,(g.minY-middle)*scale,0));
                vertices.Add(new Vector3((x+g.minX)*scale,(g.maxY-middle)*scale,0));
                vertices.Add(new Vector3((x+g.maxX)*scale,(g.maxY-middle)*scale,0));
                vertices.Add(new Vector3((x+g.maxX)*scale,(g.minY-middle)*scale,0));
                uv.Add(g.uvBottomLeft); uv.Add(g.uvTopLeft); uv.Add(g.uvTopRight); uv.Add(g.uvBottomRight);
                for(int j=0;j<4;j++) colors.Add(color);
                triangles.AddRange(new [] {n,n+1,n+2,n,n+2,n+3});
                x+=g.advance;
            }
            var mesh=new Mesh { name=text };
            mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.SetColors(colors);
            mesh.SetTriangles(triangles,0); mesh.RecalculateBounds();
            var go=new GameObject(text); go.transform.SetParent(parent);
            go.transform.position=position; go.transform.rotation=rotation;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>(); renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            return go;
        }
    }
}

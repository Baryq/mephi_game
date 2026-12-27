Shader "LastLecture/SpurGlass"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        ZWrite Off
        Blend SrcAlpha One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Output { float4 pos : SV_POSITION; float3 world : TEXCOORD0; };
            Output vert(float4 vertex : POSITION)
            {
                Output o;
                o.pos=UnityObjectToClipPos(vertex);
                o.world=mul(unity_ObjectToWorld,vertex).xyz;
                return o;
            }
            fixed4 frag(Output i) : SV_Target
            {
                // Reflect the ceiling strips in both vertical panes, keeping the yard visible.
                float3 ray=normalize(i.world-_WorldSpaceCameraPos);
                float3 ceiling=i.world+reflect(ray,float3(1,0,0))*(5.98-i.world.y)/max(ray.y,.001);
                float2 uv=float2(abs(ceiling.x)-40,ceiling.z-33);
                float strip=1-smoothstep(.22,.32,abs(frac(uv.x/1.62)-.5)*1.62);
                float panel=1-smoothstep(.33,.4,abs(frac((uv.y-1.09)/.8)-.5)*.8);
                float lamp=strip*panel*step(abs(uv.x),8.1)*step(2.5,uv.y)*step(uv.y,8.9)*step(.01,ray.y);
                float fresnel=pow(1-abs(ray.x),3);
                return fixed4(.61,.8,1,.26+.21*fresnel+.24*lamp);
            }
            ENDCG
        }
    }
}

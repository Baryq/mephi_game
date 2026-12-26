Shader "LastLecture/CampusSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct skyData { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            skyData vert(float4 vertex : POSITION)
            {
                skyData v; v.pos=UnityObjectToClipPos(vertex);
                v.ray=vertex.xyz; return v;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(17.134,61.42)))*12758.17); }
            float noise(float2 p)
            {
                float2 d=frac(p); d=d*d*(3-2*d);
                float2 i=floor(p);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),d.x),
                            lerp(hash(i+float2(0,1)),hash(i+1),d.x),d.y);
            }
            fixed4 frag(skyData v) : SV_Target
            {
                float3 d=normalize(v.ray);
                float h=saturate(d.y);
                float sunset=saturate(dot(d,normalize(float3(-.72,.05,-1))));
                float3 horizon=lerp(float3(.21,.29,.37),float3(.74,.49,.39),pow(sunset,6));
                float3 sky=lerp(horizon,float3(.035,.081,.16),pow(h,.44));
                float2 p=d.xz*float2(1.7,3.8)/(h+.08);
                float n=noise(p)*.54+noise(p*2.35)*.27+noise(p*5.2)*.13+noise(p*11)*.06;
                sky=lerp(sky,float3(.16,.18,.24)+.09*sunset,smoothstep(.43,.64,n)*smoothstep(.01,.20,h)*.69);
                return fixed4(sky,1);
            }
            ENDCG
        }
    }
}

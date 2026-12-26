Shader "LastLecture/PatrolBeam" {
    SubShader {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" }
        Pass {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct V { float4 pos:SV_POSITION; float power:TEXCOORD0; };
            V vert(float4 vertex:POSITION, float4 color:COLOR) {
                V o;
                o.pos=UnityObjectToClipPos(vertex);
                o.power=color.a;
                return o;
            }
            fixed4 frag(V i):SV_Target { return fixed4(1,.89,.64,.095*i.power*i.power); }
            ENDCG
        }
    }
}

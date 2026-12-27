Shader "LastLecture/SpurContact"
{
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" }
        ZWrite Off
        Blend DstColor Zero
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Output { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Output vert(float4 vertex : POSITION, float2 uv : TEXCOORD0, float3 normal : NORMAL)
            {
                Output o;
                o.pos=UnityObjectToClipPos(vertex);
                o.uv=UnityObjectToWorldNormal(normal).y>.9 ? uv : float2(0,0);
                return o;
            }
            fixed4 frag(Output i) : SV_Target
            {
                float2 edge=abs(i.uv*2-1);
                float2 fade=1-smoothstep(float2(.68,.16),1,edge);
                return fixed4(1-float3(.42,.405,.38)*fade.x*fade.y,1);
            }
            ENDCG
        }
    }
}

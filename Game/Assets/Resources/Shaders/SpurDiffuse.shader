Shader "LastLecture/SpurDiffuse"
{
    Properties { _Color ("Finish", Color) = (1,1,1,1) }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color;
            struct Output { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; };
            Output vert(float4 vertex : POSITION, float3 normal : NORMAL)
            {
                Output o;
                o.pos=UnityObjectToClipPos(vertex);
                o.world=mul(unity_ObjectToWorld,vertex).xyz;
                o.normal=UnityObjectToWorldNormal(normal);
                return o;
            }
            fixed4 frag(Output i) : SV_Target
            {
                // Broad reflected light from the glazing and the bank of rear lamps.
                float x=abs(abs(i.world.x)-40);
                float rear=smoothstep(33,41,i.world.z);
                float side=smoothstep(3,9,x);
                float wall=smoothstep(0,5,i.world.y);
                float3 n=abs(normalize(i.normal));
                float ceiling=.84+.26*rear+.12*side;
                float vertical=.98-.17*wall+.07*cos(.63*x)+.07*side;
                float shade=lerp(vertical,ceiling,n.y);
                shade*=1-.29*smoothstep(5.58,5.91,i.world.y)*(1-n.y);
                return fixed4(_Color.rgb*shade+float3(0,.014,.035)*side,1);
            }
            ENDCG
        }
    }
}

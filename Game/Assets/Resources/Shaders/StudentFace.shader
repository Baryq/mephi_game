Shader "LastLecture/StudentFace"
{
    Properties
    {
        _MainTex ("Portrait", 2D) = "white" {}
        _Profile ("Profile", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert
        #pragma target 3.0
        sampler2D _MainTex;
        sampler2D _Profile;
        struct Input
        {
            float2 uv_MainTex;
            float2 uv2_Profile;
            float4 color : COLOR;
        };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed3 portrait=tex2D(_MainTex,IN.uv_MainTex).rgb;
            fixed3 side=tex2D(_Profile,IN.uv2_Profile).rgb;
            o.Albedo=lerp(portrait,side,IN.color.r);
            o.Alpha=1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}

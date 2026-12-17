Shader "NeuroDrive/AvisoAmarillo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Coche", 2D) = "white" {}
        _Pulso ("Pulso", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Pulso;
            struct Datos { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Datos vert(appdata_base v)
            {
                Datos o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            fixed4 frag(Datos i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                float brillo = max(c.r, max(c.g, c.b));
                float3 amarillo = float3(1, 0.85, 0.005) * (0.32 + 0.68 * brillo);
                c.rgb = lerp(c.rgb, amarillo, _Pulso);
                return c;
            }
            ENDCG
        }
    }
}

// Fotoğraf aracının (SpriteBaker) modeli boyarken kullandığı basit shader.
// Modelin kendi rengini alır, sol üstten gelen sabit bir ışıkla hafifçe gölgeler.
Shader "Hidden/SpriteBaker"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Pass
        {
            ZWrite On
            ZTest LEqual
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _Color;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 lightDir = normalize(float3(-0.45, 0.8, -0.45));
                float light = dot(normalize(i.normal), lightDir) * 0.5 + 0.5;
                float3 color = tex2D(_MainTex, i.uv).rgb * _Color.rgb;
                return fixed4(color * lerp(0.5, 1.05, light), 1);
            }
            ENDCG
        }
    }
}

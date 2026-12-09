Shader "Brushes/BrushStamp"
{
    Properties
    {
        _MainTex ("Canvas", 2D) = "white" {}
        _BrushUV ("Brush UV", Vector) = (0.5, 0.5, 0, 0)
        _BrushRadius ("Brush Radius (UV)", Float) = 0.03
        _BrushColor ("Brush Color", Color) = (1, 0, 0, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            ZTest Always Cull Off ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float2 _BrushUV;
            float _BrushRadius;
            fixed4 _BrushColor;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_TARGET
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                float dist = distance(i.uv, _BrushUV);

                // Glatka ivica kruga
                float mask = 1.0 - smoothstep(_BrushRadius * 0.7, _BrushRadius, dist);
                return lerp(col, _BrushColor, mask * _BrushColor.a);
            }
            ENDCG
        }
    }
}
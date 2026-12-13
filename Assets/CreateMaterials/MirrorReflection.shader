//Mystery4の鏡の表面。MirrorReflectionが描画した反射の映像を画面座標で貼り付ける
//反射の映像がないとき（鏡の中に映った、さらに奥の鏡など）は_FallbackColorの単色で表示する
Shader "EscapeRoom/MirrorReflection"
{
    Properties
    {
        _Tint ("Tint", Color) = (0.92, 0.94, 0.96, 1)
        _FallbackColor ("Fallback Color", Color) = (0.55, 0.58, 0.62, 1)
        _ReflectionTex ("Reflection", 2D) = "gray" {}
        _UseReflection ("Use Reflection", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _ReflectionTex;
            fixed4 _Tint;
            fixed4 _FallbackColor;
            float _UseReflection;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            v2f vert(float4 vertex : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 reflection = tex2Dproj(_ReflectionTex, UNITY_PROJ_COORD(i.screenPos)) * _Tint;
                return lerp(_FallbackColor, reflection, _UseReflection);
            }
            ENDCG
        }
    }
}

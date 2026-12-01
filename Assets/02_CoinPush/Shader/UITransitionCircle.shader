Shader "UI/Transition Circle"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _HoleCenterRadius ("Hole Center / Radius (Normalized Screen)", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "CanUseSpriteAtlas" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        // A binary stencil cannot retain edge coverage. Blend the circular
        // cutout directly, keeping its antialiasing independent of texture size.
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 screenPosition : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _Color;
            float4 _HoleCenterRadius;

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.screenPosition = ComputeScreenPos(output.vertex);
                output.color = input.color * _Color;
                output.uv = input.uv;
                return output;
            }

            float4 frag(v2f input) : SV_Target
            {
                float4 color = tex2D(_MainTex, input.uv) * input.color;
                float2 radius = _HoleCenterRadius.zw;
                if (min(radius.x, radius.y) > 0.000001)
                {
                    float2 screenPosition = input.screenPosition.xy / input.screenPosition.w;
                    float distanceToEdge = length((screenPosition - _HoleCenterRadius.xy) / radius) - 1.0;
                    float pixelWidth = max(fwidth(distanceToEdge), 0.000001);
                    color.a *= smoothstep(-0.5 * pixelWidth, 0.5 * pixelWidth, distanceToEdge);
                }
                return color;
            }
            ENDCG
        }
    }
}

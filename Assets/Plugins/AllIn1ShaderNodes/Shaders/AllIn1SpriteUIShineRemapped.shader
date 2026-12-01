Shader "AllIn1ShaderNodes/Compatibility/Sprite UI Shine"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [HDR] _ShineColor ("Shine Color", Color) = (1,1,1,1)
        _ShineLocation ("Shine Location", Range(0,1)) = 0.5
        _ShineRotate ("Shine Rotation", Range(0,6.2831)) = 0
        _ShineWidth ("Shine Width", Range(0.05,1)) = 0.1
        _ShineGlow ("Shine Glow", Range(0,100)) = 1
        [NoScaleOffset] _ShineMask ("Shine Mask", 2D) = "white" {}

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [HideInInspector] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
        [HideInInspector] _MySrcMode ("Source Blend", Float) = 5
        [HideInInspector] _MyDstMode ("Destination Blend", Float) = 10
        [HideInInspector] _ZTestMode ("Depth Test", Float) = 4
        [HideInInspector] _ZWrite ("Depth Write", Float) = 0
        [HideInInspector] _CullingOption ("Cull", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull [_CullingOption]
        Lighting Off
        ZWrite [_ZWrite]
        ZTest [_ZTestMode]
        Blend [_MySrcMode] [_MyDstMode]
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma shader_feature_local _ SHINE_ON
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            float4 Shine(float4 c, float2 uv, float4 shineColor, float location,
                float rotate, float width, float glow, sampler2D maskTex)
            {
                float s = sin(rotate), co = cos(rotate);
                float2 p = uv - 0.5;
                p = float2(co * p.x - s * p.y, s * p.x + co * p.y) + 0.5;
                float d = (p.x + p.y) * 0.5;
                float band = saturate(1.0 - abs(d - location) / max(width, 0.0001));
                c.rgb += c.a * band * glow * shineColor.rgb * tex2D(maskTex, uv).a;
                return c;
            }

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _ShineMask;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            fixed4 _ShineColor;
            float _ShineLocation;
            float _ShineRotate;
            float _ShineWidth;
            float _ShineGlow;

            v2f vert(appdata_t input)
            {
                v2f output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.worldPosition = input.vertex;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.texcoord = input.texcoord;
                output.color = input.color * _Color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                fixed4 color = (tex2D(_MainTex, input.texcoord) + _TextureSampleAdd) * input.color;

                #if defined(SHINE_ON)
                    color = Shine(color, input.texcoord, _ShineColor, _ShineLocation,
                        _ShineRotate, _ShineWidth, _ShineGlow, _ShineMask);
                #endif

                #if defined(UNITY_UI_CLIP_RECT)
                    color.a *= UnityGet2DClipping(input.worldPosition.xy, _ClipRect);
                #endif

                #if defined(UNITY_UI_ALPHACLIP)
                    clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }
}

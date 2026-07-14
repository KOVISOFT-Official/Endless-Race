Shader "Custom/GradientSkybox"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.2,0.5,1,1)
        _BottomColor ("Bottom Color", Color) = (1,1,1,1)

        _Horizon ("Horizon Height", Range(-1,1)) = 0
        _Blend ("Blend Width", Range(0.01,1)) = 0.25
        _Rotation ("Gradient Rotation", Range(0,360)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Background"
            "RenderType"="Background"
            "PreviewType"="Skybox"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            fixed4 _TopColor;
            fixed4 _BottomColor;

            float _Horizon;
            float _Blend;
            float _Rotation;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = normalize(v.vertex.xyz);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Convert degrees to radians
                float angle = radians(_Rotation);

                // Rotation matrix (around Z axis)
                float s = sin(angle);
                float c = cos(angle);

                float2 rotatedDir;
                rotatedDir.x = i.dir.x * c - i.dir.y * s;
                rotatedDir.y = i.dir.x * s + i.dir.y * c;

                // Use rotated Y value for the gradient
                float y = rotatedDir.y;

                float t = smoothstep(
                    _Horizon - _Blend,
                    _Horizon + _Blend,
                    y);

                return lerp(_BottomColor, _TopColor, t);
            }

            ENDCG
        }
    }

    FallBack Off
}
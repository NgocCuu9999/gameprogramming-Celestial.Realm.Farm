// Turns the painted spring garden into summer, autumn or winter by hue, so one picture serves all four seasons.
// The same steps are written out in ArtSource/draw/seasonal.py, where they were tried first.
Shader "Celestial/Seasonal"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer colour", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #include "UnitySprites.cginc"

            float4 _CelestialSeason;    // summer, autumn, winter

            float3 ToHsv(float3 c)
            {
                float mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), d = max(mx - mn, 1e-5);
                float h = mx == c.r ? (c.g - c.b) / d : mx == c.g ? (c.b - c.r) / d + 2 : (c.r - c.g) / d + 4;
                return float3(frac(h / 6 + 1), (mx - mn) / max(mx, 1e-5), mx);
            }

            float3 ToRgb(float h, float s, float v)
            {
                float3 k = fmod(float3(5, 3, 1) + h * 6 + 6, 6);
                return v - v * s * saturate(min(k, 4 - k));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(i.texcoord);
                float3 p = c.rgb;
                float3 w = _CelestialSeason.xyz;
                if (w.x + w.y + w.z > .001)
                {
                    float3 q = ToHsv(p);
                    float h = q.x, s = q.y, v = q.z;
                    float leaf = smoothstep(.15, .20, h) * (1 - smoothstep(.42, .47, h)) * smoothstep(.18, .34, s);
                    float pink = max(smoothstep(.87, .91, h), 1 - smoothstep(.005, .02, h)) * smoothstep(.14, .24, s) *
                        smoothstep(.62, .74, v) * (1 - smoothstep(.62, .74, s));
                    float water = smoothstep(.46, .49, h) * (1 - smoothstep(.555, .60, h)) * smoothstep(.30, .45, s);
                    float soil = smoothstep(.07, .09, h) * (1 - smoothstep(.135, .15, h)) * smoothstep(.52, .66, v) *
                        smoothstep(.22, .32, s) * (1 - smoothstep(.60, .72, s));
                    float wrap = h > .5 ? 1 : 0;
                    float3 a = ToRgb(h + leaf * .028 + pink * (.30 - h + wrap), saturate(s * (1 + .10 * leaf + .25 * pink)),
                        v * (1 - .07 * leaf - .30 * pink));
                    p = lerp(p, a, w.x);
                    float tree = smoothstep(.225, .29, h);
                    float tone = lerp(.150, .022 + .080 * smoothstep(.40, .90, v), tree);
                    a = ToRgb(h + leaf * (tone - h) * (.80 + .16 * tree) + pink * (.045 - h + wrap),
                        saturate(s * (1 + .02 * leaf) + pink * .30), v * (1 + .03 * leaf - .10 * pink));
                    p = lerp(p, a, w.y);
                    float lum = dot(c.rgb, float3(.30, .59, .11));
                    float3 snow = float3(.70 + .30 * lum, .78 + .24 * lum, .90 + .12 * lum);
                    float3 cold = lum * float3(.62, .80, .92);
                    float3 ice = float3(.62 + .36 * lum, .80 + .22 * lum, .90 + .12 * lum);
                    a = lerp(c.rgb, cold, leaf * .55);
                    a = lerp(a, snow, saturate(leaf * smoothstep(.40, .66, v) + pink * .85 + soil * .55));
                    a = lerp(a, ice, water * .62);
                    p = lerp(p, saturate(a), w.z);
                }
                fixed4 o = fixed4(p, c.a) * i.color;
                o.rgb *= o.a;
                return o;
            }
            ENDCG
        }
    }
}

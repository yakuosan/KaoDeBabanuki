Shader "KaoDeBabanuki/StageLight"
{
    Properties { _MainTex ("Stage", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Grain;
            float4 _Point;
            float _Focus,_Heart,_Blue;
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv=lerp(i.uv,_Point.xy,_Focus*(1-1/1.06));
                fixed3 c=tex2D(_MainTex,uv).rgb;
                float gray=dot(c,float3(.299,.587,.114));
                c=lerp(c,gray.xxx,.60*_Focus);
                float d=length((uv-_Point.xy)*float2(1.7778,1));
                c*=1-_Focus*.85*smoothstep(.12,.34,d);
                c=lerp(c,float3(.82,.27,.18),_Heart*smoothstep(.35,.68,length(i.uv-.5)));
                c=lerp(c,float3(.57,.78,.91),_Blue);
                float grain=tex2D(_Grain,i.uv*_ScreenParams.xy/512).r;
                return fixed4(lerp(c,c*(.45+grain*1.1),.11),1);
            }
            ENDCG
        }
    }
}

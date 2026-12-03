float GetProceduralHeight(float2 worldPos, float time, float XScale, float YScale, float XSpeed, float YSpeed)
{
    float2 scaledPos = float2(worldPos.x * XScale, worldPos.y * YScale);
    float baseHeight = sin(scaledPos.x + time * XSpeed) * cos(scaledPos.y + time * YSpeed);
    return (baseHeight);
}

void DuneHeight_float(float2 WorldPos, float Time, float XScale, float YScale, float XSpeed, float YSpeed, out float Height, out float3 Normal)
{
    float h0 = GetProceduralHeight(WorldPos, Time, XScale,YScale, XSpeed, YSpeed);
    
    float eps = 0.1;
    float hx = GetProceduralHeight(WorldPos + float2(eps, 0.0), Time, XScale,YScale, XSpeed, YSpeed);
    float hz = GetProceduralHeight(WorldPos + float2(0.0, eps), Time, XScale,YScale, XSpeed, YSpeed);

    float3 tanX = float3(eps, hx - h0, 0.0);
    float3 tanZ = float3(0.0, hz - h0, eps);
    
    Normal = normalize(cross(tanZ, tanX));
    Height = h0;;
}
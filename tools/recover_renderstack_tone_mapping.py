"""Install only original native-backed tone-mapping bodies; prior leaves stay unchanged."""
from pathlib import Path
import re
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-tone-mapping-native.json'
PROOF='evidence/renderstack-tone-mapping-recovery.json'
SOURCES={
    'DeluxeFilmicCurve':'RenderStackStructure/ImageEffects/UltimateBloomStructure/DeluxeFilmicCurve.cs',
    'Tonemapping':'RenderStackStructure/ImageEffects/TonemappingStructure/Tonemapping.cs',
    'TonemappingProfile':'RenderStackStructure/ImageEffects/TonemappingStructure/TonemappingProfile.cs',
    'TonemappingSettings':'RenderStackStructure/ImageEffects/TonemappingStructure/TonemappingSettings.cs',
    'PhotographicTonemapper':'RenderStackStructure/ImageEffects/PhotographicTonemapperStructure/PhotographicTonemapper.cs',
    'PhotographicTonemapperProfile':'RenderStackStructure/ImageEffects/PhotographicTonemapperStructure/PhotographicTonemapperProfile.cs',
}
ENUMS=['RenderStackStructure/ImageEffects/TonemappingStructure/TonemapType.cs','RenderStackStructure/ImageEffects/PhotographicTonemapperStructure/Mode.cs','RenderStackStructure/ImageEffects/PhotographicTonemapperStructure/AdaptiveTexSize.cs']
INITIALIZERS={
    0x0194:('Tonemapping',{'ToneParamsId':'Shader.PropertyToID("_ToneParams")','SecondaryToneParamsId':'Shader.PropertyToID("_SecondaryToneParams")','ShadowToneParamsId':'Shader.PropertyToID("_ShadowParams")'},'0x4A0B460'),
    0x0269:('PhotographicTonemapper',{'RangeScaleId':'Shader.PropertyToID("_RangeScale")','CurveId':'Shader.PropertyToID("_Curve")','ExposureAdjustmentId':'Shader.PropertyToID("_ExposureAdjustment")','AdaptionSpeedId':'Shader.PropertyToID("_AdaptionSpeed")','HDRParamsId':'Shader.PropertyToID("_HdrParams")','SmallTexId':'Shader.PropertyToID("_SmallTex")'},'0x4A14480'),
}
FIELD_INITIALIZERS={
    'TonemappingProfile':{'_values':'new Vector3(-1f, 2.72f, 0.15f)','_secondaryToneValues':'new Vector3(0.59f, 0.14f, 0.14f)','_shadowToneValues':'new Vector4(0.201f, 0.7f, 2f, 0.5f)'},
    'PhotographicTonemapper':{'_downsampleTargets':'Array.Empty<int>()'},
    'DeluxeFilmicCurve':{'m_WhitePoint':'1f','m_CrossOverPoint':'0.3f','m_ToeStrength':'0.98f','m_Highlights':'0.5f'},
}
BODIES={
0x0106:('DeluxeFilmicCurve','return Mathf.Exp(-2f) * ((1f - m_Highlights) * 20f + 2f);'),
0x0107:('DeluxeFilmicCurve','''float numerator = (c - b) * (1f - t);
return numerator / ((w - c) * (1f - s) + numerator);'''),
0x0108:('DeluxeFilmicCurve','return (x * m_ToeCoef.x + m_ToeCoef.z) / (x * m_ToeCoef.y + m_ToeCoef.w);'),
0x0109:('DeluxeFilmicCurve','return (x * m_ShoulderCoef.x + m_ShoulderCoef.z) / (x * m_ShoulderCoef.y + m_ShoulderCoef.w) + k;'),
0x010A:('DeluxeFilmicCurve','''return m_CrossOverPoint >= x ? Toe(x, t, c, b, s, w, k) : Shoulder(x, t, c, b, s, w, k);'''),
0x010B:('DeluxeFilmicCurve','m_k = ComputeK(m_ToeStrength, m_CrossOverPoint, m_BlackPoint, m_ShoulderStrength, m_WhitePoint);'),
0x010C:('DeluxeFilmicCurve','''float a = (1f - t) * k;
m_ToeCoef = new Vector4(a, -t, a * -b, c - (1f - t) * b);
m_ShoulderCoef = new Vector4(1f - k, s, (1f - k) * -c, (1f - s) * w - c);'''),
0x010D:('DeluxeFilmicCurve','''StoreK();
ComputeShaderCoefficients(m_ToeStrength, m_CrossOverPoint, m_BlackPoint, m_ShoulderStrength, m_WhitePoint, m_k);'''),
0x010E:('DeluxeFilmicCurve',''),
0x018C:('Tonemapping','return _value.Current.Enabled;'),
0x018D:('Tonemapping','''TonemappingSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x018E:('Tonemapping','return Values__BackingField;'),
0x018F:('Tonemapping','Values__BackingField = value;'),
0x0190:('Tonemapping','''_profile = profile;
TonemappingSettings initial = default;
initial.Enabled = profile.IsEnabled;
Vector4 shadow = profile.ShadowToneValues;
initial.ShadowPivot = shadow.x;
initial.ShadowContrast = shadow.y;
initial.ShadowBalance = shadow.w;
_value = new VolumeValue<TonemappingSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<TonemappingSettings>.Normalizer(TonemappingSettings.Normalize));
Values = profile.Values;
_material = new Material(profile.Shader);'''),
0x0191:('Tonemapping','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x0192:('Tonemapping','''ApplyMode();
TonemappingSettings current = _value.Current;
Vector3 values = Values;
_material.SetVector(ToneParamsId, new Vector4(values.x, values.y, values.z, values.z));
Vector3 secondary = _profile.SecondaryToneValues;
_material.SetVector(SecondaryToneParamsId, new Vector4(secondary.x, secondary.y, secondary.z, secondary.z));
_material.SetVector(ShadowToneParamsId, new Vector4(current.ShadowPivot, current.ShadowContrast, _profile.ShadowToneValues.z, current.ShadowBalance));
context.CommandBuffer.Blit(context.Source, context.Destination, _material);
return RenderResult.Execute;'''),
0x0193:('Tonemapping','''_material.DisableKeyword("PRISM_FILMIC_TONEMAP");
_material.DisableKeyword("PRISM_ROMB_TONEMAP");
_material.DisableKeyword("PRISM_ACES_TONEMAP");
switch (_profile.TonemapType)
{
    case TonemapType.Filmic: _material.EnableKeyword("PRISM_FILMIC_TONEMAP"); break;
    case TonemapType.RomB: _material.EnableKeyword("PRISM_ROMB_TONEMAP"); break;
    case TonemapType.ACES: _material.EnableKeyword("PRISM_ACES_TONEMAP"); break;
}'''),
0x0197:('TonemappingProfile','return _values;'),
0x0198:('TonemappingProfile','return _secondaryToneValues;'),
0x0199:('TonemappingProfile','return _shadowToneValues;'),
0x019A:('TonemappingProfile','return new Tonemapping(context, this);'),
0x019B:('TonemappingProfile',''),
0x019C:('TonemappingSettings','return Enabled == other.Enabled && ShadowPivot.Equals(other.ShadowPivot) && ShadowContrast.Equals(other.ShadowContrast) && ShadowBalance.Equals(other.ShadowBalance);'),
0x019D:('TonemappingSettings','''value.ShadowPivot = Mathf.Clamp(value.ShadowPivot, MinShadowPivot, 1f);
value.ShadowContrast = Mathf.Max(0f, value.ShadowContrast);
value.ShadowBalance = Mathf.Clamp01(value.ShadowBalance);'''),
0x025B:('PhotographicTonemapper','''IsEnabled = profile.IsEnabled;
Exposure = profile.Exposure;
MiddleGrey = profile.MiddleGrey;
White = profile.White;
AdaptionSpeed = profile.AdaptionSpeed;
AdaptiveTextureSize = profile.AdaptiveTextureSize;
Mode = profile.Mode;
_profile = profile;
_remapCurve = new AnimationCurve(_profile.Curve.keys);
_material = new Material(profile.Shader);
_curveTex = CreateCurveTex();'''),
0x025C:('PhotographicTonemapper','''RenderStackUtils.SafeDestroy(_material);
RenderStackUtils.SafeDestroy(_curveTex);
RenderStackUtils.SafeDestroy(_adaptationRt);
_adaptationRt = null;'''),
0x025D:('PhotographicTonemapper','''switch (Mode)
{
    case Mode.SimpleReinhard: RenderSimpleReinhard(context); break;
    case Mode.UserCurve: RenderUserCurve(context); break;
    case Mode.Hable: RenderHable(context); break;
    case Mode.Photographic: RenderPhotographic(context); break;
    case Mode.OptimizedHejiDawson: RenderOptimizedHejiDawson(context); break;
    case Mode.AdaptiveReinhard: RenderAdaptiveReinhard(context); break;
    case Mode.AdaptiveReinhardAutoWhite: RenderAdaptiveReinhardAutoWhite(context); break;
    default: throw new ArgumentOutOfRangeException();
}
return RenderResult.Execute;'''),
0x025E:('PhotographicTonemapper','''Exposure = Mathf.Max(Exposure, 0.001f);
context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 6);'''),
0x025F:('PhotographicTonemapper','''float scale = UpdateCurve();
context.CommandBuffer.SetGlobalFloat(RangeScaleId, scale);
context.CommandBuffer.SetGlobalTexture(CurveId, _curveTex, RenderTextureSubElement.Default);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 4);'''),
0x0260:('PhotographicTonemapper','''Exposure = Mathf.Max(Exposure, 0.001f);
context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 5);'''),
0x0261:('PhotographicTonemapper','''Exposure = Mathf.Max(Exposure, 0.001f);
context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 8);'''),
0x0262:('PhotographicTonemapper','''Exposure = Mathf.Max(Exposure, 0.001f);
context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 7);'''),
0x0263:('PhotographicTonemapper','RenderAdaptive(context, false);'),
0x0264:('PhotographicTonemapper','RenderAdaptive(context, true);'),
0x0265:('PhotographicTonemapper','''CommandBuffer command = context.CommandBuffer;
RenderTextureFormat format = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGHalf) ? RenderTextureFormat.RGHalf : RenderTextureFormat.DefaultHDR;
bool created = EnsureAdaptationRenderTexture(format);
int size = (int)AdaptiveTextureSize;
int fullTarget = context.TargetPool.Get();
command.GetTemporaryRT(fullTarget, size, size, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
command.Blit(context.Source, fullTarget);
float logarithm = Mathf.Log(size, 2f);
int count = logarithm >= -2147483648f && logarithm < 2147483648f ? (int)logarithm : int.MinValue;
if (_downsampleTargets.Length != count)
{
    _downsampleTargets = new int[count];
}
int[] targets = _downsampleTargets;
int targetSize = size / 2;
for (int i = 0; i < count; i++)
{
    targets[i] = context.TargetPool.Get();
    command.GetTemporaryRT(targets[i], targetSize, targetSize, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
    targetSize = Mathf.Max(1, targetSize / 2);
}
command.Blit(fullTarget, targets[0], _material, 1);
for (int i = 0; i < count - 1; i++)
{
    if (autoWhite)
    {
        command.Blit(targets[i], targets[i + 1], _material, 9);
    }
    else
    {
        command.Blit(targets[i], targets[i + 1]);
    }
}
int smallest = targets[count - 1];
AdaptionSpeed = Mathf.Max(AdaptionSpeed, 0.001f);
command.SetGlobalFloat(AdaptionSpeedId, AdaptionSpeed);
command.Blit(smallest, _adaptationRt, _material, created ? 3 : 2);
MiddleGrey = Mathf.Max(MiddleGrey, 0.001f);
command.SetGlobalVector(HDRParamsId, new Vector4(MiddleGrey, MiddleGrey, MiddleGrey, White * White));
command.SetGlobalTexture(SmallTexId, _adaptationRt, RenderTextureSubElement.Default);
command.Blit(context.Source, context.Destination, _material, autoWhite ? 10 : 0);
for (int i = 0; i < count; i++)
{
    command.ReleaseTemporaryRT(targets[i]);
}
command.ReleaseTemporaryRT(fullTarget);'''),
0x0266:('PhotographicTonemapper','''if (_adaptationRt)
{
    return false;
}
RenderTexture texture = new RenderTexture(1, 1, 0, format)
{
    name = "Tonemapping Adaptation RT",
    filterMode = FilterMode.Bilinear,
    wrapMode = TextureWrapMode.Clamp,
    hideFlags = HideFlags.DontSave,
};
_adaptationRt = texture;
_adaptationRt.Create();
return true;'''),
0x0267:('PhotographicTonemapper','''if (_remapCurve.length < 1)
{
    _remapCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(2f, 1f));
}
float horizon = 1f;
if (_remapCurve.length > 0)
{
    AnimationCurve curve = _remapCurve;
    horizon = curve[curve.length - 1].time;
}
for (float position = 0f; position <= 1f; position += 1f / 255f)
{
    float value = _remapCurve.Evaluate(position * horizon);
    _curveTex.SetPixel(Mathf.FloorToInt(position * 255f), 0, new Color(value, value, value, 1f));
}
_curveTex.Apply(true, false);
return 1f / horizon;'''),
0x0268:('PhotographicTonemapper','''if (Mode != Mode.UserCurve)
{
    return null;
}
return new Texture2D(256, 1, TextureFormat.ARGB32, 1, true)
{
    name = "Tonemapping Curve",
    filterMode = FilterMode.Bilinear,
    wrapMode = TextureWrapMode.Clamp,
    hideFlags = HideFlags.DontSave,
};'''),
0x0272:('PhotographicTonemapperProfile','return new PhotographicTonemapper(this);'),
0x0273:('PhotographicTonemapperProfile',''),
}


def apply():
    if len(BODIES)+len(INITIALIZERS)!=42:raise ValueError('Native tone promotion inventory differs')
    for name,relative in SOURCES.items():
        path=ROOT/'src/RenderStack'/relative;text=path.read_text()
        for low,(owner,body)in BODIES.items():
            if owner!=name:continue
            _,start,end=member_body(text,0x06000000|low)
            content=f'// Reimplemented token=0x{0x06000000|low:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.\n'+body
            text=text[:start]+'{\n'+content.rstrip()+'\n}'+text[end:]
        for low,(owner,fields,rva)in INITIALIZERS.items():
            if owner!=name:continue
            token=0x06000000|low
            match=re.search(r'\[Token\(Token = "0x'+format(token,'X')+r'"\)\]',text)
            marker=f'// Original initializer token=0x{token:08X} nativeRVA={rva}; field initializers preserve BeforeFieldInit.'
            if match:
                _,_,end=member_body(text,token);text=text[:match.start()]+marker+'\n'+text[end:]
            elif text.count(marker)!=1:raise ValueError('Exact implicit initializer provenance absent')
            for field,expression in fields.items():
                pattern=r'(private static readonly int '+re.escape(field)+r')(?: = [^;]+)?;'
                if len(re.findall(pattern,text))!=1:raise ValueError('Exact original shader field absent')
                text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        for field,expression in FIELD_INITIALIZERS.get(name,{}).items():
            pattern=r'((?:private|public) (?:float|Vector3|Vector4|int\[\]) '+re.escape(field)+r')(?: = [^;]+)?;'
            if len(re.findall(pattern,text))!=1:raise ValueError('Exact original instance initializer field absent')
            text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        if name in {'Tonemapping','PhotographicTonemapper'}and 'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
        if name=='PhotographicTonemapper'and 'using UnityEngine.Rendering;'not in text:text=text.replace('using UnityEngine;','using UnityEngine;\nusing UnityEngine.Rendering;')
        if name=='TonemappingSettings'and 'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=text[text.index('using '):]
        text='// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n'+text
        path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')


if __name__=='__main__':apply()

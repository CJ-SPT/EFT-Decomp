"""Install only original native-backed classic/Fast Bloom bodies; retain prior leaves."""
from pathlib import Path
import re
import subprocess
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-bloom-pair-native.json'
PROOF='evidence/renderstack-bloom-pair-recovery.json'
SOURCES={name:'RenderStackStructure/ImageEffects/'+folder+'/'+name+'.cs'for folder,names in {
    'FastBloomStructure':['FastBloom','FastBloomProfile'],
    'BloomStructure':['Bloom','BloomProfile','BloomSettings'],
}.items()for name in names}
ENUMS=['RenderStackStructure/ImageEffects/BloomStructure/'+name+'.cs'for name in ['BloomScreenBlendMode','HDRBloomMode']]
INITIALIZERS={
    0x03D3:('FastBloom',{'ParameterId':'Shader.PropertyToID("_Parameter")','BloomId':'Shader.PropertyToID("_Bloom")'},'0x4A24600'),
    0x0546:('Bloom',{'OffsetsId':'Shader.PropertyToID("offsets")','IntensityId':'Shader.PropertyToID("_Intensity")','ColorBufferId':'Shader.PropertyToID("_ColorBuffer")','ThresholdId':'Shader.PropertyToID("threshold")','UseSrcAlphaAsMaskId':'Shader.PropertyToID("useSrcAlphaAsMask")'},'0x4AA9EE0'),
}
FIELD_INITIALIZERS={
    'FastBloomProfile':{'_threshold':'0.25f','_intensity':'0.75f','_blurSize':'1f','_blurIterations':'1'},
    'BloomProfile':{'_screenBlendMode':'BloomScreenBlendMode.Add','_hdr':'HDRBloomMode.Off','_sepBlurSpread':'1.5f','_useSrcAlphaAsMask':'0.5f','_bloomIntensity':'1f','_bloomThreshold':'0.5f','_bloomBlurIterations':'2'},
}
BODIES={
0x03D0:('FastBloom','''IsEnabled = profile.IsEnabled;
_profile = profile;
_material = new Material(_profile.Shader);
Intensity = profile.Intensity;
Threshold = profile.Threshold;
BlurSize = profile.BlurSize;
BlurIterations = profile.BlurIterations;'''),
0x03D1:('FastBloom','RenderStackUtils.SafeDestroy(_material);'),
0x03D2:('FastBloom','''if (!IsEnabled)
{
    return RenderResult.Skip;
}
bool lowResolution = _profile.GetResolution == FastBloomProfile.Resolution.Low;
int divisor = lowResolution ? 4 : 2;
float widthModifier = lowResolution ? 0.5f : 1f;
float threshold = Threshold;
float blurSize = widthModifier * BlurSize;
float intensity = Intensity;
context.CommandBuffer.SetGlobalVector(ParameterId, new Vector4(blurSize, 0f, threshold, intensity));
context.Source.filterMode = FilterMode.Bilinear;
int width = context.Source.width / divisor;
int height = context.Source.height / divisor;
int current = context.TargetPool.Get();
context.CommandBuffer.GetTemporaryRT(current, width, height, 0, FilterMode.Bilinear);
context.CommandBuffer.Blit(context.Source, current, _material, 1);
FastBloomProfile.BlurType blurType = _profile.Blur;
for (int i = 0; i < BlurIterations; i++)
{
    threshold = Threshold;
    blurSize = widthModifier * BlurSize + i;
    CommandBuffer commandBuffer = context.CommandBuffer;
    intensity = Intensity;
    commandBuffer.SetGlobalVector(ParameterId, new Vector4(blurSize, 0f, threshold, intensity));
    int second = context.TargetPool.Get();
    context.CommandBuffer.GetTemporaryRT(second, width, height, 0, FilterMode.Bilinear);
    context.CommandBuffer.Blit((RenderTargetIdentifier)current, second, _material, blurType == FastBloomProfile.BlurType.Standard ? 2 : 4);
    context.CommandBuffer.ReleaseTemporaryRT(current);
    current = context.TargetPool.Get();
    context.CommandBuffer.GetTemporaryRT(current, width, height, 0, FilterMode.Bilinear);
    context.CommandBuffer.Blit((RenderTargetIdentifier)second, current, _material, blurType == FastBloomProfile.BlurType.Standard ? 3 : 5);
    context.CommandBuffer.ReleaseTemporaryRT(second);
}
context.CommandBuffer.SetGlobalTexture(BloomId, current);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 0);
context.CommandBuffer.ReleaseTemporaryRT(current);
return RenderResult.Execute;'''),
0x03DB:('FastBloomProfile','return new FastBloom(this);'),
0x03DC:('FastBloomProfile',''),
0x0540:('Bloom','return _value.Current.Enabled;'),
0x0541:('Bloom','''BloomSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0542:('Bloom','''if (profile.Hdr != HDRBloomMode.On && profile.Hdr != HDRBloomMode.Off)
{
    throw new InvalidOperationException("Bloom HDR mode is invalid");
}
_profile = profile;
BloomSettings initial = new BloomSettings
{
    Enabled = profile.IsEnabled,
    Intensity = profile.BloomIntensity,
    Threshold = profile.BloomThreshold,
    Spread = profile.SepBlurSpread,
    ThresholdMax = profile.Hdr == HDRBloomMode.On ? float.MaxValue : 0.999f,
};
_value = new VolumeValue<BloomSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<BloomSettings>.Normalizer(BloomSettings.Normalize));
_separableBlurMaterial = new Material(profile.SeparableBlurShader);
_screenBlend = new Material(profile.ScreenBlendShader);
_brightPassFilterMaterial = new Material(profile.BrightPassFilterShader);'''),
0x0543:('Bloom','''_value.Dispose();
RenderStackUtils.SafeDestroy(_separableBlurMaterial);
RenderStackUtils.SafeDestroy(_screenBlend);
RenderStackUtils.SafeDestroy(_brightPassFilterMaterial);'''),
0x0544:('Bloom','''CommandBuffer commandBuffer = context.CommandBuffer;
BloomSettings settings = _value.Current;
HDRBloomMode hdr = _profile.Hdr;
BloomScreenBlendMode blendMode = hdr == HDRBloomMode.On ? BloomScreenBlendMode.Add : _profile.ScreenBlendMode;
int width = context.Source.width;
int height = context.Source.height;
RenderTextureFormat format = hdr == HDRBloomMode.On ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
int original = context.TargetPool.Get();
int half = context.TargetPool.Get();
int quarter = context.TargetPool.Get();
int bright = context.TargetPool.Get();
int temporary = context.TargetPool.Get();
float aspect = (float)width / height;
commandBuffer.GetTemporaryRT(original, context.Source.descriptor, FilterMode.Point);
commandBuffer.GetTemporaryRT(half, width / 2, height / 2, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
commandBuffer.GetTemporaryRT(quarter, width / 4, height / 4, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
commandBuffer.GetTemporaryRT(bright, width / 4, height / 4, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
commandBuffer.GetTemporaryRT(temporary, width / 4, height / 4, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
commandBuffer.Blit(context.Source, original);
commandBuffer.Blit((RenderTargetIdentifier)original, half, _screenBlend, 2);
commandBuffer.Blit((RenderTargetIdentifier)half, quarter, _screenBlend, 2);
BrightFilter(settings.Threshold, hdr == HDRBloomMode.On, quarter, bright, commandBuffer);
for (int i = 0; i < _profile.BloomBlurIterations; i++)
{
    int source = i == 0 ? bright : quarter;
    float spread = (1f + i * 0.5f) * settings.Spread;
    commandBuffer.SetGlobalVector(OffsetsId, new Vector4(0f, spread * (1f / 512f), 0f, 0f));
    commandBuffer.Blit((RenderTargetIdentifier)source, temporary, _separableBlurMaterial);
    commandBuffer.SetGlobalVector(OffsetsId, new Vector4(spread / aspect * (1f / 512f), 0f, 0f, 0f));
    commandBuffer.Blit((RenderTargetIdentifier)temporary, quarter, _separableBlurMaterial);
}
_screenBlend.SetFloat(IntensityId, settings.Intensity);
commandBuffer.SetGlobalTexture(ColorBufferId, original);
commandBuffer.Blit((RenderTargetIdentifier)quarter, context.Destination, _screenBlend, (int)blendMode);
commandBuffer.ReleaseTemporaryRT(original);
commandBuffer.ReleaseTemporaryRT(half);
commandBuffer.ReleaseTemporaryRT(quarter);
commandBuffer.ReleaseTemporaryRT(bright);
commandBuffer.ReleaseTemporaryRT(temporary);
return RenderResult.Execute;'''),
0x0545:('Bloom','''float scale = useHdr ? 1f : 1f / (1f - threshold);
_brightPassFilterMaterial.SetVector(ThresholdId, new Vector4(threshold, scale, 0f, 0f));
_brightPassFilterMaterial.SetFloat(UseSrcAlphaAsMaskId, _profile.UseSrcAlphaAsMask);
commandBuffer.Blit(from, to, _brightPassFilterMaterial);'''),
0x0551:('BloomProfile','return new Bloom(context, this);'),
0x0552:('BloomProfile',''),
0x0553:('BloomSettings','''return Enabled == other.Enabled
    && Intensity.Equals(other.Intensity)
    && Threshold.Equals(other.Threshold)
    && Spread.Equals(other.Spread)
    && ThresholdMax.Equals(other.ThresholdMax);'''),
0x0554:('BloomSettings','''value.Intensity = Mathf.Max(0f, value.Intensity);
value.Threshold = Mathf.Clamp(value.Threshold, 0f, value.ThresholdMax);
value.Spread = Mathf.Max(0f, value.Spread);'''),
}


def apply():
    for name,relative in SOURCES.items():
        path=ROOT/'src/RenderStack'/relative;text=path.read_text()
        for low,(owner,body)in BODIES.items():
            if owner!=name:continue
            _,start,end=member_body(text,0x06000000|low)
            content=f'// Reimplemented token=0x{0x06000000|low:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.\n'+body
            text=text[:start]+'{\n'+content.rstrip()+'\n}'+text[end:]
        for low,(owner,fields,rva)in INITIALIZERS.items():
            if owner!=name:continue
            token=0x06000000|low;match=re.search(r'\[Token\(Token = "0x'+format(token,'X')+r'"\)\]',text)
            marker=f'// Original initializer token=0x{token:08X} nativeRVA={rva}; field initializers preserve BeforeFieldInit.'
            if match:
                _,_,end=member_body(text,token);text=text[:match.start()]+marker+'\n'+text[end:]
            elif text.count(marker)!=1:raise ValueError('Exact implicit initializer provenance absent')
            for field,expression in fields.items():
                pattern=r'(private static readonly int '+re.escape(field)+r')(?: = [^;]+)?;'
                if len(re.findall(pattern,text))!=1:raise ValueError('Original shader field declaration changed')
                text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        for field,expression in FIELD_INITIALIZERS.get(name,{}).items():
            pattern=r'((?:private|public) (?:readonly )?(?:[\w<>\[\]]+) '+re.escape(field)+r')(?: = [^;]+)?;'
            if len(re.findall(pattern,text))!=1:raise ValueError('Original initializer field changed '+field)
            text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        if name in {'FastBloom','Bloom'}and'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
        if name=='FastBloom'and'using UnityEngine.Rendering;'not in text:text=text.replace('using UnityEngine;','using UnityEngine;\nusing UnityEngine.Rendering;')
        if name=='BloomSettings'and'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=text[text.index('using '):]
        text='// NATIVE-BACKED GAME SOURCE. Classic and Fast Bloom; original reviewed leaves retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n'+text
        path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    subprocess.run(['dotnet','tool','run','csharpier','format']+[str(ROOT/'src/RenderStack'/relative)for relative in SOURCES.values()],cwd=ROOT,check=True)


if __name__=='__main__':apply()

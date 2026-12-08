"""Install only original native-backed blur-chain bodies; prior leaves stay unchanged."""
from pathlib import Path
import re
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-blur-chain-native.json'
PROOF='evidence/renderstack-blur-chain-recovery.json'
SOURCES={name:'RenderStackStructure/ImageEffects/'+folder+'/'+name+'.cs' for folder,names in {
'FastBlurStructure':['FastBlur','FastBlurProfile'],
'KawaseBlurStructure':['KawaseBlur','KawaseBlurProfile'],
'InventoryBlurStructure':['InventoryBlur','InventoryBlurProfile'],
'MotionBlurStructure':['MotionBlur','MotionBlurProfile','MotionBlurSettings'],
}.items()for name in names}
ENUMS=['RenderStackStructure/ImageEffects/FastBlurStructure/Dimensions.cs']
INITIALIZERS={
0x02AD:('MotionBlur',{'MainTexId':'Shader.PropertyToID("_MainTex")','AccumOrigId':'Shader.PropertyToID("_AccumOrig")'},'0x4A178E0'),
0x02C2:('KawaseBlur',{'StepId':'Shader.PropertyToID("_KawaseStep")','BlurredTexId':'Shader.PropertyToID("_KawaseBlurredTex")','IntensityId':'Shader.PropertyToID("_KawaseIntensity")'},'0x4A185E0'),
0x02D3:('InventoryBlur',{'BlurTexId':'Shader.PropertyToID("_BlurTex")','ValueId':'Shader.PropertyToID("_Value")'},'0x4A19480'),
0x03BA:('FastBlur',{'BlurTexId':'Shader.PropertyToID("_BlurTex")','UpsampleTexId':'Shader.PropertyToID("_FastBlur_UpsampleTex")','DownsampleTexId':'Shader.PropertyToID("_FastBlur_DownsampleTex")','ValueId':'Shader.PropertyToID("_Value")'},'0x4A234A0'),
}
FIELD_INITIALIZERS={
'FastBlur':{'_currentTime':'1f','_timer':'1f'},
'FastBlurProfile':{'_upsampleTexDimension':'Dimensions._512','_downsampleTexDimension':'Dimensions._256','_blurCount':'4','_hitTime':'0.5f','_deathTime':'1.5f'},
'KawaseBlurProfile':{'_intensity':'1f','_radius':'1f','_iterations':'4','_downsample':'2'},
'InventoryBlurProfile':{'_upsampleTexDimension':'Dimensions._512','_downsampleTexDimension':'Dimensions._256','_blurCount':'4'},
'MotionBlurProfile':{'_blurAmount':'0.8f'},
}
BODIES={
0x03B2:('FastBlur','''IsEnabled = profile.IsEnabled;
_profile = profile;
_currentCurve = _profile.HitCurve;
_value = _profile.Value;
_material = _profile.Material;'''),
0x03B3:('FastBlur',''),
0x03B4:('FastBlur','''if (!_isDead)
{
    _timer = 0f;
    _currentTime = _profile.HitTime;
    _currentCurve = _profile.HitCurve;
    _power = power;
    IsEnabled = true;
}'''),
0x03B5:('FastBlur','''if (!_isDead)
{
    _timer = 0f;
    _currentTime = _profile.DeathTime;
    _currentCurve = _profile.DeathCurve;
    _isDead = true;
    IsEnabled = true;
}'''),
0x03B6:('FastBlur','''_timer = 1f;
_value = 0f;
_isDead = false;
IsEnabled = false;
_currentCurve = _profile.HitCurve;'''),
0x03B7:('FastBlur','''UpdateTimer();
return RenderInternal(context);'''),
0x03B8:('FastBlur','''if (Mathf.Epsilon > Mathf.Abs(_value))
{
    return RenderResult.Skip;
}
int upsampleSize = (int)_profile.UpsampleTexDimension;
int downsampleSize = (int)_profile.DownsampleTexDimension;
context.CommandBuffer.GetTemporaryRT(UpsampleTexId, upsampleSize, upsampleSize, 0, FilterMode.Bilinear);
context.CommandBuffer.GetTemporaryRT(DownsampleTexId, downsampleSize, downsampleSize, 0, FilterMode.Bilinear);
context.CommandBuffer.Blit(context.Source, UpsampleTexId);
for (int i = 0; i < _profile.BlurCount; i++)
{
    context.CommandBuffer.Blit(UpsampleTexId, DownsampleTexId);
    context.CommandBuffer.Blit(DownsampleTexId, UpsampleTexId);
}
context.CommandBuffer.SetGlobalTexture(BlurTexId, UpsampleTexId);
context.CommandBuffer.SetGlobalFloat(ValueId, _value);
context.CommandBuffer.Blit(context.Source, context.Destination, _material);
context.CommandBuffer.ReleaseTemporaryRT(UpsampleTexId);
context.CommandBuffer.ReleaseTemporaryRT(DownsampleTexId);
return RenderResult.Execute;'''),
0x03B9:('FastBlur','''_timer += Time.deltaTime;
float progress = Mathf.Clamp01(_timer / _currentTime);
_value = Mathf.Clamp01(_currentCurve.Evaluate(progress) * _power);
if (progress >= 1f)
{
    IsEnabled = false;
}'''),
0x03C4:('FastBlurProfile','return new FastBlur(this);'),
0x03C5:('FastBlurProfile',''),
0x02B7:('KawaseBlur','_intensity = Mathf.Clamp01(value);'),
0x02B9:('KawaseBlur','_radius = Mathf.Clamp(value, 0f, 4f);'),
0x02BB:('KawaseBlur','_iterations = Mathf.Clamp(value, 1, 8);'),
0x02BD:('KawaseBlur','_downsample = Mathf.Clamp(value, 1, 4);'),
0x02BE:('KawaseBlur','''IsEnabled = profile.IsEnabled;
Intensity = profile.Intensity;
Radius = profile.Radius;
Iterations = profile.Iterations;
Downsample = profile.Downsample;
_material = new Material(profile.Shader);'''),
0x02BF:('KawaseBlur','''if (!IsEnabled || !_material || _intensity <= 0f || _radius <= 0f)
{
    return RenderResult.Skip;
}
RenderTextureDescriptor descriptor = context.GetActiveTargetDescriptor();
int width = Mathf.Max(1, descriptor.width / _downsample);
int height = Mathf.Max(1, descriptor.height / _downsample);
descriptor.width = width;
descriptor.height = height;
descriptor.depthBufferBits = 0;
CommandBuffer cmd = context.CommandBuffer;
int first = context.TargetPool.Get();
cmd.GetTemporaryRT(first, descriptor, FilterMode.Bilinear);
SetStep(cmd, 0, width, height);
cmd.Blit(context.Source, first, _material, 0);
int initialIterations = _iterations;
int current = first;
int second = 0;
if (initialIterations > 1)
{
    second = context.TargetPool.Get();
    cmd.GetTemporaryRT(second, descriptor, FilterMode.Bilinear);
    int other = second;
    for (int i = 1; i < _iterations; i++)
    {
        SetStep(cmd, i, width, height);
        cmd.Blit(current, other, _material, 0);
        int previous = current;
        current = other;
        other = previous;
    }
}
cmd.SetGlobalTexture(BlurredTexId, current);
cmd.SetGlobalFloat(IntensityId, _intensity);
cmd.Blit(context.Source, context.Destination, _material, 1);
cmd.ReleaseTemporaryRT(first);
if (initialIterations > 1)
{
    cmd.ReleaseTemporaryRT(second);
}
return RenderResult.Execute;'''),
0x02C0:('KawaseBlur','''float step = (iteration + 0.5f) * _radius;
cmd.SetGlobalVector(StepId, new Vector4(step / width, step / height, 0f, 0f));'''),
0x02C1:('KawaseBlur','RenderStackUtils.SafeDestroy(_material);'),
0x02C8:('KawaseBlurProfile','return new KawaseBlur(this);'),
0x02C9:('KawaseBlurProfile',''),
0x02CC:('InventoryBlur','''IsEnabled = profile.IsEnabled;
_profile = profile;
_value = 0f;
_enabling = false;'''),
0x02CD:('InventoryBlur',''),
0x02CE:('InventoryBlur','''_time = time;
_enabling = true;
IsEnabled = true;'''),
0x02CF:('InventoryBlur','_enabling = false;'),
0x02D0:('InventoryBlur','''UpdateTimer();
return RenderInternal(context);'''),
0x02D1:('InventoryBlur','''float delta = _time > 0f ? Time.deltaTime / _time : 1f;
if (_enabling)
{
    _value = Mathf.Clamp01(_value + delta);
}
else
{
    _value = Mathf.Clamp01(_value - delta);
    if (Mathf.Epsilon > _value)
    {
        _value = 0f;
        IsEnabled = false;
    }
}'''),
0x02D2:('InventoryBlur','''if (Mathf.Epsilon > _value)
{
    return RenderResult.Skip;
}
int upsample = context.TargetPool.Get();
int downsample = context.TargetPool.Get();
int upsampleSize = (int)_profile.UpsampleTexDimension;
context.CommandBuffer.GetTemporaryRT(upsample, upsampleSize, upsampleSize, 0, FilterMode.Bilinear);
int downsampleSize = (int)_profile.DownsampleTexDimension;
context.CommandBuffer.GetTemporaryRT(downsample, downsampleSize, downsampleSize, 0, FilterMode.Bilinear);
context.CommandBuffer.Blit(context.Source, upsample);
for (int i = 0; i < _profile.BlurCount; i++)
{
    context.CommandBuffer.Blit(upsample, downsample);
    context.CommandBuffer.Blit(downsample, upsample);
}
context.CommandBuffer.SetGlobalTexture(BlurTexId, upsample);
_profile.Material.SetFloat(ValueId, _value);
context.CommandBuffer.Blit(context.Source, context.Destination, _profile.Material);
context.CommandBuffer.ReleaseTemporaryRT(upsample);
context.CommandBuffer.ReleaseTemporaryRT(downsample);
return RenderResult.Execute;'''),
0x02D8:('InventoryBlurProfile','return new InventoryBlur(this);'),
0x02D9:('InventoryBlurProfile',''),
0x02A6:('MotionBlur','return _value.Current.Enabled;'),
0x02A7:('MotionBlur','''MotionBlurSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x02A8:('MotionBlur','''MotionBlurSettings initial = default;
initial.Enabled = profile.IsEnabled;
initial.Amount = profile.BlurAmount;
_value = new VolumeValue<MotionBlurSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<MotionBlurSettings>.Normalizer(MotionBlurSettings.Normalize));
_appliedEnabled = IsEnabled;
_value.CurrentChanged += OnCurrentChanged;
_material = new Material(profile.Shader);'''),
0x02A9:('MotionBlur','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);
RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);'''),
0x02AA:('MotionBlur','''RecreateAccumTex(context);
_material.SetTexture(MainTexId, _accumTexture);
_material.SetFloat(AccumOrigId, 1f - _value.Current.Amount);
context.CommandBuffer.Blit(context.Source, _accumTexture, _material);
context.CommandBuffer.Blit(_accumTexture, context.Destination);
return RenderResult.Execute;'''),
0x02AB:('MotionBlur','''bool enabled = IsEnabled;
if (enabled && !_appliedEnabled)
{
    RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);
}
_appliedEnabled = enabled;'''),
0x02AC:('MotionBlur','''if (!_accumTexture || _accumTexture.width != context.Source.width || _accumTexture.height != context.Source.height)
{
    RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);
    _accumTexture = new RenderTexture(context.Source.width, context.Source.height, 0, RenderTextureFormat.Default);
    _accumTexture.name = "MotionBlur RT";
    _accumTexture.hideFlags = HideFlags.HideAndDontSave;
    context.CommandBuffer.Blit(context.Source, _accumTexture);
}'''),
0x02B0:('MotionBlurProfile','return new MotionBlur(context, this);'),
0x02B1:('MotionBlurProfile',''),
0x02B2:('MotionBlurSettings','return Enabled == other.Enabled && Amount.Equals(other.Amount);'),
0x02B3:('MotionBlurSettings','value.Amount = Mathf.Clamp(value.Amount, 0f, MaxAmount);'),
}


def apply():
    if len(BODIES)+len(INITIALIZERS)!=44:raise ValueError('Native blur promotion inventory differs')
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
            pattern=r'((?:private|public) (?:float|int|Dimensions) '+re.escape(field)+r')(?: = [^;]+)?;'
            if len(re.findall(pattern,text))!=1:raise ValueError('Exact original instance initializer field absent')
            text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        if name in {'MotionBlur','KawaseBlur'}and 'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
        if name=='MotionBlur'and 'using UnityEngine.Rendering;'not in text:text=text.replace('using UnityEngine;','using UnityEngine;\nusing UnityEngine.Rendering;')
        if name in {'MotionBlurSettings','InventoryBlur'}and 'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=text[text.index('using '):]
        text='// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n'+text
        path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')

    for relative in ENUMS:
        path=ROOT/'src/RenderStack'/relative;text=path.read_text();text=text[text.index('using '):];path.write_text('// NATIVE-BACKED GAME DECLARATION. Original blur dimensions and values retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n\n'+text.rstrip()+'\n',encoding='utf-8',newline='\n')


if __name__=='__main__':apply()

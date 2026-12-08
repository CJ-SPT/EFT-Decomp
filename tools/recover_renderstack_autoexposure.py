"""Install native-backed autoexposure bodies only; retain prior leaf bodies."""
from pathlib import Path
import re
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-autoexposure-native.json'
PROOF='evidence/renderstack-autoexposure-recovery.json'
SOURCES={name:'RenderStackStructure/ImageEffects/AutoexposureStructure/'+name+'.cs'for name in ['Autoexposure','AutoexposureProfile','AutoexposureSettings']}
ENUMS=[]
INITIALIZERS={0x05CD:('Autoexposure',{'BrightnessTextureId':'Shader.PropertyToID("_BrightnessTexture")','ExposureLowerLimitId':'Shader.PropertyToID("_ExposureLowerLimit")','ExposureUpperLimitId':'Shader.PropertyToID("_ExposureUpperLimit")','ExposureMiddleGreyId':'Shader.PropertyToID("_ExposureMiddleGrey")','ExposureSpeedId':'Shader.PropertyToID("_ExposureSpeed")','TempTex1':'Shader.PropertyToID("_ExposureTmp1")','TempTex2':'Shader.PropertyToID("_ExposureTmp2")'},'0x4AB0D10')}
FIELD_INITIALIZERS={'Autoexposure':{'_firstRun':'true'},'AutoexposureProfile':{'_exposureSpeed':'0.18f','_exposureMiddleGrey':'0.12f','_exposureLowerLimit':'-6f','_exposureUpperLimit':'6f'}}
BODIES={
0x05C5:('Autoexposure','return _value.Current.Enabled;'),
0x05C6:('Autoexposure','''AutoexposureSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x05C7:('Autoexposure','''AutoexposureSettings initial = new AutoexposureSettings
{
    Enabled = profile.IsEnabled,
    TargetGrey = profile.ExposureMiddleGrey,
    Range = new Vector2(profile.ExposureLowerLimit, profile.ExposureUpperLimit),
    Speed = profile.ExposureSpeed,
};
_value = new VolumeValue<AutoexposureSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<AutoexposureSettings>.Normalizer(AutoexposureSettings.Normalize));
_appliedEnabled = IsEnabled;
_value.CurrentChanged += OnCurrentChanged;
_composeMaterial = new Material(profile.ComposeShader);
_pyramidMaterial = new Material(profile.ExposurePyramid);
_adaptationTex = new RenderTexture(TargetSize, TargetSize, 0, RenderTextureFormat.ARGB32)
{
    name = "Current Adaptation Tex",
    filterMode = FilterMode.Bilinear,
    autoGenerateMips = false,
};'''),
0x05C8:('Autoexposure','''_value.Dispose();
RenderStackUtils.SafeDestroy(_adaptationTex);
RenderStackUtils.SafeDestroy(_composeMaterial);
RenderStackUtils.SafeDestroy(_pyramidMaterial);'''),
0x05C9:('Autoexposure','''UpdateShaderValues();
int sourceTex = context.TargetPool.Get();
RenderTextureDescriptor descriptor = context.Source.descriptor;
context.CommandBuffer.GetTemporaryRT(sourceTex, descriptor);
context.CommandBuffer.Blit(context.Source, sourceTex);
RenderPyramid(context.CommandBuffer, sourceTex, context.Source.width / ReduceRatio);
context.CommandBuffer.Blit(sourceTex, new RenderTargetIdentifier(context.Destination), _composeMaterial);
context.CommandBuffer.ReleaseTemporaryRT(sourceTex);
_firstRun = false;
return RenderResult.Execute;'''),
0x05CA:('Autoexposure','''bool enabled = IsEnabled;
if (enabled && !_appliedEnabled)
{
    _firstRun = true;
}
_appliedEnabled = enabled;'''),
0x05CB:('Autoexposure','''int size = screenWidth / ReduceRatio;
RenderTextureDescriptor descriptor = new RenderTextureDescriptor(size, size, RenderTextureFormat.ARGBHalf, 0);
int current = TempTex1;
int next = TempTex2;
commandBuffer.BeginSample(PyramidSampleName);
commandBuffer.GetTemporaryRT(TempTex1, descriptor, FilterMode.Bilinear);
commandBuffer.Blit(sourceTex, current, _pyramidMaterial, 0);
while (size > TargetSize)
{
    size = Mathf.Max(TargetSize, size / ReduceRatio);
    commandBuffer.GetTemporaryRT(next, new RenderTextureDescriptor(size, size, RenderTextureFormat.ARGBHalf, 0), FilterMode.Bilinear);
    commandBuffer.Blit(current, next, _pyramidMaterial, 1);
    commandBuffer.ReleaseTemporaryRT(current);
    current = current == TempTex1 ? TempTex2 : TempTex1;
    next = next == TempTex1 ? TempTex2 : TempTex1;
}
if (_firstRun)
{
    commandBuffer.Blit(current, new RenderTargetIdentifier(_adaptationTex));
}
else
{
    commandBuffer.Blit(current, new RenderTargetIdentifier(_adaptationTex), _pyramidMaterial, 2);
}
commandBuffer.ReleaseTemporaryRT(current);
commandBuffer.EndSample(PyramidSampleName);'''),
0x05CC:('Autoexposure','''AutoexposureSettings current = _value.Current;
_composeMaterial.SetTexture(BrightnessTextureId, _adaptationTex);
_composeMaterial.SetFloat(ExposureLowerLimitId, current.Range.x);
_composeMaterial.SetFloat(ExposureUpperLimitId, current.Range.y);
_composeMaterial.SetFloat(ExposureMiddleGreyId, current.TargetGrey);
_pyramidMaterial.SetTexture(BrightnessTextureId, _adaptationTex);
_pyramidMaterial.SetFloat(ExposureSpeedId, current.Speed);
_pyramidMaterial.SetFloat(ExposureLowerLimitId, current.Range.x);
_pyramidMaterial.SetFloat(ExposureUpperLimitId, current.Range.y);
_pyramidMaterial.SetFloat(ExposureMiddleGreyId, current.TargetGrey);'''),
0x05D4:('AutoexposureProfile','return new Autoexposure(context, this);'),
0x05D5:('AutoexposureProfile',''),
0x05D6:('AutoexposureSettings','return Enabled == other.Enabled && TargetGrey.Equals(other.TargetGrey) && Range.Equals(other.Range) && Speed.Equals(other.Speed);'),
0x05D7:('AutoexposureSettings','''value.TargetGrey = Mathf.Clamp(value.TargetGrey, MinTargetGrey, 1f);
if (value.Range.x > value.Range.y)
{
    float mean = value.Range.y * 0.5f + value.Range.x * 0.5f;
    value.Range.x = mean;
    value.Range.y = mean;
}
value.Speed = Mathf.Max(0f, value.Speed);'''),
}


def apply():
    if len(BODIES)+len(INITIALIZERS)!=13:raise ValueError('Native autoexposure promotion inventory differs')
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
            pattern=r'((?:private|public) (?:float|int|bool) '+re.escape(field)+r')(?: = [^;]+)?;'
            if len(re.findall(pattern,text))!=1:raise ValueError('Exact original instance initializer field absent')
            text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        if name=='Autoexposure'and 'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
        if name=='Autoexposure'and 'using UnityEngine.Rendering;'not in text:text=text.replace('using UnityEngine;','using UnityEngine;\nusing UnityEngine.Rendering;')
        if name=='AutoexposureSettings'and 'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=text[text.index('using '):]
        text='// NATIVE-BACKED GAME SOURCE. Autoexposure behavior; original reviewed leaves retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n'+text
        path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')



if __name__=='__main__':apply()

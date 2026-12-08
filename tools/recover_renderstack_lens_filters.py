"""Install only native-backed vignette, sharpen and chromatic-filter bodies."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-lens-filters-native.json'
PROOF='evidence/renderstack-lens-filters-recovery.json'
SOURCES={name:'RenderStackStructure/ImageEffects/'+folder+'/'+name+'.cs'for folder,names in [
    ('VignetteStructure',['Vignette','VignetteProfile','VignetteSettings']),
    ('SharpenStructure',['Sharpen','SharpenProfile','SharpenSettings']),
    ('FastVignetteStructure',['FastVignette','FastVignetteProfile']),
    ('ChromaticAberrationStructure',['ChromaticAberration','ChromaticAberrationMain','ChromaticAberrationProfile','ChromaticAberrationSettings','ChromaticAberrationMainProfile','ChromaticAberrationMainSettings'])]for name in names}
INITIALIZERS={
    0x00FB:('Vignette',{'StartId':'_VignetteStart','EndId':'_VignetteEnd','IntensityId':'_VignetteIntensity','ColorId':'_VignetteColor'}),
    0x01D4:('Sharpen',{'PxId':'_PX','PyId':'_PY','StrengthId':'_Strength','ClampId':'_Clamp'}),
    0x03A7:('FastVignette',{'DataId':'_Data'}),
    0x051D:('ChromaticAberration',{'ShiftId':'_Shift'}),
    0x052D:('ChromaticAberrationMain',{'ShiftId':'_Shift','WidthId':'_Width'}),
}
FIELD_INITIALIZERS={
    'SharpenProfile':{'_strength':'0.6f','_clamp':'0.05f'},
    'FastVignetteProfile':{'_flicker':'AnimationCurve.EaseInOut(0f, 0f, 1f, 1f)','_center':'new Vector2(0.5f, 0.5f)','_sharpness':'10f','_darkness':'30f'},
    'ChromaticAberrationProfile':{'_shift':'0.01f','_aniso':'3'},
    'ChromaticAberrationMainProfile':{'_shift':'0.01f','_width':'0.01f','_aniso':'3'},
}
BODIES={
0x00F6:('Vignette','return _value.Current.Enabled;'),
0x00F7:('Vignette','''VignetteSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x00F8:('Vignette','''VignetteSettings initial = new VignetteSettings(profile.IsEnabled, profile.Strength, profile.Start, profile.End, profile.Color);
_value = new VolumeValue<VignetteSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<VignetteSettings>.Normalizer(VignetteSettings.Normalize));
_material = new Material(profile.Shader);'''),
0x00F9:('Vignette','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x00FA:('Vignette','''VignetteSettings current = _value.Current;
_material.SetFloat(StartId, current.OuterRadius);
_material.SetFloat(EndId, current.InnerRadius);
_material.SetFloat(IntensityId, current.Intensity);
_material.SetColor(ColorId, current.Color);
context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
return RenderResult.Execute;'''),
0x0100:('VignetteProfile','return _color;'),
0x0101:('VignetteProfile','return new Vignette(context, this);'),
0x0102:('VignetteProfile',''),
0x0103:('VignetteSettings','return Enabled == other.Enabled && Intensity.Equals(other.Intensity) && InnerRadius.Equals(other.InnerRadius) && OuterRadius.Equals(other.OuterRadius) && Color.Equals(other.Color);'),
0x0104:('VignetteSettings','''Enabled = enabled;
Intensity = intensity;
InnerRadius = innerRadius;
OuterRadius = outerRadius;
Color = color;'''),
0x0105:('VignetteSettings','''value.Intensity = Mathf.Max(0f, value.Intensity);
if (value.InnerRadius > value.OuterRadius)
{
    float radius = Mathf.Clamp01((value.InnerRadius + value.OuterRadius) * 0.5f);
    value.InnerRadius = radius;
    value.OuterRadius = radius;
}
else
{
    value.InnerRadius = Mathf.Clamp01(value.InnerRadius);
    value.OuterRadius = Mathf.Clamp01(value.OuterRadius);
}
value.Color.r = Mathf.Clamp01(value.Color.r);
value.Color.g = Mathf.Clamp01(value.Color.g);
value.Color.b = Mathf.Clamp01(value.Color.b);
value.Color.a = 1f;'''),
0x01CF:('Sharpen','return _value.Current.Enabled;'),
0x01D0:('Sharpen','''SharpenSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x01D1:('Sharpen','''SharpenSettings initial = new SharpenSettings(profile.IsEnabled, profile.Strength, profile.Clamp);
_value = new VolumeValue<SharpenSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<SharpenSettings>.Normalizer(SharpenSettings.Normalize));
_material = new Material(profile.Shader);'''),
0x01D2:('Sharpen','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x01D3:('Sharpen','''SharpenSettings current = _value.Current;
if (!current.Enabled || current.Strength <= 0f)
{
    return RenderResult.Skip;
}
_material.SetFloat(PxId, 1f / context.Destination.width);
_material.SetFloat(PyId, 1f / context.Destination.height);
_material.SetFloat(StrengthId, current.Strength);
_material.SetFloat(ClampId, current.Clamp);
context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
return RenderResult.Execute;'''),
0x01D8:('SharpenProfile','return new Sharpen(context, this);'),
0x01D9:('SharpenProfile',''),
0x01DA:('SharpenSettings','return Enabled == other.Enabled && Strength.Equals(other.Strength) && Clamp.Equals(other.Clamp);'),
0x01DB:('SharpenSettings','''Enabled = enabled;
Strength = strength;
Clamp = clamp;'''),
0x01DC:('SharpenSettings','''value.Strength = Mathf.Clamp(value.Strength, 0f, MaxStrength);
value.Clamp = Mathf.Clamp01(value.Clamp);'''),
0x039A:('FastVignette','return Center__BackingField;'),
0x039B:('FastVignette','Center__BackingField = value;'),
0x03A3:('FastVignette','Flicker__BackingField = value;'),
0x03A4:('FastVignette','''IsEnabled = profile.IsEnabled;
_profile = profile;
_material = new Material(_profile.Shader);
Center = profile.Center;
Sharpness = profile.Sharpness;
Darkness = profile.Darkness;
Desaturate = profile.Desaturate;
Flicker = profile.Flicker;'''),
0x03A5:('FastVignette','RenderStackUtils.SafeDestroy(_material);'),
0x03A6:('FastVignette','''if (!IsEnabled)
{
    return RenderResult.Skip;
}
_material.SetVector(DataId, new Vector4(Center.x, Center.y, Sharpness * 0.01f, Darkness * 0.02f));
context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material, Desaturate ? 1 : 0);
return RenderResult.Execute;'''),
0x03AA:('FastVignetteProfile','return _center;'),
0x03AE:('FastVignetteProfile','return new FastVignette(this);'),
0x03AF:('FastVignetteProfile',''),
0x0514:('ChromaticAberration','return _value.Current.Enabled;'),
0x0515:('ChromaticAberration','''ChromaticAberrationSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0518:('ChromaticAberration','return _value.Current.Shift;'),
0x0519:('ChromaticAberration','''ChromaticAberrationSettings baseline = _value.Baseline;
baseline.Shift = value;
_value.Baseline = baseline;'''),
0x051A:('ChromaticAberration','''ChromaticAberrationSettings initial = new ChromaticAberrationSettings { Enabled = profile.IsEnabled, Shift = profile.Shift };
_value = new VolumeValue<ChromaticAberrationSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ChromaticAberrationSettings>.Normalizer(ChromaticAberrationSettings.Normalize));
_profile = profile;
_material = new Material(_profile.Shader);
Aniso = profile.Aniso;'''),
0x051B:('ChromaticAberration','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x051C:('ChromaticAberration','''RenderTexture source = context.Source;
RenderTexture destination = context.Destination;
float shift = _value.Current.Shift;
_material.SetVector(ShiftId, new Vector4(1f - shift, 1f + shift, 1f - shift * 0.5f, 1f + shift * 0.5f));
source.anisoLevel = Aniso;
source.filterMode = FilterMode.Bilinear;
context.CommandBuffer.Blit(source, new RenderTargetIdentifier(destination), _material, _profile.Simple ? 0 : 1);
return RenderResult.Execute;'''),
0x051F:('ChromaticAberrationMain','return _value.Current.Enabled;'),
0x0520:('ChromaticAberrationMain','''ChromaticAberrationMainSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0523:('ChromaticAberrationMain','return _value.Current.Shift;'),
0x0524:('ChromaticAberrationMain','''ChromaticAberrationMainSettings baseline = _value.Baseline;
baseline.Shift = value;
_value.Baseline = baseline;'''),
0x0525:('ChromaticAberrationMain','return _value.Current.Width;'),
0x0526:('ChromaticAberrationMain','''ChromaticAberrationMainSettings baseline = _value.Baseline;
baseline.Width = value;
_value.Baseline = baseline;'''),
0x0527:('ChromaticAberrationMain','return _value.Current.Simple;'),
0x0528:('ChromaticAberrationMain','''ChromaticAberrationMainSettings baseline = _value.Baseline;
baseline.Simple = value;
_value.Baseline = baseline;'''),
0x052A:('ChromaticAberrationMain','''ChromaticAberrationMainSettings initial = new ChromaticAberrationMainSettings { Enabled = profile.IsEnabled, Shift = profile.Shift, Width = profile.Width, Simple = profile.Simple };
_value = new VolumeValue<ChromaticAberrationMainSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ChromaticAberrationMainSettings>.Normalizer(ChromaticAberrationMainSettings.Normalize));
_material = new Material(profile.Shader);
Aniso = profile.Aniso;'''),
0x052B:('ChromaticAberrationMain','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x052C:('ChromaticAberrationMain','''RenderTexture source = context.Source;
RenderTexture destination = context.Destination;
ChromaticAberrationMainSettings current = _value.Current;
_material.SetFloat(WidthId, current.Width);
float shift = current.Shift;
_material.SetVector(ShiftId, new Vector4(1f - shift, 1f + shift, 1f - shift * 0.5f, 1f + shift * 0.5f));
source.anisoLevel = Aniso;
source.filterMode = FilterMode.Bilinear;
context.CommandBuffer.Blit(source, new RenderTargetIdentifier(destination), _material, current.Simple ? 0 : 1);
return RenderResult.Execute;'''),
0x0533:('ChromaticAberrationMainProfile','return new ChromaticAberrationMain(this);'),
0x0534:('ChromaticAberrationMainProfile',''),
0x0535:('ChromaticAberrationMainSettings','return Enabled == other.Enabled && Shift.Equals(other.Shift) && Width.Equals(other.Width) && Simple == other.Simple;'),
0x0536:('ChromaticAberrationMainSettings',''),
0x053B:('ChromaticAberrationProfile','return new ChromaticAberration(context, this);'),
0x053C:('ChromaticAberrationProfile',''),
0x053D:('ChromaticAberrationSettings','return Enabled == other.Enabled && Shift.Equals(other.Shift);'),
0x053E:('ChromaticAberrationSettings','value.Shift = Mathf.Clamp(value.Shift, 0f, MaxShift);'),
}


def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={name:(ROOT/'src/RenderStack'/path).read_text(encoding='utf-8-sig')for name,path in SOURCES.items()}
    for low,(name,body)in BODIES.items():
        text=texts[name];token=0x06000000|low;_,start,end=member_body(text,token)
        indent='            'if text[:start].rstrip().endswith(('get','set'))else'        '
        content=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'+('\n'+body if body else '')
        texts[name]=text[:start]+'{\n'+'\n'.join(indent+line for line in content.splitlines())+'\n'+indent[:-4]+'}'+text[end:]
    for low,(name,fields)in INITIALIZERS.items():
        text=texts[name];token=0x06000000|low;attribute=re.search(r'\[Token\(Token = "0x0*'+format(token,'X')+r'"\)\]',text)
        if attribute:
            _,start,end=member_body(text,token);rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[attribute.end():start])[1]
            text=text[:attribute.start()]+f'// Original initializer token=0x{token:08X} nativeRVA={rva}; field initializers preserve BeforeFieldInit.\n'+text[end:]
        for field,literal in fields.items():
            text,count=re.subn(r'(private static readonly int '+field+r')(?: = [^;]+)?;',lambda m:m[1]+' = Shader.PropertyToID("'+literal+'");',text)
            if count!=1:raise ValueError('Native Shader ID source association absent/ambiguous')
        texts[name]=text
    for name,fields in FIELD_INITIALIZERS.items():
        for field,value in fields.items():
            pattern=r'((?:(?:private|public) (?:readonly )?(?:float|int|Vector2|AnimationCurve) )'+field+r')(?: = [^;]+)?;'
            texts[name],count=re.subn(pattern,lambda m:m[1]+' = '+value+';',texts[name])
            if count!=1:raise ValueError('Native profile field initializer absent/ambiguous')
    for name,text in texts.items():
        if name in {'Vignette','Sharpen','FastVignette','ChromaticAberration','ChromaticAberrationMain'}:
            if 'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;\nusing UnityEngine.Rendering;')
        if name.endswith('Settings')and'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=re.sub(r'^// (?:UNRECOVERED SOURCE DECLARATION|MIXED GAME SOURCE)[\s\S]*?(?=// Original Token/Address/FieldOffset)', '// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.\n// Evidence: '+PROOF+'; evidence/renderstack-leaf-accessors-recovery.json.\n',text,count=1)
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print(str(len(BODIES)+len(INITIALIZERS))+' native-backed lens-filter bodies; apply='+str(args.apply))


if __name__=='__main__':main()

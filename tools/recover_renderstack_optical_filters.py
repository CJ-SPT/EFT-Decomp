"""Publish only native-backed optical filter bodies; original leaves stay owned."""
import argparse,re,subprocess
from pathlib import Path
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
SOURCES={name:'RenderStackStructure/ImageEffects/'+group+'/'+name+'.cs'for group,names in {
    'VintageStructure':['Vintage','VintageProfile','VintageSettings'],
    'TextureMaskStructure':['ITextureMaskHolder','TextureMask','TextureMaskProfile'],
    'HueFocusStructure':['HueFocus','HueFocusProfile'],
    'GrayscaleStructure':['Grayscale','GrayscaleProfile'],
    'FisheyeStructure':['Fisheye','FisheyeProfile','FisheyeSettings'],
}.items()for name in names}
NATIVE='evidence/renderstack-optical-filters-native.json'
PROOF='evidence/renderstack-optical-filters-recovery.json'
INITIALIZERS={
    0x00EC:('Vintage',{'LookupTexId':'_LookupTex','AmountId':'_Amount'}),
    0x01AA:('TextureMask',{'_color':'_Color','_mask':'_Mask','_invMaskSize':'_InvMaskSize','_invAspect':'_InvAspect','_overlay':'_OverlayMask','_invOverlaySize':'_InvOverlaySize','_cameraAspect':'_CameraAspect'}),
    0x02ED:('HueFocus',{'RangeId':'_Range','ParamsId':'_Params'}),
    0x031D:('Grayscale',{'EffectAmountId':'_EffectAmount'}),
    0x0381:('Fisheye',{'IntensityId':'_Intensity'}),
}
FIELD_INITIALIZERS={
    'TextureMask':{'_textureMaskHolders':'new HashSet<ITextureMaskHolder>()'},
    'HueFocusProfile':{'_range':'30f','_boost':'0.5f','_amount':'1f'},
    'FisheyeProfile':{'_intensity':'1f','_strengthX':'0.05f','_strengthY':'0.05f'},
}
BODIES={
0x00E6:('Vintage','return _value.Current.Enabled;'),
0x00E7:('Vintage','''VintageSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x00E8:('Vintage','return _value.Current.LookupTexture;'),
0x00E9:('Vintage','''VintageSettings initial = new VintageSettings(profile.IsEnabled, profile.LookupTexture, profile.Amount);
_value = new VolumeValue<VintageSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<VintageSettings>.Normalizer(VintageSettings.Normalize));
_material = new Material(profile.Shader);'''),
0x00EA:('Vintage','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x00EB:('Vintage','''VintageSettings current = _value.Current;
_material.SetTexture(LookupTexId, current.LookupTexture);
_material.SetFloat(AmountId, current.Amount);
context.CommandBuffer.Blit(context.Source, context.Destination, _material, 0);
return RenderResult.Execute;'''),
0x00F0:('VintageProfile','return new Vintage(context, this);'),
0x00F1:('VintageProfile',''),
0x00F2:('VintageSettings','return Enabled == other.Enabled && ReferenceEquals(LookupTexture, other.LookupTexture) && Amount.Equals(other.Amount);'),
0x00F3:('VintageSettings','''Enabled = enabled;
LookupTexture = lookupTexture;
Amount = amount;'''),
0x00F4:('VintageSettings','''if (value.Enabled && !value.LookupTexture)
{
    throw new InvalidOperationException("Vintage LUT is missing");
}
value.Amount = Mathf.Clamp01(value.Amount);'''),
0x019E:('TextureMask','return _textureMaskHolders.Count > 0 || _hasOverlay;'),
0x019F:('TextureMask',''),
0x01A1:('TextureMask','Mask__BackingField = value;'),
0x01A4:('TextureMask','''_profile = profile;
_material = new Material(_profile.Shader);
_camera = context.Camera;
ApplySettings();'''),
0x01A5:('TextureMask','RenderStackUtils.SafeDestroy(_material);'),
0x01A6:('TextureMask','''if (on)
{
    _textureMaskHolders.Add(textureMaskHolder);
}
else
{
    _textureMaskHolders.Remove(textureMaskHolder);
}
_material.ToggleKeyword(_textureMaskHolders.Count > 0, MaskKeyword);'''),
0x01A7:('TextureMask','''_hasOverlay = mask && size > 0f && !float.IsInfinity(size);
_material.SetTexture(_overlay, _hasOverlay ? mask : null);
_material.SetFloat(_invOverlaySize, _hasOverlay ? 1f / size : 1f);
_material.ToggleKeyword(_hasOverlay, OverlayKeyword);'''),
0x01A8:('TextureMask','''_material.SetColor(_color, _profile.Color);
_material.SetTexture(_mask, Mask);
_material.SetFloat(_invMaskSize, Mask ? 1f / Size : 1f);
_material.SetFloat(_invAspect, Mask ? (float)Mask.height / Mask.width : 1f);
_material.SetFloat(_cameraAspect, _camera.aspect);
_material.ToggleKeyword(_profile.Stretch, StretchKeyword);'''),
0x01A9:('TextureMask','''context.CommandBuffer.Blit(context.Source, context.Destination, _material);
return RenderResult.Execute;'''),
0x01AC:('TextureMaskProfile','return _color;'),
0x01AE:('TextureMaskProfile','return new TextureMask(context, this);'),
0x01AF:('TextureMaskProfile',''),
0x02EA:('HueFocus','''IsEnabled = profile.IsEnabled;
_profile = profile;
_material = new Material(_profile.Shader);'''),
0x02EB:('HueFocus','RenderStackUtils.SafeDestroy(_material);'),
0x02EC:('HueFocus','''if (!IsEnabled)
{
    return RenderResult.Skip;
}
float hue = _profile.Hue / 360f;
float range = _profile.Range / 180f;
_material.SetVector(RangeId, new Vector4(hue - range, hue + range, 0f, 0f));
_material.SetVector(ParamsId, new Vector4(hue, _profile.Boost + 1f, _profile.Amount, 0f));
context.CommandBuffer.Blit(context.Source, context.Destination, _material);
return RenderResult.Execute;'''),
0x02F3:('HueFocusProfile','return new HueFocus(this);'),
0x02F4:('HueFocusProfile',''),
0x031A:('Grayscale','''IsEnabled = profile.IsEnabled;
_profile = profile;'''),
0x031B:('Grayscale',''),
0x031C:('Grayscale','''float amount = _profile.EffectAmount;
if (amount <= 0f || !_profile.Material)
{
    return RenderResult.Skip;
}
_profile.Material.SetFloat(EffectAmountId, amount);
context.CommandBuffer.Blit(context.Source, context.Destination, _profile.Material);
return RenderResult.Execute;'''),
0x0320:('GrayscaleProfile','return new Grayscale(this);'),
0x0321:('GrayscaleProfile',''),
0x0376:('Fisheye','return _value.Current.Enabled;'),
0x0377:('Fisheye','''FisheyeSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0378:('Fisheye','return _value.Current.Intensity;'),
0x0379:('Fisheye','''FisheyeSettings baseline = _value.Baseline;
baseline.Intensity = value;
_value.Baseline = baseline;'''),
0x037A:('Fisheye','return _value.Current.StrengthX;'),
0x037B:('Fisheye','''FisheyeSettings baseline = _value.Baseline;
baseline.StrengthX = value;
_value.Baseline = baseline;'''),
0x037C:('Fisheye','return _value.Current.StrengthY;'),
0x037D:('Fisheye','''FisheyeSettings baseline = _value.Baseline;
baseline.StrengthY = value;
_value.Baseline = baseline;'''),
0x037E:('Fisheye','''_material = new Material(profile.Shader);
FisheyeSettings initial = new FisheyeSettings { Enabled = profile.IsEnabled, Intensity = profile.Intensity, StrengthX = profile.StrengthX, StrengthY = profile.StrengthY };
_value = new VolumeValue<FisheyeSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<FisheyeSettings>.Normalizer(FisheyeSettings.Normalize));'''),
0x037F:('Fisheye','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x0380:('Fisheye','''if (!IsEnabled)
{
    return RenderResult.Skip;
}
float aspect = (float)context.Source.width / context.Source.height;
float horizontal = aspect * StrengthX * ONE_OVER_BASE_SIZE;
float vertical = StrengthY * ONE_OVER_BASE_SIZE;
float intensity = Intensity;
_material.SetVector(IntensityId, new Vector4(intensity * horizontal, intensity * vertical, 0f, 0f));
context.CommandBuffer.Blit(context.Source, context.Destination, _material);
return RenderResult.Execute;'''),
0x0386:('FisheyeProfile','return new Fisheye(this);'),
0x0387:('FisheyeProfile',''),
0x0388:('FisheyeSettings','return Enabled == other.Enabled && Intensity.Equals(other.Intensity) && StrengthX.Equals(other.StrengthX) && StrengthY.Equals(other.StrengthY);'),
0x0389:('FisheyeSettings','''value.Intensity = Mathf.Clamp01(value.Intensity);
value.StrengthX = Mathf.Max(0f, value.StrengthX);
value.StrengthY = Mathf.Max(0f, value.StrengthY);'''),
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
            if count!=1:raise ValueError('Original Shader ID source association absent/ambiguous')
        texts[name]=text
    for name,fields in FIELD_INITIALIZERS.items():
        for field,value in fields.items():
            pattern=r'((?:(?:private|public) (?:readonly )?(?:float|HashSet<ITextureMaskHolder>) )'+field+r')(?: = [^;]+)?;'
            texts[name],count=re.subn(pattern,lambda m:m[1]+' = '+value+';',texts[name])
            if count!=1:raise ValueError('Original field initializer absent/ambiguous')
    for name,text in texts.items():
        if name in {'Vintage','TextureMask','HueFocus','Grayscale','Fisheye'}:
            if 'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
            if 'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        if name.endswith('Settings')and'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=re.sub(r'^// (?:UNRECOVERED SOURCE DECLARATION|MIXED GAME SOURCE)[\s\S]*?(?=// Original Token/Address/FieldOffset)', '// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.\n// Evidence: '+PROOF+'; evidence/renderstack-leaf-accessors-recovery.json.\n',text,count=1)
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    if args.apply:subprocess.run(['dotnet','csharpier','format',*[str(ROOT/'src/RenderStack'/p)for p in SOURCES.values()]],cwd=ROOT,check=True)
    print(str(len(BODIES)+len(INITIALIZERS))+' native-backed optical-filter bodies; apply='+str(args.apply))


if __name__=='__main__':main()

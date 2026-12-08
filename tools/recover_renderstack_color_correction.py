"""Publish only reviewed color-correction bodies and exact native initializers."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-color-correction-native.json'
PROOF='evidence/renderstack-color-correction-recovery.json'
SOURCES={name:'ImageEffects/'+folder+'/'+name+'.cs' for folder,names in [
    ('ColorCorrectionLutStructure',['ColorCorrectionLut','ColorCorrectionLutProfile','ColorCorrectionLutSettings']),
    ('ColorCorrectionCurvesStructure',['ColorCorrectionCurves','ColorCorrectionCurvesProfile','ColorCorrectionCurvesSettings']),
    ('BcgStructure',['BrightnessContrastGamma','BrightnessContrastGammaProfile','BrightnessContrastGammaSettings'])]for name in names}
SOURCES['RgbCurves']='RenderStackStructure/ImageEffects/ColorCorrectionStructure/RgbCurves.cs'
INITIALIZERS={
    0x000C:('ColorCorrectionLut',{'LutScaleId':'_LutScale','LutOffsetId':'_LutOffset','LutTexId':'_LutTex','LutAmountId':'_LutAmount','GammaId':'_Gamma'}),
    0x001F:('ColorCorrectionCurves',{'RgbTexId':'_RgbTex','SaturationId':'_Saturation'}),
    0x002F:('BrightnessContrastGamma',{'BcgId':'_BCG','CoeffsId':'_Coeffs'}),
}
FIELD_INITIALIZERS={
    'ColorCorrectionLutProfile':{'_lutLerpAmount':'0.6f','_gammaCorrection':'0.6f'},
    'ColorCorrectionCurvesProfile':{'_saturation':'1f'},
    'BrightnessContrastGammaProfile':{'_redCoeff':'0.5f','_greenCoeff':'0.5f','_blueCoeff':'0.5f','_gamma':'1f'},
    'ColorCorrectionCurves':{'_curvePixels':'new Color[1024]','_curvesDirty':'true'},
}
BODIES={
0x0005:('ColorCorrectionLut','return _value.Current.Enabled;'),
0x0006:('ColorCorrectionLut','''ColorCorrectionLutSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0007:('ColorCorrectionLut','''ColorCorrectionLutSettings initial = new ColorCorrectionLutSettings
{
    Enabled = profile.IsEnabled,
    GammaExponent = profile.GammaCorrection,
    LutAmount = profile.LutLerpAmount,
};
_value = new VolumeValue<ColorCorrectionLutSettings>(initial,
    _003C_003EO._003C0_003E__Normalize ??=
        new VolumeValue<ColorCorrectionLutSettings>.Normalizer(ColorCorrectionLutSettings.Normalize));
_material = new Material(profile.Shader);
_lookupTexture3D = Convert(profile.TwoDLookupTex);
_material.EnableKeyword("PRISM_LINEAR_LOOKUP");
_material.DisableKeyword("PRISM_GAMMA_LOOKUP");'''),
0x0008:('ColorCorrectionLut','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);
RenderStackUtils.SafeDestroy(_lookupTexture3D);'''),
0x0009:('ColorCorrectionLut','''ColorCorrectionLutSettings current = _value.Current;
int dimension = _lookupTexture3D.width;
_material.SetFloat(LutScaleId, (float)unchecked(dimension - 1) / dimension);
float size = dimension;
_material.SetFloat(LutOffsetId, 1f / (size + size));
_material.SetTexture(LutTexId, _lookupTexture3D);
_material.SetFloat(LutAmountId, current.LutAmount);
_material.SetFloat(GammaId, current.GammaExponent);
context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
return RenderResult.Execute;'''),
0x000A:('ColorCorrectionLut','''int dimension = temp2DTex.height;
if (!ValidDimensions(temp2DTex))
{
    Debug.LogWarning("The given 2D texture " + temp2DTex.name + " cannot be used as a 3D LUT.");
    return null;
}
Color[] pixels = temp2DTex.GetPixels();
Color[] converted = new Color[pixels.Length];
for (int i = 0; i < dimension; i++)
{
    for (int j = 0; j < dimension; j++)
    {
        for (int k = 0; k < dimension; k++)
        {
            converted[unchecked(i + j * dimension + k * dimension * dimension)] =
                pixels[unchecked(k * dimension + i + (dimension - j - 1) * dimension * dimension)];
        }
    }
}
Texture3D texture = new Texture3D(dimension, dimension, dimension, TextureFormat.ARGB32, false);
texture.wrapMode = TextureWrapMode.Clamp;
texture.SetPixels(converted);
texture.Apply(true, false);
return texture;'''),
0x000B:('ColorCorrectionLut','return tex && tex.height == Mathf.FloorToInt(Mathf.Sqrt(tex.width));'),
0x0011:('ColorCorrectionLutProfile','return new ColorCorrectionLut(this);'),
0x0012:('ColorCorrectionLutProfile',''),
0x0013:('ColorCorrectionLutSettings','return Enabled == other.Enabled && GammaExponent.Equals(other.GammaExponent) && LutAmount.Equals(other.LutAmount);'),
0x0014:('ColorCorrectionLutSettings','''value.GammaExponent = Mathf.Max(value.GammaExponent, GammaExponentMin);
value.LutAmount = Mathf.Clamp01(value.LutAmount);'''),
0x0016:('ColorCorrectionCurves','return _value.Current.Enabled;'),
0x0017:('ColorCorrectionCurves','''ColorCorrectionCurvesSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0018:('ColorCorrectionCurves','return _value.Current.Curves;'),
0x0019:('ColorCorrectionCurves','''ColorCorrectionCurvesSettings initial = new ColorCorrectionCurvesSettings
{
    Enabled = profile.IsEnabled,
    Curves = new RgbCurves(profile.RedChannel, profile.GreenChannel, profile.BlueChannel),
    Saturation = profile.Saturation,
};
_value = new VolumeValue<ColorCorrectionCurvesSettings>(initial,
    _003C_003EO._003C0_003E__Normalize ??=
        new VolumeValue<ColorCorrectionCurvesSettings>.Normalizer(ColorCorrectionCurvesSettings.Normalize));
_curves = _value.Current.Curves;
_value.CurrentChanged += OnCurrentChanged;
_material = new Material(profile.SimpleColorCorrectionCurvesShader);
Texture2D texture = new Texture2D(256, 4, TextureFormat.ARGB32, false, true);
texture.name = "Color Correction Curves RGB";
texture.wrapMode = TextureWrapMode.Clamp;
_rgbChannelTex = texture;'''),
0x001A:('ColorCorrectionCurves','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);
RenderStackUtils.SafeDestroy(_rgbChannelTex);'''),
0x001B:('ColorCorrectionCurves','''ApplyCurrent();
if (_curvesDirty)
{
    UpdateParameters();
    _curvesDirty = false;
}
_material.SetTexture(RgbTexId, _rgbChannelTex);
_material.SetFloat(SaturationId, _value.Current.Saturation);
context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
return RenderResult.Execute;'''),
0x001C:('ColorCorrectionCurves','''if (!_currentDirty)
{
    return;
}
_currentDirty = false;
if (!_curves.Equals(_value.Current.Curves))
{
    _curves = _value.Current.Curves;
    _curvesDirty = true;
}'''),
0x001D:('ColorCorrectionCurves','_currentDirty = true;'),
0x001E:('ColorCorrectionCurves','''for (int i = 0; i < 256; i++)
{
    float time = i / 255f;
    float red = Mathf.Clamp01(_curves.Red.Evaluate(time));
    float green = Mathf.Clamp01(_curves.Green.Evaluate(time));
    float blue = Mathf.Clamp01(_curves.Blue.Evaluate(time));
    _curvePixels[i] = new Color(red, red, red, 1f);
    _curvePixels[i + 256] = new Color(green, green, green, 1f);
    _curvePixels[i + 512] = new Color(blue, blue, blue, 1f);
}
Texture2D texture = _rgbChannelTex;
Color[] pixels = _curvePixels;
int width = texture.width;
int height = texture.height;
texture.SetPixels(0, 0, width, height, pixels, 0);
_rgbChannelTex.Apply(true, false);'''),
0x0025:('ColorCorrectionCurvesProfile','return new ColorCorrectionCurves(context, this);'),
0x0026:('ColorCorrectionCurvesProfile',''),
0x0027:('ColorCorrectionCurvesSettings','return Enabled == other.Enabled && Curves.Equals(other.Curves) && Saturation.Equals(other.Saturation);'),
0x0028:('ColorCorrectionCurvesSettings','value.Saturation = Mathf.Clamp(value.Saturation, 0f, MaxSaturation);'),
0x002A:('BrightnessContrastGamma','return _value.Current.Enabled;'),
0x002B:('BrightnessContrastGamma','''BrightnessContrastGammaSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x002C:('BrightnessContrastGamma','''BrightnessContrastGammaSettings initial = new BrightnessContrastGammaSettings
{
    Enabled = profile.IsEnabled,
    Brightness = profile.Brightness,
    Contrast = profile.Contrast,
    Gamma = profile.Gamma,
};
_value = new VolumeValue<BrightnessContrastGammaSettings>(initial,
    _003C_003EO._003C0_003E__Normalize ??=
        new VolumeValue<BrightnessContrastGammaSettings>.Normalizer(BrightnessContrastGammaSettings.Normalize));
_material = new Material(profile.Shader);
_profile = profile;'''),
0x002D:('BrightnessContrastGamma','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);'''),
0x002E:('BrightnessContrastGamma','''ref readonly BrightnessContrastGammaSettings current = ref _value.Current;
_material.SetVector(BcgId, new Vector4((current.Brightness + 100f) * 0.01f, (current.Contrast + 100f) * 0.01f, 1f / current.Gamma, 0f));
_material.SetVector(CoeffsId, new Vector4(_profile.RedCoeff, _profile.GreenCoeff, _profile.BlueCoeff, 1f));
context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
return RenderResult.Execute;'''),
0x0037:('BrightnessContrastGammaProfile','return new BrightnessContrastGamma(context, this);'),
0x0038:('BrightnessContrastGammaProfile',''),
0x0039:('BrightnessContrastGammaSettings','return Enabled == other.Enabled && Brightness.Equals(other.Brightness) && Contrast.Equals(other.Contrast) && Gamma.Equals(other.Gamma);'),
0x003A:('BrightnessContrastGammaSettings','''value.Brightness = Mathf.Clamp(value.Brightness, MinBrightness, MaxBrightness);
value.Contrast = Mathf.Clamp(value.Contrast, MinContrast, MaxContrast);
value.Gamma = Mathf.Clamp(value.Gamma, MinGamma, MaxGamma);'''),
0x050D:('RgbCurves','return _red;'),
0x050E:('RgbCurves','return _green;'),
0x050F:('RgbCurves','return _blue;'),
0x0510:('RgbCurves','''_red = red;
_green = green;
_blue = blue;'''),
0x0511:('RgbCurves','return ReferenceEquals(_red, other._red) && ReferenceEquals(_green, other._green) && ReferenceEquals(_blue, other._blue);'),
0x0512:('RgbCurves','return new RgbCurves(AnimationCurve.Linear(0f, 0f, 1f, 1f), AnimationCurve.Linear(0f, 0f, 1f, 1f), AnimationCurve.Linear(0f, 0f, 1f, 1f));'),
}


def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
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
            if count!=1:raise ValueError('Static shader-ID initializer absent/ambiguous')
        texts[name]=text
    for name,fields in FIELD_INITIALIZERS.items():
        for field,value in fields.items():
            text=texts[name];pattern=r'((?:private (?:readonly )?(?:float|bool|Color\[\]) )'+field+r')(?: = [^;]+)?;'
            texts[name],count=re.subn(pattern,lambda m:m[1]+' = '+value+';',text)
            if count!=1:raise ValueError('Exact instance field initializer absent/ambiguous')
    for name,text in texts.items():
        if name in {'ColorCorrectionLut','ColorCorrectionCurves','BrightnessContrastGamma'}:
            if 'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;\nusing UnityEngine.Rendering;')
        if name in {'ColorCorrectionLutSettings','ColorCorrectionCurvesSettings','BrightnessContrastGammaSettings'}and'using UnityEngine;'not in text:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing UnityEngine;')
        text=re.sub(r'^// (?:UNRECOVERED SOURCE DECLARATION|MIXED GAME SOURCE)[\s\S]*?(?=// Original Token/Address/FieldOffset)', '// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.\n// Evidence: '+PROOF+'; evidence/renderstack-leaf-accessors-recovery.json.\n',text,count=1)
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print(str(len(BODIES)+len(INITIALIZERS))+' native-backed new color-correction bodies; apply='+str(args.apply))


if __name__=='__main__':main()

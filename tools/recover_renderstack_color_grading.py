"""Publish only reviewed native-backed color-grading bodies and initializers."""
import argparse,re
from pathlib import Path
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
PREFIX='RenderStackStructure/ImageEffects/ColorCorrectionStructure/'
SOURCES={name:PREFIX+name+'.cs'for name in ['ColorCorrection','ColorCorrectionProfile','ColorCorrectionMath','ColorCorrectionHelper','ColorCorrectionSettings','ColorCorrectionWheelAttribute','ECorrectionMode']}
NATIVE='evidence/renderstack-color-grading-native.json'
PROOF='evidence/renderstack-color-grading-recovery.json'
INITIALIZERS={0x04E9:('ColorCorrection',{
    'ColorCorrectionTexId':'_ColorCorrectionTex','UseAdjustmentsId':'_UseAdjustments','AdjustmentsId':'_Adjustments',
    'UseColorGradingId':'_UseColorGrading','UseWhiteBalanceId':'_UseWhiteBalance','UseWheelsId':'_UseWheels',
    'ColorBalanceId':'_ColorBalance','HueShiftId':'_HueShift','ColorFilterId':'_ColorFilter','LiftId':'_Lift','InvGammaId':'_InvGamma','GainId':'_Gain'})}
FIELD_INITIALIZERS={
    'ColorCorrection':{'_curvesDirty':'true'},
    'ColorCorrectionProfile':{'_redChannel':'AnimationCurve.Linear(0f, 0f, 1f, 1f)','_greenChannel':'AnimationCurve.Linear(0f, 0f, 1f, 1f)','_blueChannel':'AnimationCurve.Linear(0f, 0f, 1f, 1f)',
        '_enableAdjustments':'true','_contrast':'1f','_gamma':'1f','_saturation':'1f','_colorFilter':'Color.white'},
}
BODIES={
0x04DB:('ColorCorrection','return _value.Current.Enabled;'),
0x04DC:('ColorCorrection','''ColorCorrectionSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x04DD:('ColorCorrection','return _value.Current.Mode;'),
0x04DE:('ColorCorrection','return _value.Current.Lut;'),
0x04DF:('ColorCorrection','return _value.Current.Curves;'),
0x04E0:('ColorCorrection','''RgbCurves curves = new RgbCurves(profile.RedChannel, profile.GreenChannel, profile.BlueChannel);
ColorCorrectionSettings initial = new ColorCorrectionSettings
{
    Enabled = profile.IsEnabled,
    Mode = profile.Mode,
    Lut = profile.LutTexture,
    Curves = curves,
    Brightness = profile.EnableAdjustments ? profile.Brightness : 0f,
    Contrast = profile.EnableAdjustments ? profile.Contrast : 1f,
    Gamma = profile.EnableAdjustments ? profile.Gamma : 1f,
    Saturation = profile.EnableAdjustments ? profile.Saturation : 1f,
    Temperature = profile.EnableAdjustments ? profile.Temperature : 0f,
    Tint = profile.EnableAdjustments ? profile.Tint : 0f,
    HueShift = profile.EnableAdjustments ? profile.HueShift : 0f,
    ColorFilter = profile.EnableAdjustments ? profile.ColorFilter : Color.white,
    Lift = profile.EnableAdjustments ? profile.Lift : Vector4.zero,
    GammaWheel = profile.EnableAdjustments ? profile.GammaWheel : Vector4.zero,
    Gain = profile.EnableAdjustments ? profile.Gain : Vector4.zero,
};
_value = new VolumeValue<ColorCorrectionSettings>(initial,
    _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ColorCorrectionSettings>.Normalizer(ColorCorrectionSettings.Normalize));
_curves = _value.Current.Curves;
_value.CurrentChanged += OnCurrentChanged;
_material = new Material(profile.Shader);
_propertyBlock = new MaterialPropertyBlock();'''),
0x04E1:('ColorCorrection','''ApplyCurrent();
ColorCorrectionSettings current = _value.Current;
_propertyBlock.Clear();
switch (current.Mode)
{
    case ECorrectionMode.None:
        DisableColorCorrection();
        break;
    case ECorrectionMode.Curves:
        EnableColorCorrectionCurves();
        break;
    case ECorrectionMode.Lut2D:
        EnableColorCorrectionLut(current.Lut);
        break;
    default:
        throw new ArgumentOutOfRangeException();
}
bool adjustmentsNeutral = ColorCorrectionHelper.AreAdjustmentsNeutral(current.Brightness, current.Contrast, current.Gamma, current.Saturation);
_propertyBlock.SetFloat(UseAdjustmentsId, adjustmentsNeutral ? 0f : 1f);
_propertyBlock.SetVector(AdjustmentsId, new Vector4(current.Brightness, current.Contrast, current.Gamma, current.Saturation));
bool gradingNeutral = ColorCorrectionMath.IsNeutral(in current);
_propertyBlock.SetFloat(UseColorGradingId, gradingNeutral ? 0f : 1f);
if (!gradingNeutral)
{
    bool whiteBalance = !Mathf.Approximately(current.Temperature, 0f) || !Mathf.Approximately(current.Tint, 0f);
    bool wheels = !(current.Lift == Vector4.zero && current.GammaWheel == Vector4.zero && current.Gain == Vector4.zero);
    _propertyBlock.SetFloat(UseWhiteBalanceId, whiteBalance ? 1f : 0f);
    _propertyBlock.SetFloat(UseWheelsId, wheels ? 1f : 0f);
    if (whiteBalance)
    {
        _propertyBlock.SetVector(ColorBalanceId, ColorCorrectionMath.ColorBalance(current.Temperature, current.Tint));
    }
    _propertyBlock.SetFloat(HueShiftId, current.HueShift / 360f);
    _propertyBlock.SetColor(ColorFilterId, current.ColorFilter);
    _propertyBlock.SetVector(LiftId, ColorCorrectionMath.ToLift(current.Lift));
    _propertyBlock.SetVector(InvGammaId, ColorCorrectionMath.ToInverseGamma(current.GammaWheel));
    _propertyBlock.SetVector(GainId, ColorCorrectionMath.ToGain(current.Gain));
}
context.CommandBuffer.BlitProceduralTriangle(context.Source, context.Destination, _material, 0, _propertyBlock);
return RenderResult.Execute;'''),
0x04E2:('ColorCorrection','''_value.Dispose();
RenderStackUtils.SafeDestroy(_material);
RenderStackUtils.SafeDestroy(_curvesTexture);
_curvePixels = null;'''),
0x04E3:('ColorCorrection','''UpdateCurveTextureIfNeeded();
_material.DisableKeyword(NONE_MODE);
_material.EnableKeyword(CURVES_MODE);
_material.DisableKeyword(LUT_MODE);
_propertyBlock.SetTexture(ColorCorrectionTexId, _curvesTexture);'''),
0x04E4:('ColorCorrection','''if (!_currentDirty)
{
    return;
}
_currentDirty = false;
if (!_curves.Equals(_value.Current.Curves))
{
    _curves = _value.Current.Curves;
    _curvesDirty = true;
}'''),
0x04E5:('ColorCorrection','_currentDirty = true;'),
0x04E6:('ColorCorrection','''_material.DisableKeyword(NONE_MODE);
_material.DisableKeyword(CURVES_MODE);
_material.EnableKeyword(LUT_MODE);
_propertyBlock.SetTexture(ColorCorrectionTexId, lut);'''),
0x04E7:('ColorCorrection','''_material.EnableKeyword(NONE_MODE);
_material.DisableKeyword(CURVES_MODE);
_material.DisableKeyword(LUT_MODE);'''),
0x04E8:('ColorCorrection','''if (!_curvesDirty)
{
    return;
}
if (!_curvesTexture)
{
    _curvesTexture = new Texture2D(CURVE_SIZE, 1, TextureFormat.RGBA32, 1, true)
    {
        name = "Color Correction Curves",
        wrapMode = TextureWrapMode.Clamp,
        filterMode = FilterMode.Bilinear,
        hideFlags = HideFlags.HideAndDontSave,
    };
}
if (_curvePixels == null || _curvePixels.Length != CURVE_SIZE)
{
    _curvePixels = new Color[CURVE_SIZE];
}
for (int i = 0; i < CURVE_SIZE; i++)
{
    AnimationCurve red = _curves.Red;
    Color[] pixels = _curvePixels;
    float time = i / 255f;
    float r = red.Evaluate(time);
    float g = _curves.Green.Evaluate(time);
    float b = _curves.Blue.Evaluate(time);
    pixels[i] = new Color(r, g, b, 1f);
}
Texture2D texture = _curvesTexture;
Color[] uploaded = _curvePixels;
int width = texture.width;
int height = texture.height;
texture.SetPixels(0, 0, width, height, uploaded, 0);
_curvesTexture.Apply(false, false);
_curvesDirty = false;'''),
0x04EA:('ColorCorrectionHelper','return AreAdjustmentsNeutral(profile.Brightness, profile.Contrast, profile.Gamma, profile.Saturation);'),
0x04EB:('ColorCorrectionHelper','return Mathf.Approximately(brightness, 0f) && Mathf.Approximately(contrast, 1f) && Mathf.Approximately(gamma, 1f) && Mathf.Approximately(saturation, 1f);'),
0x04EC:('ColorCorrectionHelper','''int red = GetCurveHash(profile.RedChannel);
int green = GetCurveHash(profile.GreenChannel);
int blue = GetCurveHash(profile.BlueChannel);
return unchecked(((17 * 31 + red) * 31 + green) * 31 + blue);'''),
0x04ED:('ColorCorrectionHelper','''if (curve == null)
{
    return 0;
}
int hash = unchecked(17 * 31 + curve.length);
for (int i = 0; i < curve.length; i++)
{
    Keyframe key = curve[i];
    hash = unchecked(hash * 31 + key.time.GetHashCode());
    hash = unchecked(hash * 31 + key.value.GetHashCode());
    hash = unchecked(hash * 31 + key.inTangent.GetHashCode());
    hash = unchecked(hash * 31 + key.outTangent.GetHashCode());
    hash = unchecked(hash * 31 + key.inWeight.GetHashCode());
    hash = unchecked(hash * 31 + key.outWeight.GetHashCode());
    hash = unchecked(hash * 31 + key.weightedMode.GetHashCode());
}
return hash;'''),
0x04EE:('ColorCorrectionHelper',''),
0x04EF:('ColorCorrectionMath','''float t1 = temperature / 65f;
float t2 = tint / 65f;
float x = 0.31271f - (t1 < 0f ? 0.1f : 0.05f) * t1;
float y = 2.87f * x - 3f * x * x - 0.27509507f + t2 * 0.05f;
Vector3 lms = CIExyToLms(x, Mathf.Max(y, 0.0001f));
return new Vector4(0.94923663f / Mathf.Max(lms.x, 0.0001f), 1.0354209f / Mathf.Max(lms.y, 0.0001f), 1.087276f / Mathf.Max(lms.z, 0.0001f), 0f);'''),
0x04F0:('ColorCorrectionMath','''float luminance = wheel.y * LumG + wheel.x * LumR + wheel.z * LumB;
return new Vector4(wheel.x - luminance + wheel.w, wheel.y - luminance + wheel.w, wheel.z - luminance + wheel.w, 0f);'''),
0x04F1:('ColorCorrectionMath','''float luminance = wheel.y * LumG + wheel.x * LumR + wheel.z * LumB;
return new Vector4(1f / Mathf.Max(wheel.x - luminance + wheel.w + 1f, 0.001f), 1f / Mathf.Max(wheel.y - luminance + wheel.w + 1f, 0.001f), 1f / Mathf.Max(wheel.z - luminance + wheel.w + 1f, 0.001f), 0f);'''),
0x04F2:('ColorCorrectionMath','''float luminance = wheel.y * LumG + wheel.x * LumR + wheel.z * LumB;
return new Vector4(wheel.x - luminance + wheel.w + 1f, wheel.y - luminance + wheel.w + 1f, wheel.z - luminance + wheel.w + 1f, 0f);'''),
0x04F3:('ColorCorrectionMath','''return Mathf.Approximately(settings.Temperature, 0f)
    && Mathf.Approximately(settings.Tint, 0f)
    && Mathf.Approximately(settings.HueShift, 0f)
    && Mathf.Approximately(settings.ColorFilter.r, 1f)
    && Mathf.Approximately(settings.ColorFilter.g, 1f)
    && Mathf.Approximately(settings.ColorFilter.b, 1f)
    && settings.Lift == Vector4.zero
    && settings.GammaWheel == Vector4.zero
    && settings.Gain == Vector4.zero;'''),
0x04F4:('ColorCorrectionMath','''float X = x / y;
float Z = (1f - x - y) / y;
return new Vector3(0.7328f * X + 0.4296f - 0.1624f * Z, -0.7036f * X + 1.6975f + 0.0061f * Z, 0.003f * X + 0.0136f + 0.9834f * Z);'''),
0x0503:('ColorCorrectionProfile','return _colorFilter;'),
0x0504:('ColorCorrectionProfile','return _lift;'),
0x0505:('ColorCorrectionProfile','return _gammaWheel;'),
0x0506:('ColorCorrectionProfile','return _gain;'),
0x0507:('ColorCorrectionProfile','return new ColorCorrection(context, this);'),
0x0508:('ColorCorrectionProfile',''),
0x0509:('ColorCorrectionSettings','''return Enabled == other.Enabled && Mode == other.Mode && ReferenceEquals(Lut, other.Lut) && Curves.Equals(other.Curves)
    && Brightness.Equals(other.Brightness) && Contrast.Equals(other.Contrast) && Gamma.Equals(other.Gamma) && Saturation.Equals(other.Saturation)
    && Temperature.Equals(other.Temperature) && Tint.Equals(other.Tint) && HueShift.Equals(other.HueShift)
    && ColorFilter.Equals(other.ColorFilter) && Lift.Equals(other.Lift) && GammaWheel.Equals(other.GammaWheel) && Gain.Equals(other.Gain);'''),
0x050A:('ColorCorrectionSettings','''if (value.Mode == ECorrectionMode.Lut2D && !value.Lut)
{
    throw new InvalidOperationException("Color correction LUT is missing");
}
value.Brightness = Mathf.Clamp(value.Brightness, MinBrightness, MaxBrightness);
value.Contrast = Mathf.Clamp(value.Contrast, 0f, MaxContrast);
value.Gamma = Mathf.Clamp(value.Gamma, MinGamma, MaxGamma);
value.Saturation = Mathf.Clamp(value.Saturation, 0f, MaxSaturation);
value.Temperature = Mathf.Clamp(value.Temperature, MinTemperature, MaxTemperature);
value.Tint = Mathf.Clamp(value.Tint, MinTint, MaxTint);
value.HueShift = Mathf.Clamp(value.HueShift, MinHueShift, MaxHueShift);
value.Lift = ClampWheel(value.Lift);
value.GammaWheel = ClampWheel(value.GammaWheel);
value.Gain = ClampWheel(value.Gain);'''),
0x050B:('ColorCorrectionSettings','return new Vector4(Mathf.Clamp(value.x, MinWheel, MaxWheel), Mathf.Clamp(value.y, MinWheel, MaxWheel), Mathf.Clamp(value.z, MinWheel, MaxWheel), Mathf.Clamp(value.w, MinWheel, MaxWheel));'),
0x050C:('ColorCorrectionWheelAttribute',''),
}


def main():
    parser=argparse.ArgumentParser();parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
    for low,(name,body)in BODIES.items():
        token=0x06000000|low;text=texts[name];_,start,end=member_body(text,token)
        indent='            'if text[:start].rstrip().endswith(('get','set'))else'        '
        content=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'+('\n'+body if body else'')
        texts[name]=text[:start]+'{\n'+'\n'.join(indent+line for line in content.splitlines())+'\n'+indent[:-4]+'}'+text[end:]
    for low,(name,fields)in INITIALIZERS.items():
        text=texts[name];token=0x06000000|low;attribute=re.search(r'\[Token\(Token = "0x0*'+format(token,'X')+r'"\)\]',text)
        if attribute:
            _,start,end=member_body(text,token);rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[attribute.end():start])[1]
            text=text[:attribute.start()]+f'// Original initializer token=0x{token:08X} nativeRVA={rva}; field initializers preserve BeforeFieldInit.\n'+text[end:]
        for field,literal in fields.items():
            text,count=re.subn(r'(private static readonly int '+field+r')(?: = [^;]+)?;',lambda m:m[1]+' = Shader.PropertyToID("'+literal+'");',text)
            if count!=1:raise ValueError('Shader initializer field absent or ambiguous')
        texts[name]=text
    for name,fields in FIELD_INITIALIZERS.items():
        for field,value in fields.items():
            texts[name],count=re.subn(r'((?:private (?:readonly )?(?:float|bool|Color|AnimationCurve) )'+field+r')(?: = [^;]+)?;',lambda m:m[1]+' = '+value+';',texts[name])
            if count!=1:raise ValueError('Instance initializer field absent or ambiguous: '+field)
    texts['ColorCorrection']=texts['ColorCorrection'].replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')if'using RenderStackStructure.Utils;'not in texts['ColorCorrection']else texts['ColorCorrection']
    for name,text in texts.items():
        text=re.sub(r'^// (?:UNRECOVERED SOURCE DECLARATION|MIXED GAME SOURCE)[\s\S]*?(?=// Original Token/Address/FieldOffset)', '// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.\n// Evidence: '+PROOF+'; evidence/renderstack-leaf-accessors-recovery.json.\n',text,count=1)
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print('COLOR_GRADING_SOURCE_OK new='+str(len(BODIES)+len(INITIALIZERS))+' applied='+str(args.apply))


if __name__=='__main__':main()

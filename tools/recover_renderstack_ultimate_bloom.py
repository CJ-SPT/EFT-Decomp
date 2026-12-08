"""Install only reviewed native-backed Ultimate Bloom bodies; frozen dependencies stay linked."""
from pathlib import Path
import re
import subprocess
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
PREFIX='RenderStackStructure/ImageEffects/UltimateBloomStructure/'
SOURCES={name:PREFIX+name+'.cs'for name in ['UltimateBloom','UltimateBloomProfile','UltimateBloomSettings']}
ENUMS=[PREFIX+name+'.cs'for name in ['AnamorphicDirection','BlendMode','BloomIntensityManagement','BloomSamplingQuality','BlurSampleCount','FlareStripeType','SamplingMode','SimpleSampleCount']]
NATIVE='evidence/renderstack-ultimate-bloom-native.json'
PROOF='evidence/renderstack-ultimate-bloom-recovery.json'
INITIALIZERS={0x0159:('UltimateBloom',dict(zip(['MaskTexId','IntensityId','FlareIntensityId','ColorBufferId','FlareTextureId','AdditiveTextureId','BrightTextureId','DirtIntensityId','DirtLightIntensityId','ScreenMaxIntensityId','CurveExposureId','KId','CrossoverId','ToeId','ShoulderId','MaxValueId','ThreshholdId','OffsetInfosId','TintId'],['Shader.PropertyToID("'+s+'")'for s in ['_MaskTex','_Intensity','_FlareIntensity','_ColorBuffer','_FlareTexture','_AdditiveTexture','_brightTexture','_DirtIntensity','_DirtLightIntensity','_ScreenMaxIntensity','_CurveExposure','_K','_Crossover','_Toe','_Shoulder','_MaxValue','_Threshhold','_OffsetInfos','_Tint']])),'0x4A05450')}
FIELD_INITIALIZERS={
    'UltimateBloom':{'_temporaryRts':'new List<RTHandle>()','_mLastDownscaleCount':'5'},
    'UltimateBloomProfile':{'m_SamplingMinHeight':'400f','m_ResSamplingPixelCount':'new float[6]','m_BloomIntensity':'1f','m_BloomThreshhold':'0.5f','m_BloomThreshholdColor':'Color.white','DirtIntensity':'1f','m_DownscaleCount':'5','m_BloomIntensities':'CreateScaleValues(1f)','m_BloomColors':'CreateScaleValues(Color.white)','m_BloomUsages':'CreateScaleValues(true)','m_BloomCurve':'new DeluxeFilmicCurve()','m_AnamorphicFlareIntensity':'1f','m_AnamorphicDownscaleCount':'3','m_AnamorphicBlurPass':'2','m_AnamorphicBloomIntensities':'CreateScaleValues(1f)','m_AnamorphicBloomColors':'CreateScaleValues(Color.white)','m_AnamorphicBloomUsages':'CreateScaleValues(true)','m_AnamorphicSmallVerticalBlur':'true','m_AnamorphicScale':'3f','m_TemporalStableDownsampling':'true'},
}
BODIES={
0x0150:('UltimateBloom','''RTHandle previous = null;
for (int i = 0; i < _mUpSamples.Length; i++) _mUpSamples[i] = null;
for (int i = destinations.Length - 1; i >= 0; i--)
{
    if (m_BloomUsages[i] || !m_DirectUpsample)
    {
        RTHandle[] targets = _mUpSamples;
        float heightPower = Mathf.Pow(2f, i);
        int heightScale = heightPower >= -2147483648f && heightPower < 2147483648f ? (int)heightPower : int.MinValue;
        int height = originalHeight / heightScale;
        float widthPower = Mathf.Pow(2f, i);
        int widthScale = widthPower >= -2147483648f && widthPower < 2147483648f ? (int)widthPower : int.MinValue;
        targets[i] = GetTemporaryRT(originalWidth / widthScale, height, 0, _mFormat);
    }
    if (!m_BloomUsages[i])
    {
        if (i >= m_DownscaleCount - 1)
        {
            if (_mUpSamples[i] != null) _commandBuffer.Blit(Texture2D.blackTexture, _mUpSamples[i].Target);
        }
        else if (!m_DirectUpsample && previous != null && _mUpSamples[i] != null)
        {
            RenderSimple(previous, _mUpSamples[i], 1f / _mUpSamples[i].Width, 1f / _mUpSamples[i].Height, SimpleSampleCount.Four);
        }
    }
    else
    {
        RTHandle dimensions = sources[i];
        float horizontal = 1f / dimensions.Width;
        float vertical = 1f / dimensions.Height;
        GaussianBlurSeparate(_mDownSamples[i], _mUpSamples[i], horizontal, vertical, previous, upsamplingCount, m_BloomColors[i], m_BloomIntensities[i]);
    }
    if (m_BloomUsages[i] || !m_DirectUpsample) previous = _mUpSamples[i];
}
_mLastBloomUpsample = previous;'''),
0x0151:('UltimateBloom','''for (int i = 0; i < destinations.Length; i++) destinations[i] = null;
RTHandle previous = source;
bool curveApplied = false;
for (int i = 0; i < destinations.Length; i++)
{
    if (m_DirectDownSample && !_mBufferUsage[i]) continue;
    float heightPower = Mathf.Pow(2f, i + 1);
    int heightScale = heightPower >= -2147483648f && heightPower < 2147483648f ? (int)heightPower : int.MinValue;
    int height = source.Height / heightScale;
    float widthPower = Mathf.Pow(2f, i + 1);
    int widthScale = widthPower >= -2147483648f && widthPower < 2147483648f ? (int)widthPower : int.MinValue;
    destinations[i] = GetTemporaryRT(source.Width / widthScale, height, 0, _mFormat);
    RTHandle destination = destinations[i];
    float horizontal = 1f / previous.Width;
    float vertical = 1f / previous.Height;
    if (intensityCurve != null && !curveApplied)
    {
        intensityCurve.StoreK();
        _mSamplingMaterial.SetFloat(CurveExposureId, intensityCurve.GetExposure());
        _mSamplingMaterial.SetFloat(KId, intensityCurve.m_k);
        _mSamplingMaterial.SetFloat(CrossoverId, intensityCurve.m_CrossOverPoint);
        _mSamplingMaterial.SetVector(ToeId, intensityCurve.m_ToeCoef);
        _mSamplingMaterial.SetVector(ShoulderId, intensityCurve.m_ShoulderCoef);
        _mSamplingMaterial.SetFloat(MaxValueId, hdr ? 2f : 1f);
        horizontal = 1f / previous.Width;
        vertical = 1f / previous.Height;
        RenderSimple(previous, destination, horizontal, vertical, m_TemporalStableDownsampling ? SimpleSampleCount.ThirteenTemporalCurve : SimpleSampleCount.FourCurve);
        curveApplied = true;
    }
    else
    {
        RenderSimple(previous, destination, horizontal, vertical, m_TemporalStableDownsampling ? SimpleSampleCount.ThirteenTemporal : SimpleSampleCount.Four);
    }
    previous = destinations[i];
}'''),
0x014F:('UltimateBloom','''UltimateBloomSettings current = _value.Current;
bool smallVerticalBlur = m_AnamorphicSmallVerticalBlur;
float passes = m_AnamorphicBlurPass;
RTHandle[] targets = _mAnamorphicUpscales;
bool[] usages = m_AnamorphicBloomUsages;
float[] intensities = m_AnamorphicBloomIntensities;
Color[] colors = m_AnamorphicBloomColors;
float horizontalAxis = 1f;
float verticalAxis = 0f;
if (current.Direction == AnamorphicDirection.Vertical)
{
    horizontalAxis = 0f;
    verticalAxis = 1f;
}
for (int i = 0; i < targets.Length; i++) targets[i] = null;
RTHandle previous = null;
for (int i = targets.Length - 1; i >= 0; i--)
{
    if (sources[i] == null && m_DirectUpsample) continue;
    if (!usages[i] && m_DirectUpsample) continue;
    float heightPower = Mathf.Pow(2f, i);
    int heightScale = heightPower >= -2147483648f && heightPower < 2147483648f ? (int)heightPower : int.MinValue;
    int height = sourceHeight / heightScale;
    float widthPower = Mathf.Pow(2f, i);
    int widthScale = widthPower >= -2147483648f && widthPower < 2147483648f ? (int)widthPower : int.MinValue;
    RTHandle destination = GetTemporaryRT(sourceWidth / widthScale, height, 0, _mFormat);
    targets[i] = destination;
    float horizontalPixel = 1f / destination.Width;
    float verticalPixel = 1f / destination.Height;
    RTHandle input = sources[i];
    if (usages[i])
    {
        if (smallVerticalBlur && previous != null)
        {
            RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, 0, _mFormat);
            GaussianBlur1(previous, temporary, current.Direction == AnamorphicDirection.Vertical ? horizontalPixel : 0f, current.Direction == AnamorphicDirection.Horizontal ? verticalPixel : 0f, null, BlurSampleCount.FourSimple, Color.white, 1f);
            previous = temporary;
        }
        if (passes == 1f)
        {
            if (type == FlareStripeType.Anamorphic) GaussianBlur1(input, destination, current.Stretch * horizontalPixel * horizontalAxis, current.Stretch * verticalPixel * verticalAxis, previous, upsamplingCount, colors[i], current.AnamorphicIntensity * intensities[i]);
            else GaussianBlur2(input, destination, current.Stretch * horizontalPixel * horizontalAxis, current.Stretch * verticalPixel * verticalAxis, previous, upsamplingCount, colors[i], current.AnamorphicIntensity * intensities[i]);
        }
        else
        {
            RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, 0, _mFormat);
            bool temporaryHasResult = false;
            for (int pass = 0; pass < passes; pass++)
            {
                RTHandle additive = pass == passes - 1f ? previous : null;
                RTHandle passSource;
                RTHandle passDestination;
                float scale;
                if (pass == 0)
                {
                    passSource = input;
                    passDestination = temporary;
                    scale = 1f;
                }
                else
                {
                    horizontalPixel = 1f / destination.Width;
                    verticalPixel = 1f / destination.Height;
                    if (pass % 2 == 0)
                    {
                        passSource = destination;
                        passDestination = temporary;
                        temporaryHasResult = true;
                    }
                    else
                    {
                        passSource = temporary;
                        passDestination = destination;
                        temporaryHasResult = false;
                    }
                    scale = 1.5f;
                }
                if (type == FlareStripeType.Anamorphic) GaussianBlur1(passSource, passDestination, current.Stretch * horizontalPixel * horizontalAxis * scale, current.Stretch * verticalPixel * verticalAxis * scale, additive, upsamplingCount, colors[i], current.AnamorphicIntensity * intensities[i]);
                else GaussianBlur2(passSource, passDestination, current.Stretch * horizontalPixel * horizontalAxis * scale, current.Stretch * verticalPixel * verticalAxis * scale, additive, upsamplingCount, colors[i], current.AnamorphicIntensity * intensities[i]);
            }
            if (temporaryHasResult) DoBlit(temporary, destination);
        }
    }
    else if (previous == null)
    {
        Texture black = Texture2D.blackTexture;
        _commandBuffer.Blit(black, destination.Target);
    }
    else if (!smallVerticalBlur)
    {
        DoBlit(previous, destination);
    }
    else
    {
        GaussianBlur1(previous, destination, current.Direction == AnamorphicDirection.Vertical ? horizontalPixel : 0f, current.Direction == AnamorphicDirection.Horizontal ? verticalPixel : 0f, null, BlurSampleCount.FourSimple, Color.white, 1f);
    }
    previous = targets[i];
}
RTHandle result = null;
for (int i = 0; i < targets.Length; i++)
{
    if (targets[i] != null && result == null) result = targets[i];
}
return result;'''),
0x0145:('UltimateBloom','''if (m_BloomIntensities == null || m_BloomIntensities.Length < 8)
{
    m_BloomIntensities = new float[8];
    for (int i = 0; i < 8; i++) m_BloomIntensities[i] = 1f;
}
if (m_BloomColors == null || m_BloomColors.Length < 8)
{
    m_BloomColors = new Color[8];
    for (int i = 0; i < 8; i++) m_BloomColors[i] = Color.white;
}
if (m_BloomUsages == null || m_BloomUsages.Length < 8)
{
    m_BloomUsages = new bool[8];
    for (int i = 0; i < 8; i++) m_BloomUsages[i] = true;
}
if (m_AnamorphicBloomIntensities == null || m_AnamorphicBloomIntensities.Length < 8)
{
    m_AnamorphicBloomIntensities = new float[8];
    for (int i = 0; i < 8; i++) m_AnamorphicBloomIntensities[i] = 1f;
}
if (m_AnamorphicBloomColors == null || m_AnamorphicBloomColors.Length < 8)
{
    m_AnamorphicBloomColors = new Color[8];
    for (int i = 0; i < 8; i++) m_AnamorphicBloomColors[i] = Color.white;
}
if (m_AnamorphicBloomUsages == null || m_AnamorphicBloomUsages.Length < 8)
{
    m_AnamorphicBloomUsages = new bool[8];
    for (int i = 0; i < 8; i++) m_AnamorphicBloomUsages[i] = true;
}
if (!_mSamplingMaterial)
{
    _mDownSamples = new RTHandle[GetNeededDownsamples()];
    _mUpSamples = new RTHandle[m_DownscaleCount];
    _mAnamorphicUpscales = new RTHandle[m_AnamorphicDownscaleCount];
    _mSamplingMaterial = CreateMaterial(_profile.SamplingShader);
}
if (!_mBrightpassMaterial) _mBrightpassMaterial = CreateMaterial(_profile.BrightpassShader);
if (!_mCombineMaterial) _mCombineMaterial = CreateMaterial(_profile.CombineShader);'''),
0x0149:('UltimateBloom','''int index;
if (m_SamplingMode == SamplingMode.Fixed)
{
    switch (m_UpsamplingQuality)
    {
        case BloomSamplingQuality.VerySmallKernel: return BlurSampleCount.Nine;
        case BloomSamplingQuality.SmallKernel: return BlurSampleCount.Thirteen;
        case BloomSamplingQuality.MediumKernel: return BlurSampleCount.Seventeen;
        case BloomSamplingQuality.LargeKernel: return BlurSampleCount.TwentyThree;
        case BloomSamplingQuality.LargerKernel: return BlurSampleCount.TwentySeven;
        default: return BlurSampleCount.ThrirtyOne;
    }
}
float height = Screen.height;
index = 0;
float distance = float.MaxValue;
for (int i = 0; i < m_ResSamplingPixelCount.Length; i++)
{
    float candidate = Mathf.Abs(height - m_ResSamplingPixelCount[i]);
    if (candidate < distance)
    {
        distance = candidate;
        index = i;
    }
}
switch (index)
{
    case 0: return BlurSampleCount.Nine;
    case 1: return BlurSampleCount.Thirteen;
    case 2: return BlurSampleCount.Seventeen;
    case 3: return BlurSampleCount.TwentyThree;
    case 4: return BlurSampleCount.TwentySeven;
    default: return BlurSampleCount.ThrirtyOne;
}'''),
0x014C:('UltimateBloom','''UltimateBloomSettings current = _value.Current;
_temporaryRtIndex = 0;
_mFormat = context.Destination.format;
if (_mDownSamples != null && _mDownSamples.Length != GetNeededDownsamples()) CleanResources();
if (_mLastDownscaleCount != m_DownscaleCount || _mLastAnamorphicDownscaleCount != m_AnamorphicDownscaleCount) CleanResources();
_mLastDownscaleCount = m_DownscaleCount;
_mLastAnamorphicDownscaleCount = m_AnamorphicDownscaleCount;
CreateMaterials();
if (m_DirectDownSample || m_DirectUpsample) ComputeBufferOptimization();
if (m_SamplingMode == SamplingMode.HeightRelative) ComputeResolutionRelativeData();
RTHandle bright = GetTemporaryRT(source.width, source.height, 0, _mFormat);
if (m_IntensityManagement != BloomIntensityManagement.Threshold)
{
    m_BloomCurve.UpdateCoefficients();
    BlitOrCopy(source, bright);
}
else
{
    BrightPass(source, bright, new Vector4(current.Tint.r * current.Threshold, current.Tint.g * current.Threshold, current.Tint.b * current.Threshold, current.Tint.a * current.Threshold));
}
CachedDownsample(bright, _mDownSamples, m_IntensityManagement != BloomIntensityManagement.Threshold ? m_BloomCurve : null, true);
BlurSampleCount upsampling = GetUpsamplingSize();
CachedUpsample(_mDownSamples, _mUpSamples, source.width, source.height, upsampling);
RTHandle flare = null;
if (current.AnamorphicEnabled) flare = RenderStripe(_mDownSamples, upsampling, source.width, source.height, FlareStripeType.Anamorphic);
_mCombineMaterial.SetFloat(IntensityId, current.Intensity);
_mCombineMaterial.SetFloat(FlareIntensityId, 0.25f);
SetGlobalTexture(ColorBufferId, source);
SetGlobalTexture(FlareTextureId, flare);
SetGlobalTexture(AdditiveTextureId, _profile.DirtTexture ? _profile.DirtTexture : Texture2D.whiteTexture);
SetGlobalTexture(BrightTextureId, bright);
_mCombineMaterial.SetFloat(DirtIntensityId, current.DirtIntensity);
_mCombineMaterial.SetFloat(DirtLightIntensityId, current.DirtLightIntensity);
if (m_BlendMode == BlendMode.SCREEN) _mCombineMaterial.SetFloat(ScreenMaxIntensityId, m_ScreenMaxIntensity);
if (_mLastBloomUpsample == null)
{
    _commandBuffer.Blit(source, destination);
}
else
{
    _commandBuffer.Blit(_mLastBloomUpsample.Target, destination, _mCombineMaterial, m_InvertImage ? 1 : 0);
}
ReleaseTemporaryRTs();
return RenderResult.Execute;'''),
0x0152:('UltimateBloom','''_mBrightpassMaterial.SetTexture(MaskTexId, Texture2D.whiteTexture);
_commandBuffer.SetGlobalVector(ThreshholdId, treshold);
_commandBuffer.Blit(source, destination.Target, _mBrightpassMaterial, 0);'''),
0x0153:('UltimateBloom','''_commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
switch (sampleCount)
{
    case SimpleSampleCount.Four: _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 0); break;
    case SimpleSampleCount.Nine: _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 1); break;
    case SimpleSampleCount.FourCurve: _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 5); break;
    case SimpleSampleCount.ThirteenTemporal: _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 11); break;
    case SimpleSampleCount.ThirteenTemporalCurve: _commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, 12); break;
}'''),
0x0154:('UltimateBloom','''int pass = GetPassFromSamples(sampleCount);
SetGlobalTexture(AdditiveTextureId, additiveTexture);
_commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
_commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
_commandBuffer.SetGlobalFloat(IntensityId, intensity);
_commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, pass);'''),
0x0155:('UltimateBloom','''RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, destination.Depth, destination.Format);
int pass = GetPassFromSamples(sampleCount);
SetGlobalTexture(AdditiveTextureId, additiveTexture);
_commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
_commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
_commandBuffer.SetGlobalFloat(IntensityId, intensity);
_commandBuffer.Blit(source.Target, temporary.Target, _mSamplingMaterial, pass);
SetGlobalTexture(AdditiveTextureId, temporary);
_commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(-horizontalBlur, verticalBlur, 0f, 0f));
_commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
_commandBuffer.SetGlobalFloat(IntensityId, intensity);
_commandBuffer.Blit(source.Target, destination.Target, _mSamplingMaterial, pass);'''),
0x0156:('UltimateBloom','''RTHandle temporary = GetTemporaryRT(destination.Width, destination.Height, destination.Depth, destination.Format);
int pass = GetPassFromSamples(sampleCount);
SetGlobalTexture(AdditiveTextureId, Texture2D.blackTexture);
_commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(0f, verticalBlur, 0f, 0f));
_commandBuffer.SetGlobalVector(TintId, new Vector4(tint.r, tint.g, tint.b, tint.a));
_commandBuffer.SetGlobalFloat(IntensityId, intensity);
_commandBuffer.Blit(source.Target, temporary.Target, _mSamplingMaterial, pass);
SetGlobalTexture(AdditiveTextureId, additiveTexture);
_commandBuffer.SetGlobalVector(OffsetInfosId, new Vector4(horizontalBlur, 0f, 1f / destination.Width, 1f / destination.Height));
_commandBuffer.SetGlobalVector(TintId, new Vector4(1f, 1f, 1f, 1f));
_commandBuffer.SetGlobalFloat(IntensityId, 1f);
_commandBuffer.Blit(temporary.Target, destination.Target, _mSamplingMaterial, pass);'''),
0x0110:('UltimateBloom','''width = Mathf.Max(1, width);
height = Mathf.Max(1, height);
if (_temporaryRtIndex == _temporaryRts.Count)
{
    int id = Shader.PropertyToID(string.Format("_UltimateBloom_Temporary{0}", _temporaryRtIndex));
    _temporaryRts.Add(new RTHandle(id, width, height, depth, format));
}
RTHandle result = _temporaryRts[_temporaryRtIndex];
if (result.Width != width || result.Height != height || result.Depth != depth || result.Format != format)
{
    result = new RTHandle(result.Id, width, height, depth, format);
    _temporaryRts[_temporaryRtIndex] = result;
}
_temporaryRtIndex = unchecked(_temporaryRtIndex + 1);
_commandBuffer.GetTemporaryRT(result.Id, width, height, depth, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
return result;'''),
0x0111:('UltimateBloom','''for (int i = _temporaryRtIndex - 1; i >= 0; i--)
{
    _commandBuffer.ReleaseTemporaryRT(_temporaryRts[i].Id);
}'''),
0x0112:('UltimateBloom','''CommandBuffer command = _commandBuffer;
RenderTargetIdentifier target = texture != null ? texture.Target : Texture2D.blackTexture;
command.SetGlobalTexture(nameId, target, RenderTextureSubElement.Default);'''),
0x0113:('UltimateBloom','''CommandBuffer command = _commandBuffer;
command.SetGlobalTexture(nameId, texture ? texture : Texture2D.blackTexture, RenderTextureSubElement.Default);'''),
0x0114:('UltimateBloom','return _value.Current.Enabled;'),
0x0115:('UltimateBloom','''UltimateBloomSettings baseline = _value.Baseline;
baseline.Enabled = value;
_value.Baseline = baseline;'''),
0x0142:('UltimateBloom','''_profile = profile;
UltimateBloomSettings initial = new UltimateBloomSettings
{
    Enabled = profile.IsEnabled,
    Intensity = profile.m_BloomIntensity,
    Threshold = profile.m_BloomThreshhold,
    Tint = profile.m_BloomThreshholdColor,
    AnamorphicEnabled = profile.m_UseAnamorphicFlare,
    AnamorphicIntensity = profile.m_AnamorphicFlareIntensity,
    Direction = profile.m_AnamorphicDirection,
    Stretch = profile.m_AnamorphicScale,
    DirtIntensity = profile.DirtIntensity,
    DirtLightIntensity = profile.DirtLightIntensity,
};
_value = new VolumeValue<UltimateBloomSettings>(initial, _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<UltimateBloomSettings>.Normalizer(UltimateBloomSettings.Normalize));
m_SamplingMinHeight = profile.m_SamplingMinHeight;
m_ResSamplingPixelCount = profile.m_ResSamplingPixelCount;
m_SamplingMode = profile.m_SamplingMode;
m_BlendMode = profile.m_BlendMode;
m_ScreenMaxIntensity = profile.m_ScreenMaxIntensity;
m_DownscaleCount = profile.m_DownscaleCount;
m_IntensityManagement = profile.m_IntensityManagement;
m_BloomIntensities = profile.m_BloomIntensities;
m_BloomColors = profile.m_BloomColors;
m_BloomUsages = profile.m_BloomUsages;
m_BloomCurve = profile.m_BloomCurve;
m_AnamorphicDownscaleCount = profile.m_AnamorphicDownscaleCount;
m_AnamorphicBlurPass = profile.m_AnamorphicBlurPass;
m_AnamorphicBloomIntensities = profile.m_AnamorphicBloomIntensities;
m_AnamorphicBloomColors = profile.m_AnamorphicBloomColors;
m_AnamorphicBloomUsages = profile.m_AnamorphicBloomUsages;
m_AnamorphicSmallVerticalBlur = profile.m_AnamorphicSmallVerticalBlur;
m_UpsamplingQuality = profile.m_UpsamplingQuality;
m_TemporalStableDownsampling = profile.m_TemporalStableDownsampling;
m_DirectDownSample = profile.m_DirectDownSample;
m_DirectUpsample = profile.m_DirectUpsample;
m_InvertImage = profile.m_InvertImage;'''),
0x0143:('UltimateBloom','''_value.Dispose();
CleanResources();'''),
0x0144:('UltimateBloom','''_commandBuffer = context.CommandBuffer;
return OnRenderImageInternal(context.Source, context.Destination, context);'''),
0x0146:('UltimateBloom','''RenderStackUtils.SafeDestroy(_mSamplingMaterial);
_mSamplingMaterial = null;
RenderStackUtils.SafeDestroy(_mCombineMaterial);
_mCombineMaterial = null;
RenderStackUtils.SafeDestroy(_mBrightpassMaterial);
_mBrightpassMaterial = null;'''),
0x0147:('UltimateBloom','''UltimateBloomSettings current = _value.Current;
return Mathf.Max(0, Mathf.Max(m_DownscaleCount, current.AnamorphicEnabled ? m_AnamorphicDownscaleCount : 0));'''),
0x0148:('UltimateBloom','''UltimateBloomSettings current = _value.Current;
if (_mBufferUsage == null)
{
    _mBufferUsage = new bool[_mDownSamples.Length];
}
if (_mBufferUsage.Length != _mDownSamples.Length)
{
    _mBufferUsage = new bool[_mDownSamples.Length];
}
for (int i = 0; i < _mBufferUsage.Length; i++)
{
    _mBufferUsage[i] = false;
}
for (int i = 0; i < _mBufferUsage.Length; i++)
{
    _mBufferUsage[i] = m_BloomUsages[i] || _mBufferUsage[i];
}
if (current.AnamorphicEnabled)
{
    for (int i = 0; i < _mBufferUsage.Length; i++)
    {
        _mBufferUsage[i] = m_AnamorphicBloomUsages[i] || _mBufferUsage[i];
    }
}'''),
0x014A:('UltimateBloom','''float height = m_SamplingMinHeight;
float sampleCount = 9f;
for (int i = 0; i < m_ResSamplingPixelCount.Length; i++)
{
    m_ResSamplingPixelCount[i] = height;
    float next = sampleCount + 4f;
    height *= next / sampleCount;
    sampleCount = next;
}'''),
0x014B:('UltimateBloom','_commandBuffer.Blit(source, destination.Target);'),
0x014D:('UltimateBloom','_commandBuffer.Blit(source, destination.Target);'),
0x014E:('UltimateBloom','_commandBuffer.Blit(source.Target, destination.Target);'),
0x0157:('UltimateBloom','''switch (sampleCount)
{
    case BlurSampleCount.Nine: return 4;
    case BlurSampleCount.Seventeen: return 3;
    case BlurSampleCount.NineCurve: return 6;
    case BlurSampleCount.FourSimple: return 7;
    case BlurSampleCount.Thirteen: return 8;
    case BlurSampleCount.TwentyThree: return 9;
    case BlurSampleCount.TwentySeven: return 10;
    default: return 2;
}'''),
0x0158:('UltimateBloom','return new Material(shader) { hideFlags = HideFlags.HideAndDontSave };'),
0x015A:('UltimateBloom','''Id = id;
Width = width;
Height = height;
Depth = depth;
Format = format;
Target = new RenderTargetIdentifier(id);'''),
0x015B:('UltimateBloomProfile','return new UltimateBloom(context, this);'),
0x015C:('UltimateBloomProfile','''T[] values = new T[ScaleCount];
for (int i = 0; i < values.Length; i++)
{
    values[i] = value;
}
return values;'''),
0x015D:('UltimateBloomProfile',''),
0x015E:('UltimateBloomSettings','''return Enabled == other.Enabled
    && Intensity.Equals(other.Intensity)
    && Threshold.Equals(other.Threshold)
    && Tint.Equals(other.Tint)
    && AnamorphicEnabled == other.AnamorphicEnabled
    && AnamorphicIntensity.Equals(other.AnamorphicIntensity)
    && Direction == other.Direction
    && Stretch.Equals(other.Stretch)
    && DirtIntensity.Equals(other.DirtIntensity)
    && DirtLightIntensity.Equals(other.DirtLightIntensity);'''),
0x015F:('UltimateBloomSettings','''value.Intensity = Mathf.Max(0f, value.Intensity);
value.Threshold = Mathf.Max(0f, value.Threshold);
value.Tint.r = Mathf.Max(0f, value.Tint.r);
value.Tint.g = Mathf.Max(0f, value.Tint.g);
value.Tint.b = Mathf.Max(0f, value.Tint.b);
value.Tint.a = 1f;
value.AnamorphicIntensity = Mathf.Max(0f, value.AnamorphicIntensity);
value.Stretch = Mathf.Max(0f, value.Stretch);
value.DirtIntensity = Mathf.Max(value.DirtIntensity, 0f);
value.DirtLightIntensity = Mathf.Max(value.DirtLightIntensity, 0f);'''),
}
for low,field in [(0x0119,'m_ResSamplingPixelCount'),(0x0125,'m_BloomIntensities'),(0x0127,'m_BloomColors'),(0x0129,'m_BloomUsages'),(0x012B,'m_BloomCurve'),(0x0131,'m_AnamorphicBloomIntensities'),(0x0133,'m_AnamorphicBloomColors'),(0x0135,'m_AnamorphicBloomUsages')]:
    BODIES[low]=('UltimateBloom','this.'+field+'__BackingField = value;')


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
            if len(re.findall(pattern,text))!=1:raise ValueError('Original instance initializer field declaration changed '+field)
            text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        if name=='UltimateBloom'and'using RenderStackStructure.Utils;'not in text:text=text.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
        text=text[text.index('using '):]
        text='// NATIVE-BACKED GAME SOURCE. Ultimate Bloom; original reviewed leaves retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n'+text
        path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    subprocess.run(['dotnet','tool','run','csharpier','format']+[str(ROOT/'src/RenderStack'/relative)for relative in SOURCES.values()],cwd=ROOT,check=True)


if __name__=='__main__':apply()

"""Install native-backed Digital Glitch bodies, preserving prior leaf ownership."""
from pathlib import Path
import re
import subprocess
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
PREFIX='RenderStackStructure/ImageEffects/DigitalGlitchStructure/'
SOURCES={name:PREFIX+name+'.cs'for name in ['DigitalGlitch','DigitalGlitchIds','DigitalGlitchProfile','DigitalGlitchUtils']}
NATIVE='evidence/renderstack-digital-glitch-native.json'
PROOF='evidence/renderstack-digital-glitch-recovery.json'
INITIALIZERS={0x0420:('DigitalGlitchIds',dict(zip(['BlurIntensityId','BlurProgressId','BlurStrengthId','BlurQualityId','PixelationIntensityId','PixelationProgressId','PixelationStrengthId','OverlayIntensityId','OverlayAlphaId','OverlayBackgroundColorId','OverlayStrengthId','OverlayProgressId','OverlayAtlasId','OverlayAtlasEnabledId','OverlayAtlasContrastId','OverlayAtlasFrameId','BlurTexId','SkipBlurId'],['_BlurIntensity','_BlurProgress','_BlurStrength','_BlurQuality','_PixelationIntensity','_PixelationProgress','_PixelationStrength','_OverlayIntensity','_OverlayAlpha','_OverlayBackgroundColor','_OverlayStrength','_OverlayProgress','_OverlayAtlas','_OverlayAtlasEnabled','_OverlayAtlasContrast','_OverlayAtlasFrame','_BlurTex','_SkipBlur'])),'0x4A974A0')}
FIELD_INITIALIZERS={
    'DigitalGlitch':{'_appliedBlurQuality':'-1'},
    'DigitalGlitchProfile':{'_blurIntensity':'1f','_blurDuration':'0.6f','_blurFadeInTime':'0.2f','_blurSpeed':'1f','_blurStrength':'22f','_blurQuality':'4','_pixelationIntensity':'1f','_pixelationDuration':'0.25f','_pixelationFadeInTime':'0.1f','_pixelationSpeed':'1f','_pixelationStrength':'64f','_overlayIntensity':'1f','_overlayDuration':'2f','_overlayFadeInTime':'0.2f','_overlaySpeed':'1f','_overlayStrength':'1f','_overlayAlpha':'1f','overlayBackgroundColor':'new Color(0f, 0f, 0f, 0.95f)','_overlayAtlasFrameRate':'12f','_overlayAtlasSeed':'12345','_overlayAtlasRandomize':'true','_overlayAtlasContrast':'0.75f'},
}
BODIES={
0x0411:('DigitalGlitch','''IsEnabled = profile.IsEnabled;
_profile = profile;
_material = new Material(_profile.Shader);'''),
0x0412:('DigitalGlitch','RenderStackUtils.SafeDestroy(_material);'),
0x0413:('DigitalGlitch','''if (!IsEnabled) return RenderResult.Skip;
GetActiveStages(out bool hasBlur, out bool hasPixelation, out bool hasOverlay);
float elapsed = Mathf.Max(0f, Time.unscaledTime - _startTime);
float duration = CalculateSequentialPlaybackDuration(hasBlur, hasPixelation, hasOverlay);
if (_profile.AutoDisableOnComplete && duration != float.PositiveInfinity && elapsed >= duration)
{
    CompletePlayback();
    return RenderResult.Skip;
}
EvaluateSequentialStageProgress(elapsed, hasBlur, hasPixelation, hasOverlay, out float blurProgress, out float pixelationProgress, out float overlayProgress);
ApplySettings(_profile, elapsed, hasBlur, hasPixelation, blurProgress, pixelationProgress, overlayProgress);
float blurBlend = Mathf.Clamp01(blurProgress * _profile.BlurIntensity);
float pixelationBlend = Mathf.Clamp01(pixelationProgress * _profile.PixelationIntensity);
bool useBlur = hasBlur && blurBlend > 0.0001f && !(pixelationBlend >= DigitalGlitchIds.SKIP_BLUR_PIXELATION_BLEND_THRESHOLD);
_material.SetFloat(DigitalGlitchIds.SkipBlurId, useBlur ? 0f : 1f);
RenderTexture first = null;
RenderTexture second = null;
try
{
    if (useBlur)
    {
        int width = Mathf.Max(1, context.Source.width / DigitalGlitchIds.BLUR_DOWNSAMPLE);
        int height = Mathf.Max(1, context.Source.height / DigitalGlitchIds.BLUR_DOWNSAMPLE);
        first = RenderTexture.GetTemporary(width, height, 0, context.Source.format, RenderTextureReadWrite.Default, 1);
        second = RenderTexture.GetTemporary(width, height, 0, context.Source.format, RenderTextureReadWrite.Default, 1);
        first.filterMode = FilterMode.Bilinear;
        second.filterMode = FilterMode.Bilinear;
        first.wrapMode = TextureWrapMode.Clamp;
        second.wrapMode = TextureWrapMode.Clamp;
        context.CommandBuffer.Blit(context.Source, first, _material, DigitalGlitchIds.PASS_DOWNSAMPLE_4);
        context.CommandBuffer.Blit(first, second, _material, DigitalGlitchIds.PASS_QUARTER_KAWASE);
        _material.SetTexture(DigitalGlitchIds.BlurTexId, second);
    }
    context.CommandBuffer.Blit(context.Source, context.Destination, _material, DigitalGlitchIds.PASS_COMPOSITE);
    return RenderResult.Execute;
}
finally
{
    if (first) RenderTexture.ReleaseTemporary(first);
    if (second) RenderTexture.ReleaseTemporary(second);
}'''),
0x0414:('DigitalGlitch','StartPlayback(true);'),
0x0415:('DigitalGlitch','''_isPlaying = false;
_completionSent = false;
IsEnabled = false;
if (invokeStoppedEvent) m_Stopped?.Invoke();'''),
0x0416:('DigitalGlitch','''_isPlaying = true;
_completionSent = false;
_startTime = Time.unscaledTime;
IsEnabled = true;
if (invokeStartedEvent) m_Started?.Invoke();'''),
0x0417:('DigitalGlitch','''if (_completionSent) return;
_isPlaying = false;
_completionSent = true;
m_Completed?.Invoke();'''),
0x0418:('DigitalGlitch','''int quality = Mathf.Clamp(profile.BlurQuality, 1, 4);
_material.SetFloat(DigitalGlitchIds.BlurIntensityId, profile.BlurIntensity);
_material.SetFloat(DigitalGlitchIds.BlurProgressId, blurProgress);
_material.SetFloat(DigitalGlitchIds.BlurStrengthId, profile.BlurStrength);
_material.SetFloat(DigitalGlitchIds.BlurQualityId, quality);
ApplyBlurQualityKeyword(quality);
_material.SetFloat(DigitalGlitchIds.PixelationIntensityId, profile.PixelationIntensity);
_material.SetFloat(DigitalGlitchIds.PixelationProgressId, pixelationProgress);
_material.SetFloat(DigitalGlitchIds.PixelationStrengthId, Mathf.Max(1f, profile.PixelationStrength));
_material.SetFloat(DigitalGlitchIds.OverlayIntensityId, profile.OverlayIntensity);
_material.SetFloat(DigitalGlitchIds.OverlayProgressId, overlayProgress);
_material.SetFloat(DigitalGlitchIds.OverlayStrengthId, Mathf.Max(0f, profile.OverlayStrength));
_material.SetFloat(DigitalGlitchIds.OverlayAlphaId, Mathf.Clamp01(profile.OverlayAlpha));
_material.SetColor(DigitalGlitchIds.OverlayBackgroundColorId, profile.OverlayBackgroundColor);
ApplyOverlayAtlasSettings(profile, elapsed, hasBlur, hasPixelation);'''),
0x0419:('DigitalGlitch','''blurQuality = Mathf.Clamp(blurQuality, 1, 4);
if (_appliedBlurQuality == blurQuality) return;
if (_appliedBlurQuality >= 1 && _appliedBlurQuality <= 4)
{
    string keyword = DigitalGlitchUtils.GetBlurQualityKeyword(_appliedBlurQuality);
    _material.DisableKeyword(keyword);
}
string nextKeyword = DigitalGlitchUtils.GetBlurQualityKeyword(blurQuality);
_material.EnableKeyword(nextKeyword);
_appliedBlurQuality = blurQuality;'''),
0x041A:('DigitalGlitch','''hasBlur = _profile.BlurIntensity > 0f && _profile.BlurStrength > 0f;
hasPixelation = _profile.PixelationIntensity > 0f && _profile.PixelationStrength > 1f;
hasOverlay = _profile.OverlayIntensity > 0f && _profile.OverlayStrength > 0f && _profile.OverlayAlpha > 0f && _profile.OverlayAtlas;'''),
0x041B:('DigitalGlitch','''blurProgress = 0f;
pixelationProgress = 0f;
overlayProgress = 0f;
float cursor = 0f;
if (hasBlur)
{
    float start = cursor + _profile.BlurStartTime;
    blurProgress = DigitalGlitchUtils.EvaluateStageProgress(elapsed, start, _profile.BlurDuration, _profile.BlurFadeInTime, _profile.BlurSpeed);
    cursor = DigitalGlitchUtils.CalculateStageEndTime(start, _profile.BlurDuration, _profile.BlurSpeed);
}
if (hasPixelation)
{
    float start = cursor + _profile.PixelationStartTime;
    pixelationProgress = DigitalGlitchUtils.EvaluateStageProgress(elapsed, start, _profile.PixelationDuration, _profile.PixelationFadeInTime, _profile.PixelationSpeed);
    cursor = DigitalGlitchUtils.CalculateStageEndTime(start, _profile.PixelationDuration, _profile.PixelationSpeed);
}
if (hasOverlay)
{
    float start = cursor + _profile.OverlayStartTime;
    overlayProgress = DigitalGlitchUtils.EvaluateStageProgress(elapsed, start, _profile.OverlayDuration, _profile.OverlayFadeInTime, _profile.OverlaySpeed);
}'''),
0x041C:('DigitalGlitch','''float cursor = 0f;
if (hasBlur) cursor = DigitalGlitchUtils.CalculateStageEndTime(cursor + Mathf.Max(0f, _profile.BlurStartTime), _profile.BlurDuration, _profile.BlurSpeed);
if (hasPixelation) cursor = DigitalGlitchUtils.CalculateStageEndTime(cursor + Mathf.Max(0f, _profile.PixelationStartTime), _profile.PixelationDuration, _profile.PixelationSpeed);
if (hasOverlay) cursor = DigitalGlitchUtils.CalculateStageEndTime(cursor + Mathf.Max(0f, _profile.OverlayStartTime), _profile.OverlayDuration, _profile.OverlaySpeed);
return cursor;'''),
0x041D:('DigitalGlitch','''Texture2D atlas = profile.OverlayAtlas;
bool enabled = atlas;
_material.SetTexture(DigitalGlitchIds.OverlayAtlasId, atlas);
_material.SetFloat(DigitalGlitchIds.OverlayAtlasEnabledId, enabled ? 1f : 0f);
_material.SetFloat(DigitalGlitchIds.OverlayAtlasContrastId, profile.OverlayAtlasContrast);
int cell = 0;
if (enabled)
{
    float start = CalculateOverlayAbsoluteStartTime(hasBlur, hasPixelation);
    float localTime = Mathf.Max(0f, elapsed - start);
    float stageTime = localTime * Mathf.Max(0f, profile.OverlaySpeed);
    float rate = profile.OverlayAtlasFrameRate;
    int frame = 0;
    if (!(rate <= 0.0001f)) frame = Mathf.FloorToInt(rate * stageTime);
    cell = profile.OverlayAtlasRandomize ? DigitalGlitchUtils.HashToAtlasCell(frame, profile.OverlayAtlasSeed) : DigitalGlitchUtils.PositiveModulo(frame, DigitalGlitchIds.OVERLAY_ATLAS_FRAME_COUNT);
}
_material.SetVector(DigitalGlitchIds.OverlayAtlasFrameId, new Vector4(cell % 4, 3 - cell / 4, 0.25f, 0.25f));'''),
0x041E:('DigitalGlitch','''float cursor = 0f;
if (hasBlur) cursor = DigitalGlitchUtils.CalculateStageEndTime(cursor + Mathf.Max(0f, _profile.BlurStartTime), _profile.BlurDuration, _profile.BlurSpeed);
if (hasPixelation) cursor = DigitalGlitchUtils.CalculateStageEndTime(cursor + Mathf.Max(0f, _profile.PixelationStartTime), _profile.PixelationDuration, _profile.PixelationSpeed);
return cursor + Mathf.Max(0f, _profile.OverlayStartTime);'''),
0x041F:('DigitalGlitchIds',''),
0x0437:('DigitalGlitchProfile','return overlayBackgroundColor;'),
0x043D:('DigitalGlitchProfile','return new DigitalGlitch(this);'),
0x043E:('DigitalGlitchProfile',''),
0x043F:('DigitalGlitchUtils','''switch (quality)
{
    case 1: return DigitalGlitchIds.BLUR_QUALITY_1_KEYWORD;
    case 3: return DigitalGlitchIds.BLUR_QUALITY_3_KEYWORD;
    case 4: return DigitalGlitchIds.BLUR_QUALITY_4_KEYWORD;
    default: return DigitalGlitchIds.BLUR_QUALITY_2_KEYWORD;
}'''),
0x0440:('DigitalGlitchUtils','''unchecked
{
    uint input = (uint)frame;
    uint hash = input ^ ((uint)seed + (input << 6) + (input >> 2) + 0x9E3779B9u);
    hash = (hash ^ (hash >> 16)) * 0x7FEB352Du;
    hash = (hash ^ (hash >> 15)) * 0x846CA68Bu;
    return (int)((hash ^ (hash >> 16)) & 15u);
}'''),
0x0441:('DigitalGlitchUtils','''int result = value % modulo;
return result < 0 ? unchecked(result + modulo) : result;'''),
0x0442:('DigitalGlitchUtils','''if (speed <= 0.0001f) return 0f;
float stageDuration = Mathf.Max(0.001f, duration);
float localTime = Mathf.Max(0f, elapsed - Mathf.Max(0f, startTime)) * speed;
if (localTime <= 0f) return 0f;
if (localTime >= stageDuration) return 1f;
float fade = Mathf.Min(Mathf.Max(0f, fadeInTime), stageDuration);
if (fade <= 0.0001f) return 1f;
return Smooth01(Mathf.Clamp01(localTime / fade));'''),
0x0443:('DigitalGlitchUtils','''if (speed <= 0.0001f) return float.PositiveInfinity;
return Mathf.Max(0f, startTime) + Mathf.Max(0.001f, duration) / speed;'''),
0x0444:('DigitalGlitchUtils','''value = Mathf.Clamp01(value);
return (3f - (value + value)) * (value * value);'''),
0x0445:('DigitalGlitchUtils',''),
}
for low,event,remove in [(0x0409,'Started',False),(0x040A,'Started',True),(0x040B,'Completed',False),(0x040C,'Completed',True),(0x040D,'Stopped',False),(0x040E,'Stopped',True)]:
    field='m_'+event
    BODIES[low]=('DigitalGlitch',f'''Action previous = {field};
Action observed;
do
{{
    observed = previous;
    Action next = (Action)Delegate.{'Remove'if remove else'Combine'}(observed, value);
    previous = Interlocked.CompareExchange(ref {field}, next, observed);
}} while (!ReferenceEquals(previous, observed));''')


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
            for field,literal in fields.items():
                pattern=r'(public static readonly int '+re.escape(field)+r')(?: = [^;]+)?;'
                if len(re.findall(pattern,text))!=1:raise ValueError('Original shader field declaration changed')
                text=re.sub(pattern,lambda m:m[1]+' = Shader.PropertyToID("'+literal+'");',text)
        for field,expression in FIELD_INITIALIZERS.get(name,{}).items():
            pattern=r'((?:private|public) (?:readonly )?(?:[\w<>\[\]]+) '+re.escape(field)+r')(?: = [^;]+)?;'
            if len(re.findall(pattern,text))!=1:raise ValueError('Original instance initializer declaration changed '+field)
            text=re.sub(pattern,lambda m:m[1]+' = '+expression+';',text)
        if name=='DigitalGlitch':
            if 'using System.Threading;'not in text:text=text.replace('using System;','using System;\nusing System.Threading;')
            if 'using UnityEngine.Rendering;'not in text:text=text.replace('using UnityEngine;','using UnityEngine;\nusing UnityEngine.Rendering;\nusing RenderStackStructure.Utils;')
        if name=='DigitalGlitchIds'and'using UnityEngine;'not in text:text=text.replace('using System;','using System;\nusing UnityEngine;')
        if name=='DigitalGlitchUtils'and'using UnityEngine;'not in text:text=text.replace('using System;','using System;\nusing UnityEngine;')
        text=text[text.index('using '):]
        text='// NATIVE-BACKED GAME SOURCE. Digital Glitch; prior reviewed leaf bodies retained.\n// Evidence: '+PROOF+'; '+NATIVE+'.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n'+text
        path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    subprocess.run(['dotnet','tool','run','csharpier','format']+[str(ROOT/'src/RenderStack'/relative)for relative in SOURCES.values()],cwd=ROOT,check=True)


if __name__=='__main__':apply()

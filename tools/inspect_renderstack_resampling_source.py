"""Install only reviewed native-backed resampling bodies; preserve prior leaf text."""
from pathlib import Path
import re
from recover_renderstack_volumes import member_body

ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-resampling-native.json'
PROOF='evidence/renderstack-resampling-recovery.json'
SOURCES={
    'FastApproximateAntialiasing':'RenderStackStructure/FXAA/FastApproximateAntialiasing.cs',
    'FastApproximateAntialiasingSettings':'RenderStackStructure/FXAA/FastApproximateAntialiasingSettings.cs',
    'SuperSamplingHelper':'RenderStackStructure/SuperSampling/SuperSamplingHelper.cs',
    'SuperSamplingSettings':'RenderStackStructure/SuperSampling/SuperSamplingSettings.cs',
    'SuperSamplingUpscaler':'RenderStackStructure/SuperSampling/SuperSamplingUpscaler.cs',
    'UpscalerInput':'RenderStackStructure/UpscalerInput.cs',
}
BODIES={
0x0092:('UpscalerInput','''if (!ReferenceEquals(camera.targetTexture, input))
{
    commandBuffer.Blit(BuiltinRenderTextureType.CameraTarget, input);
}'''),
0x1778:('SuperSamplingHelper','return new Vector2Int(Mathf.FloorToInt(size.x * scale), Mathf.FloorToInt(size.y * scale));'),
0x1779:('SuperSamplingHelper','''return mode switch
{
    ESuperSamplingMode.DownX05 => Mathf.Sqrt(0.5f),
    ESuperSamplingMode.DownX075 => Mathf.Sqrt(0.75f),
    ESuperSamplingMode.SuperX2 => Mathf.Sqrt(2f),
    ESuperSamplingMode.SuperX4 => 2f,
    _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
};'''),
0x177E:('SuperSamplingSettings','return new SuperSamplingUpscaler(this, context);'),
0x177F:('SuperSamplingSettings',''),
0x1782:('SuperSamplingUpscaler','return DepthTextureMode.None;'),
0x1783:('SuperSamplingUpscaler','return _superSamplingSettings.InjectionPoint;'),
0x1784:('SuperSamplingUpscaler','''_superSamplingSettings = superSamplingSettings;
_currentSuperSamplingMode = _superSamplingSettings.SuperSamplingMode;
_featureContext = featureContext;
_camera = featureContext.Camera;
_material = new Material(superSamplingSettings.BicubicSamplingShader);
_superSamplingBuffer = new CommandBuffer { name = "SuperSampling" };
Vector2Int size = GetNewSize(_superSamplingSettings.SuperSamplingMode, featureContext);
LowResTarget__BackingField = new DynamicRenderTarget("SuperSampling Source Target", featureContext.TargetFormat, size);
HighResTarget__BackingField = new DynamicRenderTarget("SuperSampling Destination Target", featureContext.TargetFormat, featureContext.ScreenSize);
_featureContext.AddCommandBuffer(superSamplingSettings.InjectionPoint, _superSamplingBuffer);
_previousSize = size;
UpdateResampledBuffers();'''),
0x1785:('SuperSamplingUpscaler',''),
0x1786:('SuperSamplingUpscaler','''_superSamplingBuffer.Clear();
_currentSuperSamplingMode = _superSamplingSettings.SuperSamplingMode;
Vector2Int size = GetNewSize(_currentSuperSamplingMode, featureContext);
if (IsNeedToRecreate(size))
{
    LowResTarget.ReCreate(size);
    UpdateResampledBuffers();
    _previousSize = size;
}
UpscalerInput.Capture(_superSamplingBuffer, _camera, LowResTarget);
Resample(LowResTarget, HighResTarget, _material);'''),
0x1787:('SuperSamplingUpscaler','''_featureContext.RemoveCommandBuffer(_superSamplingSettings.InjectionPoint, _superSamplingBuffer);
LowResTarget?.Release();
HighResTarget?.Release();
_superSamplingBuffer?.Dispose();
RemoveResampledBuffers();
RenderStackStructure.Utils.RenderStackUtils.SafeDestroy(_material);'''),
0x1788:('SuperSamplingUpscaler','''_currentSuperSamplingMode = _superSamplingSettings.SuperSamplingMode;
Vector2Int size = GetNewSize(_currentSuperSamplingMode, _featureContext);
LowResTarget.ReCreate(size);
HighResTarget.ReCreate(newSize);
_previousSize = size;
UpdateResampledBuffers();'''),
0x1789:('SuperSamplingUpscaler','''switch (_currentSuperSamplingMode)
{
    case ESuperSamplingMode.DownX05:
    case ESuperSamplingMode.DownX075:
        Downscale(source, destination, material);
        break;
    case ESuperSamplingMode.SuperX2:
    case ESuperSamplingMode.SuperX4:
        Upscale(source, destination, material);
        break;
    default:
        throw new ArgumentOutOfRangeException();
}'''),
0x178A:('SuperSamplingUpscaler','''if (_cmdBufAfterForwardOpaque != null)
{
    _cmdBufAfterForwardOpaque.Clear();
    _cmdBufAfterForwardOpaque.SetRenderTarget(destination);
    _cmdBufAfterForwardOpaque.SetGlobalTexture(MainTexId, BuiltinRenderTextureType.CameraTarget);
    _cmdBufAfterForwardOpaque.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
}
if (_cmdBufAfterForwardAlpha != null)
{
    _cmdBufAfterForwardAlpha.Clear();
    _cmdBufAfterForwardAlpha.SetRenderTarget(destination);
    _cmdBufAfterForwardAlpha.SetGlobalTexture(MainTexId, BuiltinRenderTextureType.CameraTarget);
    _cmdBufAfterForwardAlpha.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
}
if (_superSamplingBuffer != null)
{
    _superSamplingBuffer.SetRenderTarget(destination);
    _superSamplingBuffer.SetGlobalTexture(MainTexId, source);
    _superSamplingBuffer.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
}'''),
0x178B:('SuperSamplingUpscaler','''if (_superSamplingBuffer != null)
{
    _superSamplingBuffer.SetRenderTarget(destination);
    _superSamplingBuffer.SetGlobalTexture(MainTexId, source);
    _superSamplingBuffer.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, null);
}'''),
0x178C:('SuperSamplingUpscaler','return size != _previousSize;'),
0x178D:('SuperSamplingUpscaler','''if (_currentSuperSamplingMode == ESuperSamplingMode.SuperX2 || _currentSuperSamplingMode == ESuperSamplingMode.SuperX4)
{
    AddResampledBuffers();
}
else
{
    RemoveResampledBuffers();
}'''),
0x178E:('SuperSamplingUpscaler','''if (!_camera)
{
    return;
}
if (_cmdBufAfterForwardOpaque == null)
{
    _cmdBufAfterForwardOpaque = new CommandBuffer { name = "[rs] SuperSampling AfterForwardOpaque" };
}
_camera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, _cmdBufAfterForwardOpaque);
_camera.AddCommandBuffer(CameraEvent.AfterForwardOpaque, _cmdBufAfterForwardOpaque);
if (_cmdBufAfterForwardAlpha == null)
{
    _cmdBufAfterForwardAlpha = new CommandBuffer { name = "[rs] SuperSampling AfterForwardAlpha" };
}
_camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, _cmdBufAfterForwardAlpha);
_camera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, _cmdBufAfterForwardAlpha);'''),
0x178F:('SuperSamplingUpscaler','''if (_camera)
{
    if (_cmdBufAfterForwardOpaque != null)
    {
        _camera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, _cmdBufAfterForwardOpaque);
    }
    if (_cmdBufAfterForwardAlpha != null)
    {
        _camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, _cmdBufAfterForwardAlpha);
    }
}
_cmdBufAfterForwardOpaque?.Dispose();
_cmdBufAfterForwardAlpha?.Dispose();
_cmdBufAfterForwardOpaque = null;
_cmdBufAfterForwardAlpha = null;'''),
0x1790:('SuperSamplingUpscaler','''float scale = SuperSamplingHelper.GetResampledScale(mode);
return SuperSamplingHelper.GetResampledSize(scale, featureContext.ScreenSize);'''),
0x1840:('FastApproximateAntialiasing','return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;'),
0x1841:('FastApproximateAntialiasing','''_settings = settings;
_context = context;
_commandBuffer = new CommandBuffer { name = "FastApproximateAntialiasing" };
_propertyBlock = new MaterialPropertyBlock();
_material = new Material(_settings.Shader);
_context.AddCommandBuffer(_settings.InjectionPoint, _commandBuffer);'''),
0x1842:('FastApproximateAntialiasing','''_context.RemoveCommandBuffer(_settings.InjectionPoint, _commandBuffer);
_commandBuffer.Dispose();
RenderStackStructure.Utils.RenderStackUtils.SafeDestroy(_material);'''),
0x1843:('FastApproximateAntialiasing','_propertyBlock.SetFloat(RenderViewportScaleFactorId, 1f);'),
0x1844:('FastApproximateAntialiasing','''RenderTargetIdentifier source = _context.GetCurrentActive(_settings.InjectionPoint);
RenderTargetIdentifier destination = _context.GetCameraTarget(_settings.InjectionPoint);
int temporary = context.TargetPool.Get();
RenderTextureDescriptor descriptor = context.GetActiveTargetDescriptor(_settings.InjectionPoint);
_commandBuffer.Clear();
_propertyBlock.SetFloat(LumaInAlphaId, _settings.KeepAlpha ? 0f : 1f);
_commandBuffer.GetTemporaryRT(temporary, descriptor, FilterMode.Bilinear);
RenderStackStructure.Utils.RenderStackUtils.BlitFullscreenTriangle(_commandBuffer, source, temporary, _material, ALPHA_LUMINANCE_PASS, _propertyBlock);
Texture2D[] noiseTextures = _settings.BlueNoise64;
_noiseTextureIndex = unchecked(_noiseTextureIndex + 1);
if (_noiseTextureIndex >= noiseTextures.Length)
{
    _noiseTextureIndex = 0;
}
float x = (float)_random.NextDouble();
float y = (float)_random.NextDouble();
Texture2D noiseTexture = noiseTextures[_noiseTextureIndex];
_propertyBlock.SetTexture(DitheringTexId, noiseTexture);
_propertyBlock.SetVector(DitheringCoordsId, new Vector4((float)descriptor.width / noiseTexture.width, (float)descriptor.height / noiseTexture.height, x, y));
_commandBuffer.EnableShaderKeyword(_settings.FastMode ? FXAA_LOW : FXAA);
if (_settings.KeepAlpha)
{
    _commandBuffer.EnableShaderKeyword(FXAA_KEEP_ALPHA);
}
else
{
    _commandBuffer.DisableShaderKeyword(FXAA_KEEP_ALPHA);
}
RenderStackStructure.Utils.RenderStackUtils.BlitFullscreenTriangle(_commandBuffer, temporary, destination, _material, FXAA_PASS, _propertyBlock);
_commandBuffer.ReleaseTemporaryRT(temporary);'''),
0x1845:('FastApproximateAntialiasing',''),
0x184C:('FastApproximateAntialiasingSettings','return new FastApproximateAntialiasing(this, context);'),
0x184D:('FastApproximateAntialiasingSettings',''),
}
INITIALIZERS={
    0x1791:('SuperSamplingUpscaler',{'MainTexId':'Shader.PropertyToID("_MainTex")'}),
    0x1846:('FastApproximateAntialiasing',{
        'DitheringTexId':'Shader.PropertyToID("_DitheringTex")',
        'DitheringCoordsId':'Shader.PropertyToID("_Dithering_Coords")',
        'LumaInAlphaId':'Shader.PropertyToID("_LumaInAlpha")',
        'RenderViewportScaleFactorId':'Shader.PropertyToID("_RenderViewportScaleFactor")',
    }),
}
LEAVES={
    0x177A:('SuperSamplingSettings','return this._superSamplingMode;'),
    0x177B:('SuperSamplingSettings','return this._bicubicSamplingShader;'),
    0x177C:('SuperSamplingSettings','return this._injectionPoint;'),
    0x177D:('SuperSamplingSettings','return true;'),
    0x1780:('SuperSamplingUpscaler','return this.HighResTarget__BackingField;'),
    0x1781:('SuperSamplingUpscaler','return this.LowResTarget__BackingField;'),
    0x1847:('FastApproximateAntialiasingSettings','return this._blueNoise64;'),
    0x1848:('FastApproximateAntialiasingSettings','return this._fastMode;'),
    0x1849:('FastApproximateAntialiasingSettings','return this._keepAlpha;'),
    0x184A:('FastApproximateAntialiasingSettings','return this._injectionPoint;'),
    0x184B:('FastApproximateAntialiasingSettings','return this._shader;'),
}


def main():
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
    for low,(name,body)in BODIES.items():
        text=texts[name];token=0x06000000|low;_,start,end=member_body(text,token)
        lines=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']+body.splitlines()
        indent='        'if re.search(r'\bget\s*$',text[max(0,start-40):start])else'    '
        replacement='{\n'+'\n'.join(indent+'    '+line if line else ''for line in lines)+'\n'+indent+'}'
        texts[name]=text[:start]+replacement+text[end:]
    for low,(name,fields)in INITIALIZERS.items():
        text=texts[name];token=0x06000000|low
        attribute=re.search(r'\[Token\(Token = "0x'+format(token,'X')+r'"\)\]',text)
        if attribute:
            _,start,end=member_body(text,token)
            rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[attribute.end():start])[1]
            texts[name]=text[:attribute.start()]+f'// Original initializer token=0x{token:08X} nativeRVA={rva}; field initializers preserve BeforeFieldInit.\n'+text[end:]
        elif f'// Original initializer token=0x{token:08X} 'not in text:
            raise ValueError('Implicit initializer marker absent')
        for field,expression in fields.items():
            text=texts[name];pattern=r'(private static readonly int '+re.escape(field)+r')(?:\s*=\s*[^;]+)?;'
            texts[name],count=re.subn(pattern,lambda m:m[1]+' = '+expression+';',text)
            if count!=1:raise ValueError('Exact static field initializer absent/ambiguous')
    name='FastApproximateAntialiasing';texts[name]=texts[name].replace('private readonly System.Random _random;', 'private readonly System.Random _random = new System.Random(1234);')
    for name,path in SOURCES.items():
        text=texts[name];text=re.sub(r'^// (?:UNRECOVERED SOURCE DECLARATION|MIXED GAME SOURCE)[\s\S]*?(?=// Original Token/Address/FieldOffset)', '// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.\n// Evidence: '+PROOF+'.\n',text,count=1)
        (ROOT/'src/RenderStack'/path).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')


if __name__=='__main__':main()

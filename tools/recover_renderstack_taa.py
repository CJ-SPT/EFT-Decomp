"""Publish original native-backed TAA jitter/history algorithms and settings."""
from pathlib import Path
import argparse
import re
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-taa-native.json'
PROOF='evidence/renderstack-taa-recovery.json'
SOURCES={name:'RenderStackStructure/TAA/'+name+'.cs'for name in ['JitterMath','TemporalAntialiasing','TemporalAntialiasingSettings']}
INITIALIZERS={'JitterId':'Shader.PropertyToID("_Jitter")','SharpnessId':'Shader.PropertyToID("_Sharpness")',
    'MoveSpeedId':'Shader.PropertyToID("_MoveSpeed")','FinalBlendParametersId':'Shader.PropertyToID("_FinalBlendParameters")',
    'HistoryTexId':'Shader.PropertyToID("_HistoryTex")','JitterOffsetsId':'Shader.PropertyToID("_JitterOffsets")'}
SETTINGS={'_jitterSpread':'0.75f','_sharpness':'0.25f','_stationaryBlending':'0.95f','_motionBlending':'0.85f'}
BODIES={
0x1821:('JitterMath','return Jitter__BackingField;'),
0x1822:('JitterMath','Jitter__BackingField = value;'),
0x1823:('JitterMath','return JitterPixelSpace__BackingField;'),
0x1824:('JitterMath','JitterPixelSpace__BackingField = value;'),
0x1825:('JitterMath','''_jitterSpread = jitterSpread;
SampleCount = 18;'''),
0x1826:('JitterMath','''float ratio = (float)outputSize.x / Mathf.Max(1, renderSize.x);
SampleCount = Mathf.Max(8, Mathf.RoundToInt((ratio * 8f) * ratio));'''),
0x1827:('JitterMath','Jitter = GenerateRandomOffset() * _jitterSpread;'),
0x1828:('JitterMath','''CalculateJitter();
Matrix4x4 projection = camera.orthographic
    ? GetJitteredOrthographicProjectionMatrix(camera)
    : GetJitteredPerspectiveProjectionMatrix(camera);
jitter = Jitter;
JitterPixelSpace = jitter;
float x = Jitter.x;
int width = camera.pixelWidth;
float y = Jitter.y;
int height = camera.pixelHeight;
Jitter = new Vector2(x / width, y / height);
return projection;'''),
0x1829:('JitterMath','''int index = (_sampleIndex & 1023) + 1;
float x = 0f;
float fraction = 0.5f;
do
{
    float digit = (index % 2) * fraction;
    index /= 2;
    fraction *= 0.5f;
    x += digit;
}
while (index > 0);
index = (_sampleIndex & 1023) + 1;
float y = 0f;
fraction = 1f / 3f;
do
{
    float digit = (index % 3) * fraction;
    index /= 3;
    fraction /= 3f;
    y += digit;
}
while (index > 0);
_sampleIndex = unchecked(_sampleIndex + 1);
if (_sampleIndex >= SampleCount)
{
    _sampleIndex = 0;
}
return new Vector2(x - 0.5f, y - 0.5f);'''),
0x182A:('JitterMath','''float jitterX = Jitter.x;
float jitterY = Jitter.y;
float vertical = camera.orthographicSize;
float horizontal = camera.aspect * vertical;
float offsetX = (horizontal / (camera.pixelWidth * 0.5f)) * jitterX;
float offsetY = (vertical / (camera.pixelHeight * 0.5f)) * jitterY;
float right = offsetX + horizontal;
float top = offsetY + vertical;
float bottom = offsetY - vertical;
float near = camera.nearClipPlane;
float far = camera.farClipPlane;
float left = offsetX - horizontal;
return Matrix4x4.Ortho(left, right, bottom, top, near, far);'''),
0x182B:('JitterMath','''float x = Jitter.x;
float y = Jitter.y;
float offsetX = x / (camera.pixelWidth * 0.5f);
float offsetY = y / (camera.pixelHeight * 0.5f);
Matrix4x4 projection = camera.nonJitteredProjectionMatrix;
projection.m02 = offsetX + projection.m02;
projection.m12 = offsetY + projection.m12;
return projection;'''),
0x182C:('TemporalAntialiasing','return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;'),
0x182D:('TemporalAntialiasing','return SystemInfo.supportedRenderTargetCount >= 2 && SystemInfo.supportsMotionVectors;'),
0x182E:('TemporalAntialiasing','''_settings = settings;
_context = context;
_jitterMath = new JitterMath(settings.JitterSpread);
_commandBuffer = new CommandBuffer { name = "TemporalAntialiasing" };
_propertyBlock = new MaterialPropertyBlock();
_material = new Material(settings.Shader);
_copyMaterial = new Material(settings.CopyShader);
_context.AddCommandBuffer(_settings.InjectionPoint, _commandBuffer);'''),
0x182F:('TemporalAntialiasing','''_context.RemoveCommandBuffer(_settings.InjectionPoint, _commandBuffer);
if (_historyTextures != null)
{
    for (int i = 0; i < _historyTextures.Length; i++)
    {
        if (_historyTextures[i])
        {
            RenderTexture.ReleaseTemporary(_historyTextures[i]);
            _historyTextures[i] = null;
        }
    }
}
_commandBuffer.Dispose();
RenderStackUtils.SafeDestroy(_material);
RenderStackUtils.SafeDestroy(_copyMaterial);'''),
0x1830:('TemporalAntialiasing','''Shader.SetGlobalFloat("_RenderViewportScaleFactor", 1f);
bool mainCamera = Application.isPlaying && context.Camera.gameObject.CompareTag("MainCamera");
bool opticCamera = Application.isPlaying && context.Camera.gameObject.CompareTag("OpticCamera");
if (mainCamera)
{
    _material.EnableKeyword("MAINCAMERA");
    _material.DisableKeyword("OPTICCAMERA");
}
else if (opticCamera)
{
    _material.DisableKeyword("MAINCAMERA");
    _material.EnableKeyword("OPTICCAMERA");
}
else
{
    _material.DisableKeyword("MAINCAMERA");
    _material.DisableKeyword("OPTICCAMERA");
}
Camera camera = context.Camera;
camera.projectionMatrix = _jitterMath.CalculateJitteredProjectionMatrix(camera, out Vector2 jitter);
context.Camera.useJitteredProjectionMatrixForTransparentRendering = true;
Shader.SetGlobalVector(JitterOffsetsId, RenderStackUtils.GetJitterPerspectiveOffsetsUV(context.Camera, jitter));'''),
0x1831:('TemporalAntialiasing',''),
0x1832:('TemporalAntialiasing','''RenderTargetIdentifier source = _context.GetCurrentActive(_settings.InjectionPoint);
RenderTargetIdentifier destination = _context.GetCameraTarget(_settings.InjectionPoint);
RenderTextureDescriptor descriptor = _context.GetActiveTargetDescriptor(_settings.InjectionPoint);
int temporary = context.TargetPool.Get();
int pass = context.Camera.orthographic ? (int)Pass.SolverNoDilate : (int)Pass.SolverDilate;
_commandBuffer.Clear();
GrabHistoryTextures(out RenderTexture historyRead, out RenderTexture historyWrite);
_propertyBlock.SetVector(JitterId, _jitterMath.Jitter);
_propertyBlock.SetFloat(SharpnessId, _settings.Sharpness);
_propertyBlock.SetFloat(MoveSpeedId, context.Camera.velocity.magnitude);
_propertyBlock.SetVector(
    FinalBlendParametersId,
    new Vector4(_settings.StationaryBlending, _settings.MotionBlending, MotionAmplification, 0f)
);
_propertyBlock.SetTexture(HistoryTexId, historyRead);
_renderResults[0] = new RenderTargetIdentifier(temporary);
_renderResults[1] = new RenderTargetIdentifier(historyWrite);
_commandBuffer.GetTemporaryRT(temporary, descriptor, FilterMode.Bilinear);
_commandBuffer.BlitFullscreenTriangle(
    source,
    _renderResults,
    new RenderTargetIdentifier(temporary),
    _material,
    _propertyBlock,
    pass,
    false,
    null
);
_commandBuffer.Blit(new RenderTargetIdentifier(temporary), destination);
_commandBuffer.ReleaseTemporaryRT(temporary);
_doResetHistory = false;'''),
0x1833:('TemporalAntialiasing','''int pingPong = _historyPingPong;
historyRead = CheckHistory(unchecked(pingPong + 1) % HistoryTexturesCount);
historyWrite = CheckHistory(unchecked(pingPong + 2) % HistoryTexturesCount);
_historyPingPong = unchecked(pingPong + 3) % HistoryTexturesCount;'''),
0x1834:('TemporalAntialiasing','''RenderTargetIdentifier source = _context.GetCurrentActive(_settings.InjectionPoint);
Vector2Int size = _context.GetOutputSize(_settings.InjectionPoint);
RenderTextureDescriptor descriptor = _context.GetActiveTargetDescriptor(_settings.InjectionPoint);
if (_historyTextures == null)
{
    _historyTextures = new RenderTexture[HistoryTexturesCount];
}
RenderTexture history = _historyTextures[id];
if (_doResetHistory || !history || !history.IsCreated())
{
    RenderTexture.ReleaseTemporary(history);
    RenderTexture replacement = RenderTexture.GetTemporary(descriptor);
    replacement.name = HistoryNamePrefix + id;
    replacement.filterMode = FilterMode.Bilinear;
    _historyTextures[id] = replacement;
    BlitFullscreenTriangle(source, new RenderTargetIdentifier(replacement));
}
else if (history.width != size.x || history.height != size.y)
{
    RenderTexture replacement = RenderTexture.GetTemporary(descriptor);
    replacement.name = HistoryNamePrefix + id;
    replacement.filterMode = FilterMode.Bilinear;
    _historyTextures[id] = replacement;
    BlitFullscreenTriangle(new RenderTargetIdentifier(history), new RenderTargetIdentifier(replacement));
    RenderTexture.ReleaseTemporary(history);
}
return _historyTextures[id];'''),
0x1835:('TemporalAntialiasing','''_commandBuffer.SetGlobalTexture(Shader.PropertyToID("_MainTex"), source, RenderTextureSubElement.Default);
_commandBuffer.SetRenderTarget(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
_commandBuffer.DrawMesh(RenderStackUtils.fullscreenTriangle, Matrix4x4.identity, _copyMaterial, 0, 0, null);'''),
0x1836:('TemporalAntialiasing','; '.join(name+' = '+value for name,value in INITIALIZERS.items())+';'),
0x183E:('TemporalAntialiasingSettings','return new TemporalAntialiasing(this, context);'),
0x183F:('TemporalAntialiasingSettings',''),
}


def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
    for rid,(name,body)in BODIES.items():
        if rid==0x1836:continue
        text=texts[name];token=0x06000000|rid;_,start,end=member_body(text,token)
        indent='            'if text[:start].rstrip().endswith(('get','private set'))else'        '
        content=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'+('\n'+body if body else '')
        texts[name]=text[:start]+'{\n'+'\n'.join(indent+line for line in content.splitlines())+'\n'+indent[:-4]+'}'+text[end:]
    t=texts['TemporalAntialiasing']
    if 'static TemporalAntialiasing()'in t:
        a,_,end=member_body(t,0x06001836);a=t.rfind('[Token',0,a);t=t[:a]+f'// Original initializer token=0x06001836 nativeRVA=0x4A74AB0; field initializers preserve BeforeFieldInit.\n'+t[end:]
    for name,expr in INITIALIZERS.items():t=re.sub(r'private static readonly int '+name+r'(?: = [^;]+)?;',lambda _:f'private static readonly int {name} = {expr};',t)
    t=re.sub(r'private readonly RenderTargetIdentifier\[\] _renderResults(?: = [^;]+)?;','private readonly RenderTargetIdentifier[] _renderResults = new RenderTargetIdentifier[2];',t)
    t=re.sub(r'private bool _doResetHistory(?: = [^;]+)?;','private bool _doResetHistory = true;',t)
    if 'using RenderStackStructure.Utils;'not in t:t=t.replace('using RenderStackStructure.Core;','using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
    texts['TemporalAntialiasing']=t
    for name,expr in SETTINGS.items():texts['TemporalAntialiasingSettings']=re.sub(r'private float '+name+r'(?: = [^;]+)?;',lambda _:f'private float {name} = {expr};',texts['TemporalAntialiasingSettings'])
    for name,t in texts.items():
        t=t.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',f'// REIMPLEMENTED GAME SOURCE. Native-backed temporal antialiasing and jitter behavior.\n// Evidence: {PROOF}.')
        if name=='TemporalAntialiasingSettings':t=t.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.\n// Evidence: evidence/renderstack-leaf-accessors-recovery.json.',f'// REIMPLEMENTED GAME SOURCE. Native-backed TAA settings with retained reviewed leaves.\n// Evidence: {PROOF}; evidence/renderstack-leaf-accessors-recovery.json.')
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(t.rstrip()+'\n',encoding='utf-8',newline='\n')
    print(f'{len(BODIES)} supported new bodies; apply={args.apply}')


if __name__=='__main__':main()

"""Publish only statically recovered presenter bodies; native proof is separate."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
PROOF='evidence/renderstack-presenters-recovery.json'
NATIVE='evidence/renderstack-presenters-native.json'
SOURCES={
 'DisplayPresenter':'RenderStackStructure/Core/DisplayPresenter.cs',
 'EmptyPresenter':'RenderStackStructure/Core/EmptyPresenter.cs',
 'RenderToTexturePresenter':'RenderStackStructure/Core/RenderToTexturePresenter.cs',
 'SupersamplingPresenter':'RenderStackStructure/Core/SupersamplingPresenter.cs',
 'ViewportPresenter':'RenderStackStructure/Core/ViewportPresenter.cs',
 'PresenterCamera':'RenderStackStructure/PresenterCamera.cs',
 'EmptyUpscaler':'RenderStackStructure/EmptyUpscaler.cs',
 'IPresenter':'RenderStackStructure/Core/IPresenter.cs',
 'IUpscaler':'RenderStackStructure/IUpscaler.cs',
}
BODIES={
0x66:('PresenterCamera','return new Vector2Int(_presenterCamera.pixelWidth, _presenterCamera.pixelHeight);'),
0x67:('PresenterCamera','''_copyOutputBuffer = new CommandBuffer { name = "Presenter Copy Output" };
_presenterCamera = CreatePresenterCamera(depth);
_presenterCamera.AddCommandBuffer(CameraEvent.BeforeImageEffects, _copyOutputBuffer);'''),
0x68:('PresenterCamera','''if (_presenterCamera)
{
    RenderStackUtils.SafeDestroy(_presenterCamera.gameObject);
}
_copyOutputBuffer.Dispose();'''),
0x69:('PresenterCamera','''if (_presenterCamera)
{
    _presenterCamera.enabled = isActive;
}'''),
0x6A:('PresenterCamera','''_copyOutputBuffer.Clear();
_copyOutputBuffer.Blit((RenderTexture)upscalerOutput, BuiltinRenderTextureType.CameraTarget);'''),
0x6B:('PresenterCamera','''Camera camera = new GameObject("Presenter").AddComponent<Camera>();
camera.depth = depth;
camera.clearFlags = CameraClearFlags.Nothing;
camera.cullingMask = 0;
camera.farClipPlane = 1f;
camera.renderingPath = RenderingPath.Forward;
camera.allowMSAA = false;
camera.allowHDR = false;
camera.useOcclusionCulling = false;
camera.opaqueSortMode = OpaqueSortMode.NoDistanceSort;
camera.eventMask = 0;
return camera;'''),
0x7E:('EmptyUpscaler','return DepthTextureMode.None;'),
0x81:('EmptyUpscaler',''),0x82:('EmptyUpscaler',''),0x83:('EmptyUpscaler',''),0x84:('EmptyUpscaler',''),0x85:('EmptyUpscaler',''),
0x18F2:('DisplayPresenter','return _presenter.ScreenSize;'),
0x18F3:('DisplayPresenter','''_upscaler = NoUpscaler;
_viewport = new ViewportPresenter(camera);
_supersampling = new SupersamplingPresenter(camera);
_presenter = _viewport;'''),
0x18F4:('DisplayPresenter','''_viewport.Dispose();
_supersampling.Dispose();'''),
0x18F5:('DisplayPresenter','''IPresenter presenter = SelectPresenter(upscaler);
if (!ReferenceEquals(presenter, _presenter))
{
    _presenter.SetUpscaler(NoUpscaler);
}
_upscaler = upscaler;
_presenter = presenter;
_presenter.SetUpscaler(upscaler);'''),
0x18F6:('DisplayPresenter','_presenter.Render();'),
0x18F7:('DisplayPresenter','''if (!ReferenceEquals(SelectPresenter(_upscaler), _presenter))
{
    SetUpscaler(_upscaler);
}
_presenter.PostRender();'''),
0x18F8:('DisplayPresenter','return SupersamplingPresenter.IsRequired(upscaler) ? _supersampling : _viewport;'),
0x18FA:('EmptyPresenter','return new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);'),
0x18FB:('EmptyPresenter','_camera = camera;'),
0x18FC:('EmptyPresenter',''),0x18FD:('EmptyPresenter',''),0x18FE:('EmptyPresenter',''),0x18FF:('EmptyPresenter',''),
0x1905:('RenderToTexturePresenter','return new Vector2Int(_target.width, _target.height);'),
0x1906:('RenderToTexturePresenter','''_target = target;
_camera = camera;
_cameraTarget = new CameraTarget(camera);'''),
0x1907:('RenderToTexturePresenter','RemoveCommandBuffer();'),
0x1908:('RenderToTexturePresenter','''_upscaler = upscaler;
_isUpscaling = !upscaler.IsEmpty();
if (_isUpscaling)
{
    CreateCommandBuffer();
}
else
{
    RemoveCommandBuffer();
    _cameraTarget.Set(_target);
}'''),
0x1909:('RenderToTexturePresenter','_cameraTarget.Set(_isUpscaling ? (RenderTexture)_upscaler.LowResTarget : _target);'),
0x190A:('RenderToTexturePresenter',''),
0x190B:('RenderToTexturePresenter','''_finalBlitBuffer = new CommandBuffer { name = "Grab Upscaler Result" };
_finalBlitBuffer.Blit((RenderTexture)_upscaler.HighResTarget, _target);
_camera.AddCommandBuffer(CameraEvent.AfterImageEffects, _finalBlitBuffer);'''),
0x190C:('RenderToTexturePresenter','''if (_finalBlitBuffer != null)
{
    if (_camera)
    {
        _camera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, _finalBlitBuffer);
    }
    _finalBlitBuffer?.Dispose();
    _finalBlitBuffer = null;
}'''),
0x190D:('SupersamplingPresenter','return _isUpscaling ? _presenterCamera.ScreenSize : new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);'),
0x190E:('SupersamplingPresenter','''_camera = camera;
_target = new CameraTarget(camera);'''),
0x190F:('SupersamplingPresenter','''if (upscaler.IsEmpty())
{
    return false;
}
Vector2Int low = upscaler.LowResTarget.Size;
Vector2Int high = upscaler.HighResTarget.Size;
return low.x > high.x || low.y > high.y;'''),
0x1910:('SupersamplingPresenter','''Detach();
_presenterCamera?.Dispose();
_presenterCamera = null;'''),
0x1911:('SupersamplingPresenter','''Detach();
_upscaler = upscaler;
_isUpscaling = !upscaler.IsEmpty();
if (_isUpscaling)
{
    if (_presenterCamera == null)
    {
        float depth = _camera.depth;
                int order = depth >= -2147483648f && depth < 2147483648f ? (int)depth : int.MinValue;
                _presenterCamera = new PresenterCamera(unchecked(order + 1));
    }
    _presenterCamera.SetActive(true);
    Render();
}'''),
0x1912:('SupersamplingPresenter','''if (_isUpscaling)
{
    _target.Set((RenderTexture)_upscaler.LowResTarget);
    _presenterCamera.Render(_upscaler.HighResTarget);
}'''),
0x1913:('SupersamplingPresenter',''),
0x1914:('SupersamplingPresenter','''if (_isUpscaling)
{
    _isUpscaling = false;
    _presenterCamera.SetActive(false);
    if (_camera)
    {
        _target.Set(null);
    }
}'''),
0x1915:('ViewportPresenter','''if (_isUpscaling)
{
    return IsRenderingToDisplay() ? GetDisplaySize() : _screenSize;
}
return new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);'''),
0x1916:('ViewportPresenter','''_camera = camera;
_presentBuffer = new CommandBuffer { name = "[rs] Present" };'''),
0x1917:('ViewportPresenter','''Detach();
_presentBuffer.Dispose();'''),
0x1918:('ViewportPresenter','''_screenSize = ScreenSize;
Detach();
_upscaler = upscaler;
_isUpscaling = !upscaler.IsEmpty();
if (_isUpscaling)
{
    _camera.AddCommandBuffer(PresentEvent, _presentBuffer);
    ApplyViewport();
}'''),
0x1919:('ViewportPresenter','''if (_isUpscaling)
{
    _presentBuffer.Clear();
    _isPresenting = _camera.targetTexture == null;
    if (_isPresenting)
    {
        Present();
    }
}'''),
0x191A:('ViewportPresenter','''if (_isPresenting)
{
    ApplyViewport();
}'''),
0x191B:('ViewportPresenter','return new Vector2Int(Screen.width, Screen.height);'),
0x191C:('ViewportPresenter','return _isPresenting && ReferenceEquals(Camera.current, _camera);'),
0x191D:('ViewportPresenter','''_screenSize = GetDisplaySize();
_presentBuffer.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
_presentBuffer.SetViewport(new Rect(0f, 0f, _screenSize.x, _screenSize.y));
_presentBuffer.Blit((RenderTexture)_upscaler.HighResTarget, BuiltinRenderTextureType.CurrentActive);'''),
0x191E:('ViewportPresenter','''Vector2Int size = _upscaler.LowResTarget.Size;
float width = (float)size.x / _screenSize.x;
float height = (float)size.y / _screenSize.y;
Rect viewport = new Rect(0f, 0f, width, height);
Rect current = _camera.rect;
if (current.x != 0f || current.y != 0f || current.width != width || current.height != height)
{
    _camera.rect = viewport;
}'''),
0x191F:('ViewportPresenter','''if (_isUpscaling && _camera)
{
    _camera.RemoveCommandBuffer(PresentEvent, _presentBuffer);
    _camera.rect = FullViewport;
}
_isUpscaling = false;
_isPresenting = false;'''),
}
INITIALIZERS={0x18F9:('DisplayPresenter','private static readonly IUpscaler NoUpscaler;','private static readonly IUpscaler NoUpscaler = new EmptyUpscaler();','NoUpscaler = new EmptyUpscaler();'),
0x1920:('ViewportPresenter','private static readonly Rect FullViewport;','private static readonly Rect FullViewport = new Rect(0f, 0f, 1f, 1f);','FullViewport = new Rect(0f, 0f, 1f, 1f);')}

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={k:(ROOT/'src/RenderStack'/v).read_text()for k,v in SOURCES.items()}
    for rid,(name,body)in BODIES.items():
        token=0x06000000|rid;text=texts[name];_,start,end=member_body(text,token)
        indent='            'if text[:start].rstrip().endswith('get')else'        '
        comment=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'
        content=comment+('\n'+body if body else '')
        texts[name]=text[:start]+'{\n'+'\n'.join(indent+line for line in content.splitlines())+'\n'+indent[:-4]+'}'+text[end:]
    for rid,(name,old,new,_)in INITIALIZERS.items():
        text=texts[name];token=0x06000000|rid
        pattern=r'    \[Token\(Token = "0x'+format(token,'X')+r'"\)\][\s\S]*?\n    static '+name+r'\(\)\n    \{[\s\S]*?\n    \}\n'
        matches=list(re.finditer(pattern,text))
        if len(matches)==1:text=text[:matches[0].start()]+text[matches[0].end():]
        elif matches:raise ValueError('duplicate static initializer')
        if old in text:
            rva='0x4A7C560' if rid==0x18F9 else '0x4A7E550'
            comments=f'// Reimplemented token=0x{token:08X} nativeRVA={rva}; implicit static initializer preserves BeforeFieldInit.\n    // Evidence: {PROOF}.\n    '
            text=text.replace(old,comments+new)
        elif new not in text:raise ValueError('static field initializer missing')
        texts[name]=text
    texts['ViewportPresenter']=texts['ViewportPresenter'].replace('private const CameraEvent PresentEvent = default(CameraEvent);','private const CameraEvent PresentEvent = CameraEvent.AfterImageEffects;')
    for name,text in texts.items():
        if name in ('IPresenter','IUpscaler'):continue
        text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',f'// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.\n// Evidence: {PROOF}.')
        text=text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.\n// Evidence: evidence/renderstack-leaf-accessors-recovery.json.',f'// REIMPLEMENTED GAME SOURCE. Native-backed presenter helper with retained reviewed leaves.\n// Evidence: {PROOF}; evidence/renderstack-leaf-accessors-recovery.json.')
        if name in ('DisplayPresenter','EmptyPresenter','SupersamplingPresenter','EmptyUpscaler','PresenterCamera','RenderToTexturePresenter','ViewportPresenter'):
            text=text.replace('using System;\n','')
        if name=='PresenterCamera' and 'using RenderStackStructure.Utils;' not in text:
            text=text.replace('using RenderStackStructure.Core;', 'using RenderStackStructure.Core;\nusing RenderStackStructure.Utils;')
        path=ROOT/'src/RenderStack'/SOURCES[name]
        if args.apply:path.write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print(f"{len(BODIES)+len(INITIALIZERS)} supported methods; apply={args.apply}")
if __name__=='__main__':main()

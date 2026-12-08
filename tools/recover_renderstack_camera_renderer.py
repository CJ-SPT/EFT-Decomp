"""Publish only original native-reviewed CameraRenderer and support bodies."""
import json
from pathlib import Path
import re
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-camera-renderer-native.json'
PROOF='evidence/renderstack-camera-renderer-recovery.json'
SOURCES={'AntialiasingSettings': 'RenderStackStructure/AntialiasingSettings.cs',
 'CameraInfo': 'RenderStackStructure/Data/CameraInfo.cs',
 'CameraOutputSettings': 'RenderStackStructure/Data/CameraOutputSettings.cs',
 'CameraPurpose': 'RenderStackStructure/Data/CameraPurpose.cs',
 'CameraRenderer': 'RenderStackStructure/Core/CameraRenderer.cs',
 'CameraType': 'RenderStackStructure/Data/CameraType.cs',
 'EmptyAntialiasing': 'RenderStackStructure/EmptyAntialiasing.cs',
 'EmptyAntialiasingSettings': 'RenderStackStructure/EmptyAntialiasingSettings.cs',
 'EmptyUpscalerSettings': 'RenderStackStructure/EmptyUpscalerSettings.cs',
 'IFeatureRenderer': 'RenderStackStructure/Core/IFeatureRenderer.cs',
 'UpscalerSettings': 'RenderStackStructure/UpscalerSettings.cs'}
BODIES={110: ('AntialiasingSettings', ''),
 111: ('EmptyAntialiasing', 'return DepthTextureMode.None;'),
 112: ('EmptyAntialiasing', ''),
 113: ('EmptyAntialiasing', ''),
 114: ('EmptyAntialiasing', ''),
 115: ('EmptyAntialiasing', ''),
 116: ('EmptyAntialiasing', ''),
 117: ('EmptyAntialiasingSettings', 'return new EmptyAntialiasing();'),
 118: ('EmptyAntialiasingSettings', ''),
 135: ('EmptyUpscalerSettings', 'return new EmptyUpscaler();'),
 136: ('EmptyUpscalerSettings', ''),
 150: ('UpscalerSettings', ''),
 6225: ('CameraInfo', 'Camera__BackingField = camera;\nCameraType__BackingField = cameraType;\nPresenter__BackingField = presenter;'),
 6232: ('CameraOutputSettings',
        '_nearPlane = camera.nearClipPlane;\n'
        '_farPlane = camera.farClipPlane;\n'
        '_fov = camera.fieldOfView;\n'
        '_isOrthographic = camera.orthographic;\n'
        '_clearFlags = camera.clearFlags;\n'
        'float depth = camera.depth;\n'
        '_depth = depth >= -2147483648f && depth < 2147483648f ? (int)depth : int.MinValue;'),
 6233: ('CameraOutputSettings',
        '_nearPlane = other._nearPlane;\n'
        '_farPlane = other._farPlane;\n'
        '_fov = other._fov;\n'
        '_isOrthographic = other._isOrthographic;\n'
        '_clearFlags = other._clearFlags;\n'
        '_depth = other._depth;'),
 6234: ('CameraOutputSettings',
        '_isOrthographic = isOrthographic;\n_clearFlags = clearFlags;\n_depth = depth;\n_nearPlane = nearPlane;\n_farPlane = farPlane;\n_fov = fov;'),
 6238: ('CameraPurpose', '_cameraTypes = cameraTypes.ToArray();'),
 6239: ('CameraPurpose', ''),
 6240: ('CameraPurpose', 'return _cameraTypes != null && _cameraTypes.Contains(cameraType);'),
 6241: ('CameraType', ''),
 6529: ('CameraRenderer', 'return _context.Camera;'),
 6530: ('CameraRenderer', 'return _context.CameraType;'),
 6531: ('CameraRenderer', 'return _context.CameraData;'),
 6533: ('CameraRenderer', 'return "_renderers";'),
 6534: ('CameraRenderer', 'return "_imageEffects";'),
 6535: ('CameraRenderer',
        '_context = context;\n'
        '_imageEffects = imageEffects;\n'
        '_presenter = presenter;\n'
        '_scope = new CameraScope(Camera);\n'
        '_outputSize = presenter.ScreenSize;\n'
        'float fov = Camera.fieldOfView;\n'
        'VolumeValue<float>.Normalizer normalize = _003C_003EO._003C0_003E__NormalizeFov;\n'
        'if (normalize == null)\n'
        '{\n'
        '    normalize = new VolumeValue<float>.Normalizer(NormalizeFov);\n'
        '    _003C_003EO._003C0_003E__NormalizeFov = normalize;\n'
        '}\n'
        'Fov__BackingField = new VolumeValue<float>(fov, normalize);\n'
        'Fov.CurrentChanged += ApplyFov;'),
 6536: ('CameraRenderer', '_context.ApplySettings(settings);\nFov.Baseline = settings.FOV;\nApplyFov();'),
 6537: ('CameraRenderer',
        'if (Camera && Fov.Current != Fov.Baseline)\n'
        '{\n'
        '    Camera.fieldOfView = Fov.Baseline;\n'
        '}\n'
        'Fov.Dispose();\n'
        'foreach (IFeatureRenderer renderer in _renderers)\n'
        '{\n'
        '    renderer.Dispose();\n'
        '}\n'
        '_renderers.Clear();\n'
        '_antialiasing?.Dispose();\n'
        '_upscaler?.Dispose();\n'
        'RestoreProjection();\n'
        '_scope.Dispose();\n'
        '_imageEffects.Dispose();\n'
        '_context.Dispose();\n'
        '_presenter.Dispose();'),
 6538: ('CameraRenderer',
        '_antialiasing?.Dispose();\n'
        '_antialiasing = antialiasingSettings && antialiasingSettings.CameraPurpose.IsValid(CameraType)\n'
        '    ? antialiasingSettings.Create(_context)\n'
        '    : new EmptyAntialiasing();'),
 6539: ('CameraRenderer', '_scope.SetTemporalKeywords(taaEnabled, dlssEnabled);'),
 6540: ('CameraRenderer',
        '_upscaler?.Dispose();\n'
        '_upscaler = CreateUpscaler(upscalerSettings);\n'
        '_context.SetUpscaler(_upscaler);\n'
        '_presenter.SetUpscaler(_upscaler);\n'
        'NotifySizeChanged();'),
 6541: ('CameraRenderer', '_renderers.Add(featureRenderer);'),
 6542: ('CameraRenderer', '_imageEffects.Add(imageEffect);'),
 6543: ('CameraRenderer', 'return (T)_imageEffects.Get(typeof(T));'),
 6544: ('CameraRenderer', 'return _imageEffects.Get(imageEffectType);'),
 6545: ('CameraRenderer',
        'foreach (IFeatureRenderer renderer in _renderers)\n{\n    if (renderer is T result)\n    {\n        return result;\n    }\n}\nreturn null;'),
 6546: ('CameraRenderer', 'Camera.ResetProjectionMatrix();\nforeach (IFeatureRenderer renderer in _renderers)\n{\n    renderer.Cull();\n}'),
 6547: ('CameraRenderer',
        'if (OutputSizeChanged())\n'
        '{\n'
        '    NotifySizeChanged();\n'
        '}\n'
        'SetCameraDepthTextureMode();\n'
        '_presenter.Render();\n'
        '_context.PrepareRender();\n'
        'CaptureNonJitteredProjection();\n'
        '_antialiasing.PrepareRender(_context);\n'
        '_upscaler.PrepareRender(_context);\n'
        '_context.CameraData.Update(Camera, _context.GetInputSize());\n'
        'foreach (IFeatureRenderer renderer in _renderers)\n'
        '{\n'
        '    renderer.Render();\n'
        '}\n'
        '_antialiasing.Render(_context);\n'
        '_upscaler.Render(_context);\n'
        '_imageEffects.Render();'),
 6548: ('CameraRenderer', 'Camera.ResetProjectionMatrix();\n_presenter.PostRender();'),
 6549: ('CameraRenderer', 'value = value < 1f ? 1f : value > 179f ? 179f : value;'),
 6550: ('CameraRenderer', 'if (Camera)\n{\n    Camera.fieldOfView = Fov.Current;\n}'),
 6551: ('CameraRenderer',
        'if (upscalerSettings && upscalerSettings.CameraPurpose.IsValid(CameraType) && upscalerSettings.IsSupported())\n'
        '{\n'
        '    return upscalerSettings.Create(_context);\n'
        '}\n'
        'return new EmptyUpscaler();'),
 6552: ('CameraRenderer',
        'Camera.depthTextureMode = _antialiasing.DepthTextureMode | _upscaler.DepthTextureMode;\n'
        'foreach (IFeatureRenderer renderer in _renderers)\n'
        '{\n'
        '    Camera camera = Camera;\n'
        '    camera.depthTextureMode |= renderer.DepthTextureMode;\n'
        '}'),
 6553: ('CameraRenderer',
        'foreach (IFeatureRenderer renderer in _renderers)\n{\n    renderer.NotifySizeChanged();\n}\n_imageEffects.NotifySizeChanged();'),
 6554: ('CameraRenderer',
        'Vector2Int size = _context.ScreenSize;\n'
        'if (size == Vector2Int.zero)\n'
        '{\n'
        '    return false;\n'
        '}\n'
        'bool changed = _outputSize != size;\n'
        '_outputSize = size;\n'
        'return changed;'),
 6555: ('CameraRenderer',
        'Camera camera = Camera;\n'
        'if (camera)\n'
        '{\n'
        '    camera.ResetProjectionMatrix();\n'
        '    camera.nonJitteredProjectionMatrix = camera.projectionMatrix;\n'
        '    camera.useJitteredProjectionMatrixForTransparentRendering = false;\n'
        '}'),
 6556: ('CameraRenderer',
        'Camera camera = Camera;\n'
        'camera.nonJitteredProjectionMatrix = camera.projectionMatrix;\n'
        'camera.useJitteredProjectionMatrixForTransparentRendering = false;'),
 6557: ('CameraRenderer', 'CullMarker = new ProfilerMarker("[rs] CameraRenderer.Cull");'),
 6587: ('IFeatureRenderer', '')}
INITIALIZERS={'CameraOutputSettings': {'_nearPlane':'0.3f','_farPlane':'1000f','_fov':'90f','_clearFlags':'CameraClearFlags.Skybox'}}

def main():
 native=json.loads((ROOT/NATIVE).read_text())
 methods={m['token']&0xffffff:m for t in native['declarations']for m in t['methods']}
 for owner,relative in SOURCES.items():
  selected={rid:body for rid,(name,body)in BODIES.items()if name==owner}
  if not selected:continue
  source=ROOT/'src/RenderStack'/relative;text=source.read_text()
  for rid,body in selected.items():
   m=methods[rid]
   if rid==0x199D:
    if 'static CameraRenderer()' in text:
     a,start,end=member_body(text,m['token']);attribute=text.rfind('    [Token',0,a)
     text=text[:attribute]+'    // Original generated initializer token=0x0600199D nativeRVA=0x4A87290; field initializer preserves BeforeFieldInit.\n'+text[end:]
    text=text.replace('private static readonly ProfilerMarker CullMarker;', 'private static readonly ProfilerMarker CullMarker = new("[rs] CameraRenderer.Cull");')
    continue
   a,start,end=member_body(text,m['token']);header=text[a:start]
   current=text[start+1:end-1]
   if 'UNRECOVERED IL2CPP BODY'not in current:
    plain='\n'.join(line for line in current.splitlines()if not line.strip().startswith('//'))
    if normalized(plain)!=normalized(body):raise ValueError('Existing body differs '+hex(rid))
   match=re.search(r'RVA\s*=\s*"([^"]+)"',header)
   if match:rva=match[1]
   else:rva=next(b['rva']for b in native['nativeBodies']if m['methodIndex']in b['methodIndices'])
   lines=['// Reimplemented token='+f'0x{m["token"]:08X}'+' nativeRVA='+rva+'.','// Evidence: '+NATIVE+'.']+body.splitlines()
   replacement='{\n'+''.join('        '+line+'\n'for line in lines)+'    }'
   text=text[:start]+replacement+text[end:]
  if owner=='CameraRenderer':text=text.replace('private readonly List<IFeatureRenderer> _renderers;', 'private readonly List<IFeatureRenderer> _renderers = new();')
  for name,value in INITIALIZERS.get(owner,{}).items():
   pattern=r'(private (?:float|CameraClearFlags) '+re.escape(name)+r');'
   text,count=re.subn(pattern,r'\1 = '+value+';',text)
   if count!=1 and normalized(name+' = '+value+';')not in normalized(text):raise ValueError('Initializer differs '+name)
  if owner=='CameraPurpose' and 'using System.Linq;'not in text:text=text.replace('using System;','using System;\nusing System.Linq;')
  preamble,separator,remainder=text.partition('using ')
  preamble='// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.\n// Evidence: '+PROOF+'.\n// Original Token/Address/FieldOffset attributes are retained for navigation.\n\n'
  text=preamble+separator+remainder
  source.write_text(text,encoding='utf-8',newline='\n')
 print(json.dumps({'publishedBodies':len(BODIES)}))
if __name__=='__main__':main()

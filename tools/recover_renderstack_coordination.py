"""Publish original native-backed RenderStack coordination bodies; no client execution."""
import json
from pathlib import Path
import re
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
SOURCE='RenderStackStructure/Core/RenderStack.cs'
NATIVE='evidence/renderstack-coordination-native.json'
PROOF='evidence/renderstack-coordination-recovery.json'
BODIES={6433: 'return "_features";',
 6434: 'return "_renderers";',
 6436: 'return _renderers;',
 6438: 'Action current = m_CamerasChanged;\n'
       'Action previous;\n'
       'do\n'
       '{\n'
       '    previous = current;\n'
       '    Action updated = (Action)Delegate.Combine(previous, value);\n'
       '    current = Interlocked.CompareExchange(ref m_CamerasChanged, updated, previous);\n'
       '}\n'
       'while (!ReferenceEquals(current, previous));',
 6439: 'Action current = m_CamerasChanged;\n'
       'Action previous;\n'
       'do\n'
       '{\n'
       '    previous = current;\n'
       '    Action updated = (Action)Delegate.Remove(previous, value);\n'
       '    current = Interlocked.CompareExchange(ref m_CamerasChanged, updated, previous);\n'
       '}\n'
       'while (!ReferenceEquals(current, previous));',
 6440: '',
 6441: 'if (!profile)\n'
       '{\n'
       '    throw new ArgumentNullException(nameof(profile));\n'
       '}\n'
       'foreach (ImageEffectProfileBase effectProfile in profile.ImageEffects)\n'
       '{\n'
       '    if (!effectProfile)\n'
       '    {\n'
       '        throw new InvalidOperationException("Image effect profile is missing");\n'
       '    }\n'
       '}\n'
       '_profile = profile;\n'
       '_volumeSystem = volumeSystem;\n'
       'if (_volumeSystem != null && _volumeSystem.Stack != null)\n'
       '{\n'
       '    throw new InvalidOperationException("Volume system already belongs to a RenderStack");\n'
       '}\n'
       'Shader.SetGlobalTexture("_ScopeMask", Texture2D.blackTexture);\n'
       '_features = new FeatureSet(_profile.Features);\n'
       '_features.Initialize(this);\n'
       'if (_volumeSystem != null)\n'
       '{\n'
       '    _volumeSystem.Disposed += OnVolumeSystemDisposed;\n'
       '}\n'
       '_volumeSystem?.Attach(this);\n'
       'SubscribeCameraEvents();',
 6442: 'UnsubscribeCameraEvents();\n'
       'm_CamerasChanged = null;\n'
       'while (_renderers.Count > 0)\n'
       '{\n'
       '    UnregisterCamera(_renderers[_renderers.Count - 1].CameraType);\n'
       '}\n'
       'RenderStackVolumeSystem volumeSystem = _volumeSystem;\n'
       '_volumeSystem = null;\n'
       'if (volumeSystem != null)\n'
       '{\n'
       '    volumeSystem.Disposed -= OnVolumeSystemDisposed;\n'
       '    volumeSystem.Dispose();\n'
       '}\n'
       '_features.Dispose();',
 6443: 'return _features.Get<T>();',
 6444: 'foreach (CameraRenderer renderer in _renderers)\n'
       '{\n'
       '    if (renderer.CameraType == cameraType)\n'
       '    {\n'
       '        return renderer;\n'
       '    }\n'
       '}\n'
       'return null;',
 6445: 'return FindRenderer(cameraType)?.GetImageEffect<TImageEffect>();',
 6446: 'return FindRenderer(cameraType)?.GetImageEffect(imageEffectType);',
 6447: 'cameraType = null;\n'
       'if (!camera)\n'
       '{\n'
       '    return false;\n'
       '}\n'
       'CameraRenderer renderer = FindRenderer(camera);\n'
       'if (renderer == null)\n'
       '{\n'
       '    return false;\n'
       '}\n'
       'cameraType = renderer.CameraType;\n'
       'return true;',
 6448: 'if (FindRenderer(cameraInfo.CameraType) != null)\n'
       '{\n'
       '    throw new InvalidOperationException(string.Format("Camera type {0} is already registered", '
       'cameraInfo.CameraType));\n'
       '}\n'
       'CameraOutputSettings settings = FindDefaultSettings(cameraInfo);\n'
       'FeatureContext context = new FeatureContext(cameraInfo, _profile.RenderOrder, settings, '
       'cameraInfo.Presenter);\n'
       'ImageEffects effects = new ImageEffects(context, _profile.ImgEffectsPoint);\n'
       'CameraRenderer renderer = new CameraRenderer(context, effects, cameraInfo.Presenter);\n'
       'renderer.SetAntialiasing(_profile.Antialiasing);\n'
       'renderer.SetUpscaler(_profile.Upscaler);\n'
       'RegisterFeatureRenderers(context, renderer);\n'
       'RegisterImageEffects(effects.Context, renderer);\n'
       '_renderers.Add(renderer);\n'
       'm_CamerasChanged?.Invoke();',
 6449: 'CameraRenderer renderer = FindRenderer(cameraType);\n'
       'if (renderer == null)\n'
       '{\n'
       '    return false;\n'
       '}\n'
       'renderer.Dispose();\n'
       '_renderers.Remove(renderer);\n'
       'm_CamerasChanged?.Invoke();\n'
       'return true;',
 6450: 'FindRenderer(cameraType)?.ApplySettings(settings);',
 6451: 'foreach (CameraRenderer renderer in _renderers)\n'
       '{\n'
       '    renderer.SetAntialiasing(settings.CameraPurpose.IsValid(renderer.CameraType) ? settings : null);\n'
       '}',
 6452: 'FindRenderer(cameraType)?.SetAntialiasing(settings);',
 6453: 'foreach (CameraRenderer renderer in _renderers)\n'
       '{\n'
       '    renderer.SetUpscaler(settings.CameraPurpose.IsValid(renderer.CameraType) ? settings : null);\n'
       '}',
 6454: 'FindRenderer(cameraType)?.SetUpscaler(settings);',
 6455: 'FindRenderer(cameraType)?.SetTemporalShaderKeywords(taaEnabled, dlssEnabled);',
 6456: 'foreach (IFeatureRenderer renderer in _features.CreateRenderers(context))\n'
       '{\n'
       '    cameraRenderer.AddFeatureRenderer(renderer);\n'
       '}',
 6457: 'foreach (ImageEffectProfileBase effectProfile in _profile.ImageEffects)\n'
       '{\n'
       '    if (effectProfile.CameraPurpose.IsValid(cameraRenderer.CameraType))\n'
       '    {\n'
       '        cameraRenderer.AddImageEffect(effectProfile.Create(context));\n'
       '    }\n'
       '}',
 6458: 'using (EarlyUpdateMarker.Auto())\n{\n    _features.EarlyUpdate();\n}',
 6459: 'using (LateUpdateMarker.Auto())\n{\n    _volumeSystem?.Update();\n    _features.LateUpdate();\n}',
 6460: '_volumeSystem.Disposed -= OnVolumeSystemDisposed;\n_volumeSystem = null;',
 6461: '_features.FlushObjects();',
 6462: 'UnsubscribeCameraEvents();\n'
       'Camera.onPreCull += OnCameraPreCull;\n'
       'Camera.onPreRender += OnCameraPreRender;\n'
       'Camera.onPostRender += OnCameraPostRender;',
 6463: 'Camera.onPreCull -= OnCameraPreCull;\n'
       'Camera.onPreRender -= OnCameraPreRender;\n'
       'Camera.onPostRender -= OnCameraPostRender;',
 6464: 'FindRenderer(camera)?.Cull();',
 6465: 'FindRenderer(camera)?.Render();',
 6466: 'FindRenderer(camera)?.PostRender();',
 6467: 'for (int i = 0; i < _renderers.Count; i++)\n'
       '{\n'
       '    if (ReferenceEquals(_renderers[i].Camera, camera))\n'
       '    {\n'
       '        return _renderers[i];\n'
       '    }\n'
       '}\n'
       'return null;',
 6468: 'var state = new _003C_003Ec__DisplayClass47_0 { cameraInfo = cameraInfo };\n'
       'CameraOutputSettingsPair pair = '
       '_profile.OutputSettings.FirstOrDefault(state._003CFindDefaultSettings_003Eb__0);\n'
       'return pair != null ? pair.Settings : new CameraOutputSettings(state.cameraInfo.Camera);',
 6469: 'EarlyUpdateMarker = new ProfilerMarker("[rs] EarlyUpdate");\n'
       'LateUpdateMarker = new ProfilerMarker("[rs] LateUpdate");',
 6470: '',
 6471: 'return pair.CameraType == cameraInfo.CameraType;'}


def main():
    native=json.loads((ROOT/NATIVE).read_text());methods={m['token']&0xffffff:m for t in native['declarations']for m in t['methods']}
    source=ROOT/'src/RenderStack'/SOURCE;text=source.read_text()
    for rid,body in BODIES.items():
        token=0x06000000|rid
        if rid==0x1945:
            if 'static RenderStack()'in text:
                a,start,end=member_body(text,token);attribute=text.rfind('    [Token',0,a)
                text=text[:attribute]+'    // Original initializer token=0x06001945 nativeRVA=0x4A81770; field initializers preserve BeforeFieldInit.\n'+text[end:]
            for name,label in [('EarlyUpdateMarker','EarlyUpdate'),('LateUpdateMarker','LateUpdate')]:
                text=text.replace('private static readonly ProfilerMarker '+name+';', 'private static readonly ProfilerMarker '+name+' = new("[rs] '+label+'");')
            continue
        a,start,end=member_body(text,token);header=text[a:start];current=text[start+1:end-1]
        if 'UNRECOVERED IL2CPP BODY'not in current:
            plain='\n'.join(line for line in current.splitlines()if not line.strip().startswith('//'))
            if normalized(plain)!=normalized(body):raise ValueError('Existing body differs '+hex(rid))
        match=re.search(r'RVA\s*=\s*"([^"]+)"',header)
        rva=match[1]if match else next(r['rva']for r in native['nativeBodies']if methods[rid]['methodIndex']in r['methodIndices'])
        lines=['// Reimplemented token='+f'0x{token:08X}'+' nativeRVA='+rva+'.','// Evidence: '+PROOF+'.']+body.splitlines()
        text=text[:start]+'{\n'+''.join('        '+line+'\n'for line in lines)+'    }'+text[end:]
    text=text.replace('private readonly List<CameraRenderer> _renderers;', 'private readonly List<CameraRenderer> _renderers = new List<CameraRenderer>();')
    if ': this(profile, null)'not in text:text=text.replace('public RenderStack(Profile profile)\n', 'public RenderStack(Profile profile)\n        : this(profile, null)\n')
    for namespace in ['System.Linq','System.Threading']:
        if 'using '+namespace+';'not in text:text=text.replace('using System;', 'using System;\nusing '+namespace+';')
    preamble,sep,remainder=text.partition('using ')
    preamble='// RECOVERED GAME SOURCE. Original native-backed stack construction, camera registry and frame coordination.\n// Evidence: '+PROOF+'.\n// Original identities and prior reviewed leaf comments are retained.\n\n'
    source.write_text(preamble+sep+remainder,encoding='utf-8',newline='\n')
    print(json.dumps({'publishedBodies':len(BODIES)}))


if __name__=='__main__':main()

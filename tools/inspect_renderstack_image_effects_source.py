"""Publish only the original native-bound image-effect method slice."""
from pathlib import Path
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
PROOF = 'evidence/renderstack-image-effects-recovery.json'
NATIVE = 'evidence/renderstack-image-effects-native.json'
SOURCES = {
    'ImageEffectContext': 'RenderStackStructure/Core/ImageEffectContext.cs',
    'ImageEffects': 'RenderStackStructure/Core/ImageEffects.cs',
    'ProfilerMarkers': 'RenderStackStructure/Utils/ProfilerMarkers.cs',
    'IImageEffect': 'RenderStackStructure/Core/IImageEffect.cs',
}
BODIES = {
    0x18BC: ('ImageEffectContext', 'return _featureContext.TargetPool;'),
    0x18BD: ('ImageEffectContext', 'return _featureContext.Camera;'),
    0x18BF: ('ImageEffectContext', 'Source__BackingField = value;'),
    0x18C1: ('ImageEffectContext', 'Destination__BackingField = value;'),
    0x18C2: ('ImageEffectContext', '''
_featureContext = featureContext;
_injectionPoint = injectionPoint;
CommandBuffer__BackingField = commandBuffer;
'''),
    0x18C3: ('ImageEffectContext', '''
Source = source;
Destination = destination;
'''),
    0x18C4: ('ImageEffectContext', '''
RenderTextureDescriptor descriptor = _featureContext.GetActiveTargetDescriptor(_injectionPoint);
return new Vector2Int(descriptor.width, descriptor.height);
'''),
    0x18C5: ('ImageEffectContext', 'return _featureContext.GetActiveTargetDescriptor(_injectionPoint);'),
    0x18C7: ('ImageEffects', 'return "_imageEffects";'),
    0x18C8: ('ImageEffects', '''
foreach (IImageEffect effect in _imageEffects)
{
    if (effect.IsEnabled)
    {
        return true;
    }
}
return false;
'''),
    0x18C9: ('ImageEffects', '''
_featureContext = featureContext;
_injectionPoint = injectionPoint;
_commandBuffer = new CommandBuffer { name = "Image Effects" };
Context__BackingField = new ImageEffectContext(_featureContext, _commandBuffer, _injectionPoint);
CreateTextures();
_featureContext.AddCommandBuffer(_injectionPoint, _commandBuffer);
'''),
    0x18CA: ('ImageEffects', '''
foreach (IImageEffect effect in _imageEffects)
{
    effect.Dispose();
}
_imageEffects.Clear();
_effectsByType.Clear();
RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex1);
RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex2);
_featureContext.RemoveCommandBuffer(_injectionPoint, _commandBuffer);
_commandBuffer.Dispose();
'''),
    0x18CB: ('ImageEffects', '''
CreateTextures();
RenderTextureDescriptor descriptor = _featureContext.GetActiveTargetDescriptor(_injectionPoint);
Vector2Int size = new Vector2Int(descriptor.width, descriptor.height);
foreach (IImageEffect effect in _imageEffects)
{
    effect.NotifySizeChanged(size);
}
'''),
    0x18CC: ('ImageEffects', '''
_imageEffects.Add(imageEffect);
_effectsByType.Clear();
'''),
    0x18CD: ('ImageEffects', '''
if (!_effectsByType.TryGetValue(imageEffectType, out IImageEffect result))
{
    for (int i = 0; i < _imageEffects.Count; i++)
    {
        IImageEffect effect = _imageEffects[i];
        if (imageEffectType.IsAssignableFrom(effect.GetType()))
        {
            result = effect;
            break;
        }
    }
    _effectsByType.Add(imageEffectType, result);
}
return result;
'''),
    0x18CE: ('ImageEffects', '''
RenderTexture source = _tex1;
RenderTexture destination = _tex2;
_commandBuffer.Clear();
if (!HasEnabledEffects)
{
    return;
}
_commandBuffer.Blit(_featureContext.GetCurrentActive(_injectionPoint), source);
foreach (IImageEffect effect in _imageEffects)
{
    if (!effect.IsEnabled)
    {
        continue;
    }
    string name = RenderStackStructure.Utils.ProfilerMarkers.Get(effect.GetType()).Item1;
    _commandBuffer.BeginSample(name);
    Context.Prepare(source, destination);
    RenderResult result = effect.Render(Context);
    _commandBuffer.EndSample(name);
    if (result != RenderResult.Skip)
    {
        RenderTexture temporary = destination;
        destination = source;
        source = temporary;
    }
}
_commandBuffer.Blit(source, _featureContext.GetCameraTarget(_injectionPoint));
'''),
    0x18CF: ('ImageEffects', '''
RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex1);
RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex2);
RenderTextureDescriptor descriptor = _featureContext.GetActiveTargetDescriptor(_injectionPoint);
_tex1 = new RenderTexture(descriptor) { name = "ImgEffectsTex1" };
_tex2 = new RenderTexture(descriptor) { name = "ImgEffectsTex2" };
_tex1.Create();
_tex2.Create();
'''),
    0x1292: ('ProfilerMarkers', '''
if (!Markers.TryGetValue(type, out (string Name, ProfilerMarker Marker) result))
{
    string name = "[rs] " + type.FullName;
    result = (name, new ProfilerMarker(name));
    Markers.Add(type, result);
}
return result;
'''),
    0x18BA: ('IImageEffect', ''),
}
INITIALIZERS = {
    'ImageEffects': {
        'private readonly List<IImageEffect> _imageEffects;': 'private readonly List<IImageEffect> _imageEffects = new List<IImageEffect>();',
        'private readonly Dictionary<Type, IImageEffect> _effectsByType;': 'private readonly Dictionary<Type, IImageEffect> _effectsByType = new Dictionary<Type, IImageEffect>(32);',
    },
    'ProfilerMarkers': {
        'private static readonly Dictionary<Type, (string Name, ProfilerMarker Marker)> Markers;':
            '// Reimplemented token=0x06001293; implicit field initializer preserves BeforeFieldInit.\n'
            '    // Evidence: ' + PROOF + '.\n'
            '    private static readonly Dictionary<Type, (string Name, ProfilerMarker Marker)> Markers = new Dictionary<Type, (string Name, ProfilerMarker Marker)>();',
    },
}


def publish():
    for name, relative in SOURCES.items():
        path = ROOT / 'src/RenderStack' / relative
        text = path.read_text()
        replacements = []
        for rid, (owner, body) in BODIES.items():
            if owner != name:
                continue
            _, start, end = member_body(text, 0x06000000 | rid)
            lines = ['// Reimplemented token=0x%08X; native variants in %s.' % (0x06000000 | rid, NATIVE), '// Evidence: ' + PROOF + '.'] + body.strip().splitlines()
            replacements.append((start, end, '{\n' + '\n'.join('        ' + line for line in lines) + '\n    }'))
        if name == 'ProfilerMarkers' and 'static ProfilerMarkers()' in text:
            declaration, start, end = member_body(text, 0x06001293)
            replacements.append((text.rfind('    [Token', 0, declaration), end, ''))
        for start, end, replacement in sorted(replacements, reverse=True):
            text = text[:start] + replacement + text[end:]
        for before, after in INITIALIZERS.get(name, {}).items():
            if before in text:
                text = text.replace(before, after, 1)
            elif normalized(after) not in normalized(text):
                raise ValueError('field initializer source changed')
        if name != 'IImageEffect':
            text = text[text.index('using System;'):]
            text = '// RECOVERED GAME SOURCE. Original native-backed image-effect and profiler orchestration.\n// Evidence: ' + PROOF + '.\n// Original Token/Address/FieldOffset attributes and reviewed leaf comments are retained.\n\n' + text
        path.write_text(text.rstrip() + '\n', encoding='utf-8', newline='\n')


if __name__ == '__main__':
    publish()

"""Publish/check reviewed native-backed volume component source bodies."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body, normalized as base_normalized

ROOT = Path(__file__).resolve().parents[1]
NATIVE = 'evidence/renderstack-volume-components-native.json'
FILES = {0xF19: 'RenderStackGlobalVolume.cs', 0xF1C: 'RenderStackPlayerVolume.cs', 0xF1D: 'RenderStackPlayerVolume.cs'}
BODIES = {
    0xF19: '',
    0xF1C: '_weight = Mathf.Clamp01(value);',
    0xF1D: '',
    0xF8D: '''float distance = Mathf.Max(0f, value);
        if (_blendDistance == distance)
        {
            return;
        }
        VolumeZoneGeometry.Data data = Prepare(distance);
        Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> changed = m_GeometryChanged;
        _blendDistance = distance;
        changed?.Invoke(this, data);''',
    0xF8E: 'return _bottomOpacity;',
    0xF8F: 'return _topOpacity;',
    0xF90: '''return (byte)(_bottomOpacity.x == 1f && _bottomOpacity.y == 1f && _bottomOpacity.z == 1f && _bottomOpacity.w == 1f
            && _topOpacity.x == 1f && _topOpacity.y == 1f && _topOpacity.z == 1f && _topOpacity.w == 1f ? 1 : 0);''',
    0xF95: 'BindTo(FindVolume(excluded));',
    0xF96: '''value = Mathf.Clamp01(value);
        Vector4 opacity = new Vector4(value, value, value, value);
        SetOpacity(opacity, opacity);''',
    0xF97: '''bottom = Mathf.Clamp01(bottom);
        top = Mathf.Clamp01(top);
        SetOpacity(new Vector4(bottom, bottom, bottom, bottom), new Vector4(top, top, top, top));''',
    0xF98: '''value = Mathf.Clamp01(value);
        int index = (int)corner;
        if (GetOpacity(index) == value)
        {
            return;
        }
        if (index < 4)
        {
            _bottomOpacity[index] = value;
        }
        else
        {
            _topOpacity[index - 4] = value;
        }
        m_BlendChanged?.Invoke(this);''',
    0xF99: '''VolumeZoneGeometry.Data data = Prepare();
        m_GeometryChanged?.Invoke(this, data);''',
    0xF9A: 'return GetOpacity((int)corner);',
    0xF9B: '''if (_bottomOpacity.x == bottom.x && _bottomOpacity.y == bottom.y && _bottomOpacity.z == bottom.z && _bottomOpacity.w == bottom.w
            && _topOpacity.x == top.x && _topOpacity.y == top.y && _topOpacity.z == top.z && _topOpacity.w == top.w)
        {
            return;
        }
        Action<RenderStackVolumeZone> changed = m_BlendChanged;
        _bottomOpacity = bottom;
        _topOpacity = top;
        changed?.Invoke(this);''',
    0xF9C: '''if (!isActiveAndEnabled)
        {
            volume = null;
        }
        if (ReferenceEquals(_volume, volume))
        {
            return;
        }
        if (_volume)
        {
            _volume.Remove(this);
        }
        _volume = volume;
        if (volume)
        {
            volume.Add(this);
        }''',
    0xF9D: 'return corner < 4 ? _bottomOpacity[corner] : _topOpacity[corner - 4];',
    0xF9E: 'return Prepare(_blendDistance);',
    0xF9F: '''Unity.Mathematics.float4x4 localToWorld = transform.localToWorldMatrix;
        Unity.Mathematics.float4x4 worldToLocal = transform.worldToLocalMatrix;
        if (VolumeZoneGeometry.TryCreate(localToWorld, worldToLocal, blendDistance, _bottomOpacity, _topOpacity, out VolumeZoneGeometry.Data data, out VolumeZoneGeometry.Error error))
        {
            return data;
        }
        throw new InvalidOperationException("Volume zone " + name + " has " + VolumeZoneGeometry.Message(error));''',
    0xFA0: '''if (gameObject.TryGetComponent(out RenderStackVolume volume) && !ReferenceEquals(volume, excluded))
        {
            return null;
        }
        Transform parent = transform.parent;
        while (parent)
        {
            if (parent.gameObject.TryGetComponent(out volume) && !ReferenceEquals(volume, excluded))
            {
                return volume.IsLocal ? volume : null;
            }
            parent = parent.parent;
        }
        return null;''',
    0xFA1: 'Bind(null);',
    0xFA2: 'BindTo(null);',
    0xFA3: '''foreach (RenderStackVolumeZone zone in GetComponentsInChildren<RenderStackVolumeZone>())
        {
            zone.Bind(null);
            if (zone.isActiveAndEnabled && zone._volume)
            {
                zone.NotifyTransformChanged();
            }
        }''',
    0xFA4: '',
}
for rid, field, delegate, operation in [
    (0xF91, 'm_BlendChanged', 'Action<RenderStackVolumeZone>', 'Combine'),
    (0xF92, 'm_BlendChanged', 'Action<RenderStackVolumeZone>', 'Remove'),
    (0xF93, 'm_GeometryChanged', 'Action<RenderStackVolumeZone, VolumeZoneGeometry.Data>', 'Combine'),
    (0xF94, 'm_GeometryChanged', 'Action<RenderStackVolumeZone, VolumeZoneGeometry.Data>', 'Remove'),
]:
    BODIES[rid] = f'''{delegate} previous = {field};
        {delegate} snapshot;
        do
        {{
            snapshot = previous;
            {delegate} changed = ({delegate})Delegate.{operation}(snapshot, value);
            previous = Interlocked.CompareExchange(ref {field}, changed, snapshot);
        }} while (!ReferenceEquals(previous, snapshot));'''


def normalized(text):
    return re.sub(r',(?=\})', '', base_normalized(text))


def path(rid):
    return ROOT / 'src/RenderStack/RenderStackStructure/Volumes' / FILES.get(rid, 'RenderStackVolumeZone.cs')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    for source in sorted({path(rid) for rid in BODIES}):
        text = source.read_text()
        for rid, body in BODIES.items():
            if path(rid) != source:
                continue
            token = 0x06000000 | rid
            attr, start, end = member_body(text, token)
            match = re.search(r'RVA = "([^"]+)"', text[attr:start])
            expected = f'// Reimplemented token=0x{token:08X} nativeRVA={match[1]}.\n// Evidence: {NATIVE}.\n' + body
            current = text[start + 1:end - 1]
            if args.apply and 'UNRECOVERED IL2CPP BODY' in current:
                text = text[:start] + '{\n' + expected + '\n}' + text[end:]
            elif normalized(current) != normalized(expected):
                raise ValueError(f'reviewed body differs: {token:X}')
        if args.apply:
            text = text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.\n// Evidence: evidence/renderstack-leaf-accessors-recovery.json.', '// REVIEWED GAME SOURCE. Volume component behavior recovered from native code.\n// Evidence: evidence/renderstack-volume-components-recovery.json and renderstack-leaf-accessors-recovery.json.')
            if source.name == 'RenderStackVolumeZone.cs':
                if 'using System.Threading;' not in text:
                    text = text.replace('using System.Runtime.InteropServices;\n', 'using System.Runtime.InteropServices;\nusing System.Threading;\n')
                text = text.replace('private Vector4 _bottomOpacity;', 'private Vector4 _bottomOpacity = Vector4.one;').replace('private Vector4 _topOpacity;', 'private Vector4 _topOpacity = Vector4.one;')
                text = text.replace('[Optional] RenderStackVolume excluded', 'RenderStackVolume excluded = null')
            if source.name == 'RenderStackPlayerVolume.cs':
                text = text.replace('private float _weight;', 'private float _weight = 1f;')
            source.write_text(text, encoding='utf-8', newline='\n')
    print(f'RENDERSTACK_VOLUME_COMPONENTS_SOURCE_OK methods={len(BODIES)} applied={args.apply}')


if __name__ == '__main__':
    main()

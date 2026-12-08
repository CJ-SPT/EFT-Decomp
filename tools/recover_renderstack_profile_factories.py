"""Install native-backed generic profile factory and quality container bodies."""
import argparse
from pathlib import Path
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
NATIVE = 'evidence/renderstack-profile-factories-native.json'
PROOF = 'evidence/renderstack-profile-factories-recovery.json'
SOURCES = {
    'FeatureProfile': 'RenderStackStructure/Data/FeatureProfile.cs',
    'ImageEffectProfile': 'RenderStackStructure/Data/ImageEffectProfile.cs',
    'QualitySettings': 'RenderStackStructure/Data/QualitySettings.cs',
}
BODIES = {
    0x1862: ('FeatureProfile', 'return CreateInternal();'),
    0x1864: ('FeatureProfile', ''),
    0x1869: ('ImageEffectProfile', 'return typeof(TEffect);'),
    0x186A: ('ImageEffectProfile', 'return CreateInternal(context);'),
    0x186C: ('ImageEffectProfile', ''),
    0x1884: ('QualitySettings', 'return _default;'),
    0x1885: ('QualitySettings', 'return Get(_default);'),
    0x1886: ('QualitySettings', '''foreach (Container container in _containers)
{
    if (container.Matches(key))
    {
        return container.Data;
    }
}
return null;'''),
    0x1887: ('QualitySettings', '''Array values = Enum.GetValues(typeof(TQuality));
if (_containers == null || _containers.Length != values.Length)
{
    _containers = new Container[values.Length];
    for (int i = 0; i < values.Length; i++)
    {
        _containers[i] = new Container((TQuality)values.GetValue(i));
    }
}'''),
    0x1888: ('QualitySettings', ''),
    0x1889: ('QualitySettings', ''),
    0x188A: ('QualitySettings', 'return _data;'),
    0x188B: ('QualitySettings', '_quality = quality;'),
    0x188C: ('QualitySettings', 'return _quality.CompareTo(quality) == 0;'),
}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    texts = {name: (ROOT / 'src/RenderStack' / path).read_text(encoding='utf-8-sig') for name, path in SOURCES.items()}
    for rid, (name, body) in BODIES.items():
        text = texts[name]
        _, start, end = member_body(text, 0x06000000 | rid)
        token = 0x06000000 | rid
        indent = '            ' if text[:start].rstrip().endswith('get') else '        '
        # Container is one additional source nesting level.
        if rid in (0x188B, 0x188C):
            indent = '            '
        if rid == 0x188A:
            indent = '                '
        content = f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'
        if body:
            content += '\n' + body
        texts[name] = text[:start] + '{\n' + '\n'.join(indent + line for line in content.splitlines()) + '\n' + indent[:-4] + '}' + text[end:]
    for name, text in texts.items():
        text = text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.', f'// NATIVE-BACKED GAME SOURCE. Generic profile factories and quality serialization; abstract contracts retained.\n// Evidence: {PROOF}.', 1)
        if args.apply:
            (ROOT / 'src/RenderStack' / SOURCES[name]).write_text(text.rstrip() + '\n', encoding='utf-8', newline='\n')
    print(f'{len(BODIES)} native-backed generic bodies; apply={args.apply}')


if __name__ == '__main__':
    main()

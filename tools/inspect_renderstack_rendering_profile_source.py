"""Publish only the original native-bound rendering-profile slice."""
from pathlib import Path
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
NATIVE = 'evidence/renderstack-rendering-profile-native.json'
PROOF = 'evidence/renderstack-rendering-profile-recovery.json'
SOURCES = {'Profile': 'RenderStackStructure/Data/Profile.cs',
    'CameraOutputSettingsPair': 'RenderStackStructure/Data/CameraOutputSettingsPair.cs',
    'ImageEffectProfileBase': 'RenderStackStructure/Data/ImageEffectProfileBase.cs'}
BODIES = {
    0x185D: ('CameraOutputSettingsPair', ''),
    0x1871: ('ImageEffectProfileBase', ''),
    0x1872: ('Profile', 'return _features;'),
    0x1873: ('Profile', 'return _imageEffects;'),
    0x1877: ('Profile', 'return _outputSettings;'),
    0x1879: ('Profile', 'return _features;'),
    0x187A: ('Profile', 'return _imageEffects;'),
    0x187B: ('Profile', '_antialiasing = antialiasing;'),
    0x187C: ('Profile', '_upscaler = upscaler;'),
    0x187D: ('Profile', '_features.Add(featureProfile);'),
    0x187E: ('Profile', '_features.Remove(featureProfile);'),
    0x187F: ('Profile', '_features = new List<FeatureProfileBase>(features);'),
    0x1880: ('Profile', '_imageEffects.Add(effectProfile);'),
    0x1881: ('Profile', '_imageEffects.Remove(effectProfile);'),
    0x1882: ('Profile', '_imageEffects = new List<ImageEffectProfileBase>(effects);'),
    0x1883: ('Profile', ''),
}
INITIALIZERS = {'ImageEffectProfileBase': {'private bool _isEnabled;': 'private bool _isEnabled = true;'}}
LEAVES = {
    0x185B: ('CameraOutputSettingsPair', 'return this._cameraType;'),
    0x185C: ('CameraOutputSettingsPair', 'return this._settings;'),
    0x186D: ('ImageEffectProfileBase', 'return this._cameraPurpose;'),
    0x186E: ('ImageEffectProfileBase', 'return this._isEnabled;'),
    0x1874: ('Profile', 'return this._upscaler;'),
    0x1875: ('Profile', 'return this._antialiasing;'),
    0x1876: ('Profile', 'return this._orderProfile;'),
    0x1878: ('Profile', 'return this._imageEffectsPoint;'),
}


def publish():
    for name, source in SOURCES.items():
        path = ROOT / 'src/RenderStack' / source
        text = path.read_text()
        for rid, (owner, body) in BODIES.items():
            if owner != name:
                continue
            _, start, end = member_body(text, 0x06000000 | rid)
            lines = [f'// Reimplemented token=0x{0x06000000 | rid:08X}; original native variants in {NATIVE}.', '// Evidence: ' + PROOF + '.'] + body.splitlines()
            text = text[:start] + '{\n' + ''.join('        ' + line + '\n' for line in lines) + '    }' + text[end:]
        for before, after in INITIALIZERS.get(name, {}).items():
            if before in text:
                text = text.replace(before, after, 1)
            elif normalized(after) not in normalized(text):
                raise ValueError('native instance initializer representation changed')
        text = text[text.index('using System;'):]
        text = '// NATIVE-BACKED GAME SOURCE. Rendering profile data and list mutation; original reviewed leaves retained.\n// Evidence: ' + PROOF + '.\n// Original Token/Address/FieldOffset attributes remain navigation identities.\n\n' + text
        path.write_text(text.rstrip() + '\n', encoding='utf-8', newline='\n')


if __name__ == '__main__':
    publish()

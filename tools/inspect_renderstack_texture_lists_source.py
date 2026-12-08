"""Publish/check reviewed native-backed texture-list source bodies."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body, normalized as base_normalized

ROOT = Path(__file__).resolve().parents[1]
NATIVE = 'evidence/renderstack-texture-lists-native.json'
BODIES = {
    0x1AC4: '''Width = width;
        Height = height;
        Format = format;
        MipCount = mipCount;
        IsDataSRGB = isDataSRGB;''',
    0x1AC5: 'return None__BackingField;',
    0x1AC6: 'return Width > 0 && Height > 0 && MipCount > 0;',
    0x1AC7: 'return new Texture2DDescriptor(texture.width, texture.height, texture.graphicsFormat, texture.mipmapCount, texture.isDataSRGB);',
    0x1AC8: 'return Width == other.Width && Height == other.Height && Format == other.Format && MipCount == other.MipCount && IsDataSRGB == other.IsDataSRGB;',
    0x1AC9: 'return obj is Texture2DDescriptor other && Equals(other);',
    0x1ACA: 'return unchecked(((((Width * 397) ^ Height) * 397 ^ (int)Format) * 397 ^ MipCount) * 397 ^ (IsDataSRGB ? 1 : 0));',
    0x1ACB: 'None__BackingField = default;',
    0x1ACC: 'return _refs.Count;',
    0x1ACE: '''if (!descriptor.IsValid)
        {
            throw new ArgumentException("[rs] Texture list requires a valid texture descriptor.", nameof(descriptor));
        }
        _descriptor = descriptor;
        _sampler = sampler;
        _exactCapacity = exactCapacity;''',
    0x1ACF: '''if (!texture)
        {
            throw new ArgumentException("[rs] Texture list requires a valid Texture2D.", nameof(texture));
        }
        if (_refs.TryGetValue(texture, out int count))
        {
            _refs[texture] = unchecked(count + 1);
            return _slices[texture];
        }
        if (!Texture2DDescriptor.From(texture).Equals(_descriptor))
        {
            throw new ArgumentException("[rs] Texture '" + texture.name + "' does not match this texture list descriptor.", nameof(texture));
        }
        int slice;
        if (_freeSlices.Count == 0)
        {
            slice = _textures.Count;
            _textures.Add(texture);
        }
        else
        {
            slice = _freeSlices.Pop();
            _textures[slice] = texture;
        }
        _slices.Add(texture, slice);
        _refs.Add(texture, 1);
        _mipLimitDirty = true;
        _dirtySlices.Add(slice);
        if (_textures.Count > _capacity)
        {
            _rebuildRequested = true;
        }
        return slice;''',
    0x1AD0: 'return _slices[texture];',
    0x1AD1: '''if (_slices.TryGetValue(texture, out int slice))
        {
            _dirtySlices.Add(slice);
            _mipLimitDirty = true;
        }''',
    0x1AD2: '''int count = unchecked(_refs[texture] - 1);
        if (count > 0)
        {
            _refs[texture] = count;
            return;
        }
        int slice = _slices[texture];
        _refs.Remove(texture);
        _slices.Remove(texture);
        _textures[slice] = null;
        _dirtySlices.Remove(slice);
        _freeSlices.Push(slice);
        _mipLimitDirty = true;''',
    0x1AD3: '''_mipLimitDirty |= mipSettingsChanged;
        textureArrayChanged = false;
        if (!_rebuildRequested && !_mipLimitDirty && _dirtySlices.Count == 0)
        {
            return false;
        }
        int mipLimit = _mipLimitDirty ? SelectMipLimit() : _mipLimit;
        int dirtyCount = _dirtySlices.Count;
        textureArrayChanged = _rebuildRequested || mipLimit != _mipLimit;
        if (textureArrayChanged)
        {
            RebuildArray(mipLimit);
        }
        else
        {
            foreach (int slice in _dirtySlices)
            {
                CopyTextureToArray(_textures[slice], _array, slice, _mipLimit);
            }
            _dirtySlices.Clear();
        }
        _mipLimitDirty = false;
        return textureArrayChanged || dirtyCount > 0;''',
    0x1AD4: '''if (_disposed)
        {
            return;
        }
        _disposed = true;
        RenderStackUtils.SafeDestroy(_array);
        RenderStackUtils.SafeDestroy(_pendingArray);
        _pendingArray = null;
        _array = null;
        _textures.Clear();
        _slices.Clear();
        _refs.Clear();
        _dirtySlices.Clear();
        _freeSlices.Clear();''',
    0x1AD5: '''int mipLimit = 0;
        bool missing = false;
        foreach (Texture2D texture in _refs.Keys)
        {
            if (!texture)
            {
                missing = true;
                continue;
            }
            mipLimit = Math.Max(mipLimit, GetTextureMipLimit(texture));
        }
        return missing ? Math.Max(_mipLimit, mipLimit) : mipLimit;''',
    0x1AD6: '''int mipOffset = unchecked(mipLimit - _mipLimit);
        int capacity = _exactCapacity ? Math.Max(1, _textures.Count) : Mathf.NextPowerOfTwo(Math.Max(1, _textures.Count));
        RenderStackUtils.SafeDestroy(_pendingArray);
        _pendingArray = CreateTextureArray(_descriptor, capacity, mipLimit);
        _pendingArray.hideFlags = (HideFlags)61;
        if (_sampler.HasValue)
        {
            _sampler.GetValueOrDefault().Apply(_pendingArray);
        }
        _pendingArray.Apply(false, true);
        foreach (KeyValuePair<Texture2D, int> pair in _slices)
        {
            if (CanCopyFrom(_array, _pendingArray, pair.Value, mipOffset))
            {
                Copy(_array.graphicsTexture, pair.Value, mipOffset, _pendingArray, pair.Value);
            }
            else
            {
                CopyTextureToArray(pair.Key, _pendingArray, pair.Value, mipLimit);
            }
        }
        RenderStackUtils.SafeDestroy(_array);
        _array = _pendingArray;
        _pendingArray = null;
        _capacity = capacity;
        _mipLimit = mipLimit;
        _dirtySlices.Clear();
        _rebuildRequested = false;''',
    0x1AD7: 'return previous && slice < previous.depth && !_dirtySlices.Contains(slice) && mipOffset >= 0 && unchecked(previous.mipmapCount - mipOffset) >= destination.mipmapCount;',
    0x1AD8: '''if (!SystemInfo.supports2DArrayTextures || (SystemInfo.copyTextureSupport & (CopyTextureSupport)4) == 0)
        {
            throw new NotSupportedException("[rs] Native texture arrays are unavailable.");
        }
        if (capacity > SystemInfo.maxTextureArraySlices)
        {
            throw new NotSupportedException("[rs] Texture array layer count exceeds the device limit.");
        }
        return new Texture2DArray(Math.Max(1, descriptor.Width >> mipLimit), Math.Max(1, descriptor.Height >> mipLimit), capacity,
            descriptor.Format, (UnityEngine.Experimental.Rendering.TextureCreationFlags)5, Math.Max(1, unchecked(descriptor.MipCount - mipLimit)), default);''',
    0x1AD9: '''int textureMipLimit = GetTextureMipLimit(texture);
        if (textureMipLimit > mipLimit)
        {
            throw new InvalidOperationException(string.Format("[rs] Texture '{0}' active mipmap limit ({1}) exceeds array mipmap limit ({2}).", texture.name, textureMipLimit, mipLimit));
        }
        Copy(texture.graphicsTexture, 0, unchecked(mipLimit - textureMipLimit), textureArray, slice);''',
    0x1ADA: '''for (int mip = 0; mip < destination.mipmapCount; mip++)
        {
            Graphics.CopyTexture(source, sourceSlice, unchecked(mip + mipOffset), destination.graphicsTexture, destinationSlice, mip);
        }''',
    0x1ADB: '''int mipLimit = texture.activeMipmapLimit;
        int maximum = Math.Max(0, unchecked(texture.mipmapCount - 1));
        return mipLimit < 0 ? 0 : Math.Min(mipLimit, maximum);''',
    0x1ADC: 'return _sources.Count;',
    0x1ADF: 'return !_disposed && !_automaticDirty;',
    0x1AE0: 'return _arrays;',
    0x1AE2: '''_sampler = sampler;
        _exactCapacity = exactCapacity;
        _globalMipLimit = -1;''',
    0x1AE3: '''ThrowIfDisposed();
        if (!texture)
        {
            throw new ArgumentException("[rs] Texture storage requires a valid Texture2D.", nameof(texture));
        }
        if (_sourceIds.TryGetValue(texture, out int index))
        {
            return index;
        }
        index = _sources.Count;
        _sources.Add(texture);
        _sourceIds.Add(texture, index);
        _automaticDirty = true;
        return index;''',
    0x1AE4: 'return _sourceIds.TryGetValue(texture, out int index) ? index : -1;',
    0x1AE5: '''ThrowIfDisposed();
        if (!_lists.TryGetValue(descriptor, out Texture2DList list))
        {
            list = new Texture2DList(descriptor, _sampler, _exactCapacity);
            _lists.Add(descriptor, list);
        }
        return list;''',
    0x1AE6: '''ThrowIfDisposed();
        int globalMipLimit = QualitySettings.globalTextureMipmapLimit;
        bool mipSettingsChanged = _globalMipLimit != globalMipLimit;
        if (mipSettingsChanged && _sources.Count > 0)
        {
            DisposeAutomatic();
            _automaticDirty = true;
        }
        bool changed = false;
        textureArrayChanged = false;
        foreach (Texture2DList list in _lists.Values)
        {
            if (list.Count != 0)
            {
                changed |= list.UpdateIfNeeded(mipSettingsChanged, out bool arrayChanged);
                textureArrayChanged |= arrayChanged;
            }
        }
        if (_automaticDirty)
        {
            UpdateAutomatic();
            changed = true;
            textureArrayChanged = true;
        }
        if (textureArrayChanged)
        {
            Version = unchecked(Version + 1);
        }
        _globalMipLimit = globalMipLimit;
        return changed;''',
    0x1AE7: '''if (_disposed)
        {
            return;
        }
        _disposed = true;
        DisposeAutomatic();
        foreach (Texture2DList list in _lists.Values)
        {
            list.Dispose();
        }
        _lists.Clear();
        _sources.Clear();
        _sourceIds.Clear();''',
    0x1AE8: '''GroupTextures();
        for (int i = 0; i < _automaticLists.Count; i++)
        {
            Texture2DList list = _automaticLists[i];
            list.UpdateIfNeeded(false, out _);
            _arrays[i] = list.Array;
        }
        _bindings?.Dispose();
        _bindings = null;
        _bindings = new ComputeBuffer(_bindingData.Count, 16, (ComputeBufferType)16);
        _bindings.SetData(_bindingData);
        _automaticDirty = false;''',
    0x1AE9: '''for (int i = _bindingData.Count; i < _sources.Count; i++)
        {
            Texture2D texture = _sources[i];
            if (!texture)
            {
                throw new InvalidOperationException("[rs] Texture storage source was unloaded before rebuilding arrays.");
            }
            Texture2DDescriptor descriptor = Texture2DDescriptor.From(texture);
            var key = (descriptor, Texture2DList.GetTextureMipLimit(texture));
            if (!_groups.TryGetValue(key, out int group))
            {
                group = _automaticLists.Count;
                _groups.Add(key, group);
                _automaticLists.Add(new Texture2DList(descriptor, _sampler, _exactCapacity));
                _arrays.Add(null);
            }
            int slice = _automaticLists[group].Add(texture);
            _bindingData.Add(new Vector4(group, slice, 0f, 0f));
        }''',
    0x1AEA: '''foreach (Texture2DList list in _automaticLists)
        {
            list.Dispose();
        }
        _automaticLists.Clear();
        _groups.Clear();
        _bindingData.Clear();
        _arrays.Clear();
        _bindings?.Dispose();
        _bindings = null;''',
    0x1AEB: '''if (_disposed)
        {
            throw new ObjectDisposedException(nameof(Texture2DListStorage));
        }''',
    0x1AEC: '''Filter = filter;
        WrapU = wrapU;
        WrapV = wrapV;
        WrapW = wrapW;
        AnisoLevel = anisoLevel;
        MipMapBias = mipMapBias;''',
    0x1AED: '''texture.filterMode = Filter;
        texture.wrapModeU = WrapU;
        texture.wrapModeV = WrapV;
        texture.wrapModeW = WrapW;
        texture.anisoLevel = AnisoLevel;
        texture.mipMapBias = MipMapBias;''',
}

INITIALIZERS = {
    'Texture2DList.cs': {'_textures': 'new List<Texture2D>()', '_slices': 'new Dictionary<Texture2D, int>()', '_refs': 'new Dictionary<Texture2D, int>()',
        '_dirtySlices': 'new HashSet<int>()', '_freeSlices': 'new Stack<int>()', '_mipLimit': '-1', '_mipLimitDirty': 'true'},
    'Texture2DListStorage.cs': {'_lists': 'new Dictionary<Texture2DDescriptor, Texture2DList>()', '_sources': 'new List<Texture2D>()',
        '_sourceIds': 'new Dictionary<Texture2D, int>()', '_arrays': 'new List<Texture2DArray>()', '_automaticLists': 'new List<Texture2DList>()',
        '_groups': 'new Dictionary<(Texture2DDescriptor, int), int>()', '_bindingData': 'new List<Vector4>()'},
}


def path(rid):
    name = 'Texture2DDescriptor' if rid <= 0x1ACB else 'Texture2DList' if rid <= 0x1ADB else 'Texture2DListStorage' if rid <= 0x1AEB else 'TextureSamplerState'
    return ROOT / 'src/RenderStack/RenderStackStructure/Core/Collections' / (name + '.cs')


def normalized(text):
    return re.sub(r',(?=\})', '', base_normalized(text))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    for source in sorted({path(rid) for rid in BODIES}):
        text = source.read_text()
        for rid, body in BODIES.items():
            if path(rid) != source:
                continue
            if rid == 0x1ACB:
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
            if source.name == 'Texture2DDescriptor.cs':
                token = 0x06001ACB
                if '[Token(Token = "0x6001ACB")]' in text:
                    attr, start, end = member_body(text, token)
                    token_start = text.rfind('    [Token(', 0, attr)
                    if token_start < 0 or 'static Texture2DDescriptor()' not in text[attr:start]:
                        raise ValueError('static constructor publication shape changed')
                    text = text[:token_start] + text[end:]
                text = text.replace('private static readonly Texture2DDescriptor None__BackingField;',
                    '// Reimplemented token=0x06001ACB nativeRVA=0x4A92830.\n    // Evidence: ' + NATIVE + '.\n    // The compiler emits the original .cctor from this initializer, preserving BeforeFieldInit.\n    private static readonly Texture2DDescriptor None__BackingField = default;')
            for field, expression in INITIALIZERS.get(source.name, {}).items():
                if normalized(field + ' = ' + expression + ';') in normalized(text):
                    continue
                text, count = re.subn(r'(private (?:readonly )?[^;\n]+ ' + field + r');', r'\1 = ' + expression + ';', text)
                if count != 1:
                    raise ValueError('initializer publication shape changed: ' + field)
            if source.name == 'Texture2DList.cs':
                if 'using RenderStackStructure.Utils;' not in text:
                    text = text.replace('using UnityEngine;\n', 'using UnityEngine;\nusing RenderStackStructure.Utils;\n')
            text = text.replace('[Optional] TextureSamplerState? sampler', 'TextureSamplerState? sampler = null')
            text = re.sub(r'// (?:MIXED GAME SOURCE[^\n]*|UNRECOVERED SOURCE DECLARATION[^\n]*)\n// [^\n]*',
                '// REVIEWED GAME SOURCE. Native-backed texture list storage, descriptors and sampling.\n// Evidence: evidence/renderstack-texture-lists-recovery.json and renderstack-leaf-accessors-recovery.json.', text, count=1)
            source.write_text(text)
        if source.name == 'Texture2DDescriptor.cs' and (normalized('private static readonly Texture2DDescriptor None__BackingField = default;') not in normalized(text)
                or 'static Texture2DDescriptor()' in text):
            raise ValueError('native BeforeFieldInit static initializer representation changed')
    print(f'RENDERSTACK_TEXTURE_LISTS_SOURCE_OK methods={len(BODIES)} applied={args.apply}')


if __name__ == '__main__':
    main()

"""Publish/check original native-backed atlas bodies without touching shared ledgers."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body, normalized as base_normalized

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'src/RenderStack/RenderStackStructure/Core/Collections/Texture2DAtlas.cs'
NATIVE = 'evidence/renderstack-texture-atlas-native.json'
BODIES = {
    0x1AA9: '''if ((pageSize & unchecked(pageSize - 1)) != 0 || (minSize & unchecked(minSize - 1)) != 0 || minSize < BlockSize || minSize > pageSize)
        {
            throw new ArgumentException("[rs] Texture2DAtlas requires power of two sizes with minSize in [4, pageSize].");
        }
        _pageSize = pageSize;
        _minSize = minSize;
        _pageMipCount = unchecked(Mathf.RoundToInt(Mathf.Log(minSize / BlockSize, 2f)) + 1);
        _sampler = sampler;''',
    0x1AAA: '''if (!texture)
        {
            throw new ArgumentException("[rs] Texture2DAtlas requires a valid Texture2D.", nameof(texture));
        }
        if (_refs.TryGetValue(texture, out int count))
        {
            _refs[texture] = unchecked(count + 1);
        }
        else
        {
            Place(texture);
            _refs.Add(texture, 1);
            _sourceMipLimit = Math.Max(_sourceMipLimit, Texture2DList.GetTextureMipLimit(texture));
        }''',
    0x1AAB: '''int count = unchecked(_refs[texture] - 1);
        if (count > 0)
        {
            _refs[texture] = count;
            return;
        }
        _refs.Remove(texture);
        _free.Add(_regions[texture]);
        _regions.Remove(texture);
        _dirty.Remove(texture);''',
    0x1AAC: '''if (_regions.TryGetValue(texture, out Region region))
        {
            if (region.Rect.size != Size(texture))
            {
                Place(texture);
            }
            else
            {
                _dirty.Add(texture);
            }
        }''',
    0x1AAD: '''RectInt rect = _regions[texture].Rect;
        float pageSize = _pageSize;
        return new Vector4(rect.width / pageSize, rect.height / pageSize, rect.x / pageSize, rect.y / pageSize);''',
    0x1AAE: 'return _regions[texture].Page;',
    0x1AAF: '''textureArrayChanged = false;
        if (_regions.Count == 0)
        {
            return false;
        }
        int mipLimit = GetArrayMipLimit();
        if (!_array || _array.depth != _pageCount || mipLimit != _mipLimit)
        {
            RebuildArray(mipLimit);
            textureArrayChanged = true;
        }
        if (_dirty.Count == 0)
        {
            return textureArrayChanged;
        }
        foreach (Texture2D texture in _dirty)
        {
            if (texture)
            {
                CopyToPage(texture, _regions[texture]);
            }
        }
        _dirty.Clear();
        return true;''',
    0x1AB0: '''RenderStackUtils.SafeDestroy(_array);
        _array = null;''',
    0x1AB1: 'return new Vector2Int(texture.width, texture.height);',
    0x1AB2: '''Validate(texture);
        if (_regions.TryGetValue(texture, out Region previous))
        {
            _free.Add(previous);
        }
        _regions[texture] = Allocate(Size(texture));
        _dirty.Add(texture);''',
    0x1AB3: '''if (!IsRegionSize(texture.width) || !IsRegionSize(texture.height))
        {
            throw new ArgumentException(string.Format("[rs] Texture '{0}' sides must be powers of two in [{1}, {2}].", texture.name, _minSize, _pageSize), nameof(texture));
        }
        if (_format == GraphicsFormat.None)
        {
            _format = texture.graphicsFormat;
        }
        else if (texture.graphicsFormat != _format)
        {
            throw new ArgumentException(string.Format("[rs] Texture '{0}' does not match the atlas format {1}.", texture.name, _format), nameof(texture));
        }''',
    0x1AB4: 'return (size & unchecked(size - 1)) == 0 && size >= _minSize && size <= _pageSize;',
    0x1AB5: '''int index = BestFree(size);
        Region region = index >= 0 ? TakeFree(index) : AddPage();
        while (region.Rect.size != size)
        {
            int heightRatio = region.Rect.height / size.y;
            bool alongWidth = region.Rect.width / size.x >= heightRatio;
            (Region first, Region second) = region.Split(alongWidth);
            _free.Add(second);
            region = first;
        }
        return region;''',
    0x1AB6: '''int best = -1;
        for (int i = 0; i < _free.Count; i++)
        {
            if (_free[i].Fits(size) && (best < 0 || _free[i].IsBetterThan(_free[best])))
            {
                best = i;
            }
        }
        return best;''',
    0x1AB7: '''Region region = _free[index];
        _free.RemoveAt(index);
        return region;''',
    0x1AB8: '''int page = _pageCount;
        _pageCount = unchecked(page + 1);
        return new Region(page, new RectInt(0, 0, _pageSize, _pageSize));''',
    0x1AB9: '''int mipLimit = Math.Max(MinMipLimit, _sourceMipLimit);
        return mipLimit < 0 ? 0 : Math.Min(mipLimit, unchecked(_pageMipCount - 1));''',
    0x1ABA: '''Texture2DArray previous = _array;
        _array = CreateArray(mipLimit);
        if (previous && mipLimit >= _mipLimit)
        {
            CopyPages(previous, _array, unchecked(mipLimit - _mipLimit));
        }
        else
        {
            _dirty.UnionWith(_regions.Keys);
        }
        RenderStackUtils.SafeDestroy(previous);
        _mipLimit = mipLimit;''',
    0x1ABB: '''int size = _pageSize >> mipLimit;
        Texture2DArray array = new Texture2DArray(size, size, _pageCount, _format, (TextureCreationFlags)5, unchecked(_pageMipCount - mipLimit), default);
        array.hideFlags = (HideFlags)61;
        _sampler.Apply(array);
        array.Apply(false, true);
        return array;''',
    0x1ABC: '''for (int page = 0; page < source.depth; page++)
        {
            for (int mip = 0; mip < destination.mipmapCount; mip++)
            {
                int size = destination.width >> mip;
                Graphics.CopyTexture(source, page, unchecked(mip + mipOffset), 0, 0, size, size, destination, page, mip, 0, 0);
            }
        }''',
    0x1ABD: '''int mipOffset = unchecked(_mipLimit - Texture2DList.GetTextureMipLimit(texture));
        int mipCount = Math.Min(unchecked(texture.mipmapCount - _mipLimit), _array.mipmapCount);
        RectInt rect = region.Rect;
        int page = region.Page;
        for (int mip = 0; mip < mipCount; mip++)
        {
            int shift = unchecked(_mipLimit + mip);
            Graphics.CopyTexture(texture, 0, unchecked(mipOffset + mip), 0, 0, rect.width >> shift, rect.height >> shift,
                _array, page, mip, rect.x >> shift, rect.y >> shift);
        }''',
    0x1ABE: '''Page__BackingField = page;
        Rect__BackingField = rect;''',
    0x1ABF: 'return Page__BackingField;',
    0x1AC0: 'return Rect__BackingField;',
    0x1AC1: 'return Rect.width >= size.x && Rect.height >= size.y;',
    0x1AC2: 'return Page != other.Page ? Page < other.Page : unchecked(Rect.width * Rect.height) < unchecked(other.Rect.width * other.Rect.height);',
    0x1AC3: '''RectInt rect = Rect;
        Vector2Int size = alongWidth ? new Vector2Int(rect.width / 2, rect.height) : new Vector2Int(rect.width, rect.height / 2);
        Vector2Int offset = alongWidth ? new Vector2Int(size.x, 0) : new Vector2Int(0, size.y);
        return (new Region(Page, new RectInt(rect.position, size)), new Region(Page, new RectInt(rect.position + offset, size)));''',
}
INITIALIZERS = {'_regions': 'new Dictionary<Texture2D, Region>()', '_refs': 'new Dictionary<Texture2D, int>()', '_free': 'new List<Region>()', '_dirty': 'new HashSet<Texture2D>()'}


def normalized(text):
    return re.sub(r',(?=\})', '', base_normalized(text))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    text = SOURCE.read_text()
    for rid, body in BODIES.items():
        token = 0x06000000 | rid
        attr, start, end = member_body(text, token)
        match = re.search(r'RVA = "([^"]+)"', text[attr:start])
        expected = f'// Reimplemented token=0x{token:08X} nativeRVA={match[1]}.\n// Evidence: {NATIVE}.\n' + body
        current = text[start + 1:end - 1]
        if args.apply and 'UNRECOVERED IL2CPP BODY' in current:
            text = text[:start] + '{\n' + expected + '\n}' + text[end:]
        elif normalized(current) != normalized(expected):
            raise ValueError(f'reviewed atlas body differs: {token:X}')
    if args.apply:
        for name, expression in INITIALIZERS.items():
            if normalized(name + ' = ' + expression + ';') not in normalized(text):
                text, count = re.subn(r'(private readonly [^;\n]+ ' + name + ');', r'\1 = ' + expression + ';', text)
                if count != 1:
                    raise ValueError('original field initializer publication shape changed')
        if 'using RenderStackStructure.Utils;' not in text:
            text = text.replace('using Il2CppDummyDll;\n', 'using Il2CppDummyDll;\nusing RenderStackStructure.Utils;\n')
        text = text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.\n// Evidence: evidence/renderstack-leaf-accessors-recovery.json.',
            '// REVIEWED GAME SOURCE. Native-backed texture atlas packing, mip copies and reference ownership.\n// Evidence: evidence/renderstack-texture-atlas-recovery.json and renderstack-leaf-accessors-recovery.json.')
        SOURCE.write_text(text, encoding='utf-8', newline='\n')
    print(f'RENDERSTACK_TEXTURE_ATLAS_SOURCE_OK methods={len(BODIES)} applied={args.apply}')


if __name__ == '__main__':
    main()

"""Publish or check reviewed RenderStack volume blend-query bodies."""
import argparse
import re
from pathlib import Path

from recover_renderstack_volumes import member_body, normalized as base_normalized

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'src/RenderStack/RenderStackStructure/Volumes/VolumeBlendQuery.cs'
NATIVE = 'evidence/renderstack-blend-query-native.json'
BODIES = {
    0xFB9: '''if (left.Priority != right.Priority)
        {
            return left.Priority > right.Priority ? -1 : 1;
        }
        if (left.WorldVolume == right.WorldVolume)
        {
            return left.Index.CompareTo(right.Index);
        }
        return left.WorldVolume < right.WorldVolume ? -1 : 1;''',
    0xFBA: '''float3 outside = math.abs(localPosition) - 0.5f;
        if (invBlendDistanceSq <= 0f)
        {
            return outside.x > 0f || outside.y > 0f || outside.z > 0f ? -1f : 1f;
        }
        float3 distance = math.max(outside, 0f) * scale;
        float distanceSq = ((distance.y * distance.y + distance.x * distance.x) + distance.z * distance.z) * invBlendDistanceSq;
        return distanceSq > 1f ? -1f : 1f - (float)Math.Sqrt(distanceSq);''',
    0xFBB: 'return _blends;',
    0xFBC: '''if (!_activeZones.IsCreated || _activeZones.Length != volumeCount)
        {
            NativeArrayUtils.Resize(ref _activeZones, volumeCount, 0, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
            NativeArrayUtils.Resize(ref _activeVolumes, volumeCount, 0, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }
        if (!_activeCount.IsCreated)
        {
            _activeCount = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        }
        if (!_players.IsCreated)
        {
            _players = new NativeList<PlayerLayer>(Allocator.Persistent);
        }
        if (!_closedMasks.IsCreated || _closedMasks.Length != stateCount)
        {
            NativeArrayUtils.Resize(ref _closedMasks, stateCount, 0, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }
        if (_blends.IsCreated)
        {
            _blends.Clear();
            if (_blends.Capacity < propertyCount)
            {
                _blends.Capacity = propertyCount;
            }
        }
        else
        {
            _blends = new NativeList<BlendData>(propertyCount, Allocator.Persistent);
        }
        if (resetZones)
        {
            for (int i = 0; i < _activeZones.Length; i++)
            {
                _activeZones[i] = new ActiveZoneData { WorldVolume = -1f, Opacity = 0f, ZoneIndex = int.MaxValue };
            }
            _activeCount[0] = 0;
        }''',
    0xFBD: '''int previousCount = _players.Length;
        bool changed = previousCount != players.Count;
        _players.Resize(players.Count, NativeArrayOptions.UninitializedMemory);
        for (int i = 0; i < players.Count; i++)
        {
            VolumePropertySet.PlayerRange player = players[i];
            PlayerLayer layer = new PlayerLayer { Start = player.Range.Start, Count = player.Range.Count, Weight = player.Volume.Weight };
            changed |= !layer.Equals(_players[i]);
            _players[i] = layer;
        }
        return changed;''',
    0xFBE: '''_blends.Clear();
        ResolveJob job = new ResolveJob
        {
            Position = position,
            GlobalRange = properties.GlobalRange,
            Players = _players.AsArray(),
            QueryZones = queryZones,
            VolumeHitCount = hitCount,
            VolumeHits = spatial.Hits,
            Volumes = spatial.Volumes,
            Zones = spatial.Zones,
            Properties = properties.Data,
            ZoneBounds = spatial.ZoneBounds,
            ActiveZones = _activeZones,
            ActiveVolumes = _activeVolumes,
            ActiveVolumeCount = _activeCount,
            ClosedMasks = _closedMasks,
            UsedFieldCount = properties.FieldCount,
            Blends = _blends,
        };
        job.Run();''',
    0xFBF: '''NativeArrayUtils.Dispose(ref _activeZones);
        NativeArrayUtils.Dispose(ref _activeVolumes);
        NativeArrayUtils.Dispose(ref _activeCount);
        NativeArrayUtils.Dispose(ref _closedMasks);
        if (_blends.IsCreated)
        {
            _blends.Dispose();
        }
        _blends = default;
        if (_players.IsCreated)
        {
            _players.Dispose();
        }
        _players = default;''',
    0xFC0: '',
    0xFC1: '''if (QueryZones)
            {
                FindVolumes();
            }
            CollectBlends(ActiveVolumeCount[0]);''',
    0xFC2: '''for (int i = 0; i < ActiveVolumeCount[0]; i++)
            {
                ActiveZones[ActiveVolumes[i].Index] = new ActiveZoneData { WorldVolume = -1f, Opacity = 0f, ZoneIndex = int.MaxValue };
            }
            int count = 0;
            for (int i = 0; i < VolumeHitCount; i++)
            {
                VolumeSpatialData.VolumeData volume = Volumes[VolumeHits[i]];
                int end = unchecked(volume.ZoneStart + volume.ZoneCount);
                for (int zone = volume.ZoneStart; zone < end; zone++)
                {
                    if (Contains(ZoneBounds[zone]))
                    {
                        AddZone(zone, ref count);
                    }
                }
            }
            for (int i = 0; i < count; i++)
            {
                int index = ActiveVolumes[i].Index;
                ActiveVolumes[i] = new ActiveVolumeData
                {
                    Index = index,
                    Priority = Volumes[index].Priority,
                    WorldVolume = ActiveZones[index].WorldVolume,
                };
            }
            if (count > 1 && !IsSorted(count))
            {
                NativeSortExtension.Sort((ActiveVolumeData*)ActiveVolumes.GetUnsafePtr(), count, new ActiveVolumeComparer());
            }
            ActiveVolumeCount[0] = count;''',
    0xFC3: '''VolumeSpatialData.ZoneData zone = Zones[zoneIndex];
            ActiveZoneData previous = ActiveZones[zone.VolumeIndex];
            bool first = previous.WorldVolume < 0f;
            if (!first && (zone.WorldVolume > previous.WorldVolume || (zone.WorldVolume == previous.WorldVolume && zone.ZoneIndex >= previous.ZoneIndex)))
            {
                return;
            }
            float3 localPosition = math.transform(zone.WorldToLocal, Position);
            float edge = EdgeOpacity(localPosition, zone.Scale, zone.InvBlendDistanceSq);
            if (edge < 0f)
            {
                return;
            }
            if (first)
            {
                ActiveVolumes[count++] = new ActiveVolumeData { Index = zone.VolumeIndex };
            }
            float opacity = zone.AllOpaque != 0 ? 1f : Opacity(in zone, localPosition);
            ActiveZones[zone.VolumeIndex] = new ActiveZoneData
            {
                WorldVolume = zone.WorldVolume,
                Opacity = opacity * edge,
                ZoneIndex = zone.ZoneIndex,
            };''',
    0xFC4: '''return Position.x >= bounds.Min.x && Position.y >= bounds.Min.y && Position.z >= bounds.Min.z
                && bounds.Max.x >= Position.x && bounds.Max.y >= Position.y && bounds.Max.z >= Position.z;''',
    0xFC5: '''for (int i = 1; i < count; i++)
            {
                if (CompareActiveVolumes(ActiveVolumes[i - 1], ActiveVolumes[i]) > 0)
                {
                    return false;
                }
            }
            return true;''',
    0xFC6: '''for (int i = 0; i < ClosedMasks.Length; i++)
            {
                ClosedMasks[i] = 0;
            }
            int openFieldCount = UsedFieldCount;
            if (openFieldCount == 0)
            {
                return;
            }
            for (int i = 0; i < Players.Length; i++)
            {
                PlayerLayer player = Players[i];
                CollectRange(player.Start, player.Count, player.Weight, ref openFieldCount);
            }
            for (int i = 0; i < volumeCount; i++)
            {
                if (openFieldCount == 0)
                {
                    return;
                }
                int index = ActiveVolumes[i].Index;
                float opacity = ActiveZones[index].Opacity;
                if (opacity <= 0f)
                {
                    continue;
                }
                VolumeSpatialData.VolumeData volume = Volumes[index];
                CollectRange(volume.PropertyStart, volume.PropertyCount, opacity, ref openFieldCount);
            }
            CollectRange(GlobalRange.Start, GlobalRange.Count, 1f, ref openFieldCount);''',
    0xFC7: '''if (opacity <= 0f || openFieldCount == 0)
            {
                return;
            }
            int end = unchecked(start + count);
            for (int i = start; i < end; i++)
            {
                VolumePropertySet.PropertyData property = Properties[i];
                uint open = ~ClosedMasks[property.StateIndex];
                uint setMask = property.SetMask & open;
                uint addMask = property.AddMask & open;
                if (opacity <= 0.5f)
                {
                    setMask &= ~property.DiscreteMask;
                }
                if ((setMask | addMask) == 0)
                {
                    continue;
                }
                Blends.AddNoResize(new BlendData
                {
                    PropertyIndex = i,
                    StateIndex = property.StateIndex,
                    SetMask = setMask,
                    AddMask = addMask,
                    Opacity = opacity,
                });
                uint closeMask = opacity >= 1f ? setMask : setMask & property.DiscreteMask;
                ClosedMasks[property.StateIndex] |= closeMask;
                openFieldCount = unchecked(openFieldCount - math.countbits(closeMask));
                if (openFieldCount == 0)
                {
                    break;
                }
            }''',
    0xFC8: '''float3 position = math.saturate(localPosition + 0.5f);
            float bottomNear = zone.BottomOpacity.x + (zone.BottomOpacity.y - zone.BottomOpacity.x) * position.x;
            float bottomFar = zone.BottomOpacity.z + (zone.BottomOpacity.w - zone.BottomOpacity.z) * position.x;
            float topNear = zone.TopOpacity.x + (zone.TopOpacity.y - zone.TopOpacity.x) * position.x;
            float topFar = zone.TopOpacity.z + (zone.TopOpacity.w - zone.TopOpacity.z) * position.x;
            float bottom = bottomNear + (bottomFar - bottomNear) * position.z;
            float top = topNear + (topFar - topNear) * position.z;
            return bottom + (top - bottom) * position.y;''',
    0xFC9: 'return CompareActiveVolumes(left, right);',
    0xFCA: 'return Start == other.Start && Count == other.Count && Weight == other.Weight;',
}


def normalized(text):
    return re.sub(r',(?=\})', '', base_normalized(text))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    text = SOURCE.read_text()
    for rid, body in BODIES.items():
        token = 0x06000000 | rid
        attribute_end, start, end = member_body(text, token)
        header = text[attribute_end:start]
        match = re.search(r'RVA = "([^"]+)"', header)
        if not match:
            raise ValueError('native source RVA absent')
        expected = f'// Reimplemented token=0x{token:08X} nativeRVA={match[1]}.\n// Evidence: {NATIVE}.\n' + body
        current = text[start + 1:end - 1]
        if args.apply and 'UNRECOVERED IL2CPP BODY' in current:
            if rid == 0xFC2:
                header = header.replace('private void FindVolumes()', 'private unsafe void FindVolumes()')
            text = text[:attribute_end] + header + '{\n' + expected + '\n}' + text[end:]
        elif normalized(current) != normalized(expected):
            raise ValueError(f'reviewed body differs: {token:X}')
    if args.apply:
        text = text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',
                            '// REVIEWED GAME SOURCE. Volume query and blending behavior recovered from native code.\n// Evidence: evidence/renderstack-blend-query-recovery.json.')
        text = text.replace('using Unity.Collections;\n', 'using Unity.Collections;\nusing Unity.Collections.LowLevel.Unsafe;\n')
        SOURCE.write_text(text)
    print(f'RENDERSTACK_BLEND_QUERY_SOURCE_OK methods={len(BODIES)} applied={args.apply}')


if __name__ == '__main__':
    main()

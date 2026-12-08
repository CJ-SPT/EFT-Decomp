// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WaterStructure.Logic;

[Token(Token = "0x2000116")]
public class HashTracker
{
    [Token(Token = "0x2000117")]
    internal readonly struct HashTrackKey : IEquatable<HashTrackKey>
    {
        [Token(Token = "0x40008BB")]
        [FieldOffset(Offset = "0x0")]
        public readonly EntityId CameraId;

        [Token(Token = "0x40008BC")]
        [FieldOffset(Offset = "0x8")]
        public readonly EHashTrackKey SettingsKey;

        [Token(Token = "0x6000799")]
        [Address(RVA = "0x4AD01E0", Offset = "0x4ACEBE0", VA = "0x184AD01E0")]
        public HashTrackKey(Camera camera, EHashTrackKey settingsKey)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000799 token=0x6000799 RVA=0x4AD01E0");
        }

        [Token(Token = "0x600079A")]
        [Address(RVA = "0x363EC40", Offset = "0x363D640", VA = "0x18363EC40", Slot = "4")]
        public bool Equals(HashTrackKey other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079A token=0x600079A RVA=0x363EC40");
        }

        [Token(Token = "0x600079B")]
        [Address(RVA = "0x4AD02E0", Offset = "0x4ACECE0", VA = "0x184AD02E0", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079B token=0x600079B RVA=0x4AD02E0");
        }

        [Token(Token = "0x600079C")]
        [Address(RVA = "0x4AD0380", Offset = "0x4ACED80", VA = "0x184AD0380", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079C token=0x600079C RVA=0x4AD0380");
        }
    }

    [Token(Token = "0x40008B8")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<HashTrackKey, int> _propertiesHashes;

    [Token(Token = "0x40008B9")]
    [FieldOffset(Offset = "0x18")]
    private int _version;

    [Token(Token = "0x40008BA")]
    [FieldOffset(Offset = "0x1C")]
    private EFeatureDirty _lastDirty;

    [Token(Token = "0x1700033F")]
    public int Version
    {
        [Token(Token = "0x6000787")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06000787 nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._version;
        }
    }

    [Token(Token = "0x17000340")]
    public EFeatureDirty LastDirty
    {
        [Token(Token = "0x6000788")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x06000788 nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lastDirty;
        }
    }

    [Token(Token = "0x6000789")]
    [Address(RVA = "0x4ACDB30", Offset = "0x4ACC530", VA = "0x184ACDB30")]
    public EFeatureDirty DetectChanges(Camera camera, EHashTrackKey settingsKey, IWaterSettings props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000789 token=0x6000789 RVA=0x4ACDB30");
    }

    [Token(Token = "0x600078A")]
    [Address(RVA = "0x4ACDD80", Offset = "0x4ACC780", VA = "0x184ACDD80")]
    public void Invalidate(EFeatureDirty dirty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078A token=0x600078A RVA=0x4ACDD80");
    }

    [Token(Token = "0x600078B")]
    [Address(RVA = "0x4ACDDE0", Offset = "0x4ACC7E0", VA = "0x184ACDDE0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078B token=0x600078B RVA=0x4ACDDE0");
    }

    [Token(Token = "0x600078C")]
    [Address(RVA = "0x4ACDE30", Offset = "0x4ACC830", VA = "0x184ACDE30")]
    private static int ComputeHash(IWaterSettings props)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078C token=0x600078C RVA=0x4ACDE30");
    }

    [Token(Token = "0x600078D")]
    [Address(RVA = "0x4ACDF50", Offset = "0x4ACC950", VA = "0x184ACDF50")]
    private static int HashWaterSurface(IWaterSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078D token=0x600078D RVA=0x4ACDF50");
    }

    [Token(Token = "0x600078E")]
    [Address(RVA = "0x4ACE930", Offset = "0x4ACD330", VA = "0x184ACE930")]
    private static int HashDynamicFoam(IWaterSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078E token=0x600078E RVA=0x4ACE930");
    }

    [Token(Token = "0x600078F")]
    [Address(RVA = "0x4ACEB70", Offset = "0x4ACD570", VA = "0x184ACEB70")]
    private static int HashUnderwaterGeneral(IWaterSettings prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078F token=0x600078F RVA=0x4ACEB70");
    }

    [Token(Token = "0x6000790")]
    [Address(RVA = "0x4ACED70", Offset = "0x4ACD770", VA = "0x184ACED70")]
    private static int HashUnderwaterColor(IWaterSettings prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000790 token=0x6000790 RVA=0x4ACED70");
    }

    [Token(Token = "0x6000791")]
    [Address(RVA = "0x4ACF1B0", Offset = "0x4ACDBB0", VA = "0x184ACF1B0")]
    private static int HashUnderwaterDepth(IWaterSettings prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000791 token=0x6000791 RVA=0x4ACF1B0");
    }

    [Token(Token = "0x6000792")]
    [Address(RVA = "0x4ACF670", Offset = "0x4ACE070", VA = "0x184ACF670")]
    private static int HashUnderwaterScattering(IWaterSettings prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000792 token=0x6000792 RVA=0x4ACF670");
    }

    [Token(Token = "0x6000793")]
    [Address(RVA = "0x4ACF9A0", Offset = "0x4ACE3A0", VA = "0x184ACF9A0")]
    private static int HashUnderwaterAbsorption(IWaterSettings prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000793 token=0x6000793 RVA=0x4ACF9A0");
    }

    [Token(Token = "0x6000794")]
    [Address(RVA = "0x4ACFCE0", Offset = "0x4ACE6E0", VA = "0x184ACFCE0")]
    private static int HashUnderwaterRefraction(IWaterSettings prop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000794 token=0x6000794 RVA=0x4ACFCE0");
    }

    [Token(Token = "0x6000795")]
    [Address(RVA = "0x4ACFEF0", Offset = "0x4ACE8F0", VA = "0x184ACFEF0")]
    private static int HashVector3(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000795 token=0x6000795 RVA=0x4ACFEF0");
    }

    [Token(Token = "0x6000796")]
    [Address(RVA = "0x4ACFF60", Offset = "0x4ACE960", VA = "0x184ACFF60")]
    private static int HashColor(Color c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000796 token=0x6000796 RVA=0x4ACFF60");
    }

    [Token(Token = "0x6000797")]
    [Address(RVA = "0x4ACFFD0", Offset = "0x4ACE9D0", VA = "0x184ACFFD0")]
    private static int HashTexture(Texture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000797 token=0x6000797 RVA=0x4ACFFD0");
    }

    [Token(Token = "0x6000798")]
    [Address(RVA = "0x4AD00A0", Offset = "0x4ACEAA0", VA = "0x184AD00A0")]
    public HashTracker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000798 token=0x6000798 RVA=0x4AD00A0");
    }
}

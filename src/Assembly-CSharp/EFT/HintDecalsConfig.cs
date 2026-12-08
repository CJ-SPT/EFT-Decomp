// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002066")]
[CreateAssetMenu(menuName = "Scriptable objects/HintDecalsConfig", fileName = "HintDecalsConfig")]
public class HintDecalsConfig : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2002067")]
    private sealed class DecalTypeMappingEntries : UnitySerializedDictionary<EHintDecalsType, DecalMappingEntries>
    {
        [Token(Token = "0x600D0E2")]
        [Address(RVA = "0xB1C6B0", Offset = "0xB1B0B0", VA = "0x180B1C6B0")]
        public DecalTypeMappingEntries()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E2 token=0x600D0E2 RVA=0xB1C6B0");
        }
    }

    [Serializable]
    [Token(Token = "0x2002068")]
    private sealed class DecalMappingEntries : UnitySerializedDictionary<char, DecalMappingEntry>
    {
        [Token(Token = "0x600D0E3")]
        [Address(RVA = "0xB1C840", Offset = "0xB1B240", VA = "0x180B1C840")]
        public DecalMappingEntries()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E3 token=0x600D0E3 RVA=0xB1C840");
        }
    }

    [Token(Token = "0x400BBE9")]
    private const string PATH = "HintDecalsConfig";

    [Token(Token = "0x400BBEA")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private DecalTypeMappingEntries _decalMappings;

    [Token(Token = "0x17001E38")]
    private DecalTypeMappingEntries DecalMappings
    {
        [Token(Token = "0x600D0DE")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600D0DE nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._decalMappings;
        }
        [Token(Token = "0x600D0DF")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0DF token=0x600D0DF RVA=0x759C30"); }
    }

    [Token(Token = "0x600D0DD")]
    [Address(RVA = "0xB1C350", Offset = "0xB1AD50", VA = "0x180B1C350")]
    public static HintDecalsConfig Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0DD token=0x600D0DD RVA=0xB1C350");
    }

    [Token(Token = "0x600D0E0")]
    [Address(RVA = "0xB1C3A0", Offset = "0xB1ADA0", VA = "0x180B1C3A0")]
    public bool TryGetEntry(EHintDecalsType decalsType, char key, out DecalMappingEntry mappingEntry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E0 token=0x600D0E0 RVA=0xB1C3A0");
    }

    [Token(Token = "0x600D0E1")]
    [Address(RVA = "0xB1C4A0", Offset = "0xB1AEA0", VA = "0x180B1C4A0")]
    public HintDecalsConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D0E1 token=0x600D0E1 RVA=0xB1C4A0");
    }
}

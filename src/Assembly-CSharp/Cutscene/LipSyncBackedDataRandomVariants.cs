// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using uLipSync;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x2001047")]
[CreateAssetMenu(menuName = "uLipSync/Backed data with random variants")]
public class LipSyncBackedDataRandomVariants : ScriptableObject
{
    [Token(Token = "0x4006502")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private BakedData[] bakedData;

    [Token(Token = "0x17001087")]
    public BakedData[] BakedData
    {
        [Token(Token = "0x6006C80")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06006C80 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.bakedData;
        }
    }

    [Token(Token = "0x6006C81")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public LipSyncBackedDataRandomVariants()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C81 token=0x6006C81 RVA=0x9624C0");
    }
}

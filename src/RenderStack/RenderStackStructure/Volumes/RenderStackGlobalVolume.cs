// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000227")]
[DisallowMultipleComponent]
[AddComponentMenu("RenderStack/Global Volume")]
public sealed class RenderStackGlobalVolume : RenderStackVolume
{
    [Token(Token = "0x17000649")]
    public override bool IsGlobal
    {
        [Token(Token = "0x6000F18")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000F18 nativeRVA=0x746A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6000F19")]
    [Address(RVA = "0x4B44920", Offset = "0x4B43320", VA = "0x184B44920")]
    public RenderStackGlobalVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F19 token=0x6000F19 RVA=0x4B44920");
    }
}

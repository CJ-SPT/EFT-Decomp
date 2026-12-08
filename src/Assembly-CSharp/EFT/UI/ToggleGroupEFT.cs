// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003792")]
[ExecuteInEditMode]
[UsedImplicitly]
public sealed class ToggleGroupEFT : MonoBehaviour
{
    [Token(Token = "0x4011DE5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private bool _allowAllOff;

    [Token(Token = "0x4011DE6")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<ToggleEFT> _toggles;

    [Token(Token = "0x60154EA")]
    [Address(RVA = "0x14B3EE0", Offset = "0x14B28E0", VA = "0x1814B3EE0")]
    public void Register(ToggleEFT newToggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154EA token=0x60154EA RVA=0x14B3EE0");
    }

    [Token(Token = "0x60154EB")]
    [Address(RVA = "0x14B3F50", Offset = "0x14B2950", VA = "0x1814B3F50")]
    public void Unregister(ToggleEFT toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154EB token=0x60154EB RVA=0x14B3F50");
    }

    [Token(Token = "0x60154EC")]
    [Address(RVA = "0x14B3FB0", Offset = "0x14B29B0", VA = "0x1814B3FB0")]
    public bool TrySwitchState(ToggleEFT fromToggle, bool toOnState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154EC token=0x60154EC RVA=0x14B3FB0");
    }

    [Token(Token = "0x60154ED")]
    [Address(RVA = "0x14B4470", Offset = "0x14B2E70", VA = "0x1814B4470")]
    public ToggleGroupEFT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154ED token=0x60154ED RVA=0x14B4470");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200385D")]
[DisallowMultipleComponent]
public sealed class GridSpanElement : MonoBehaviour
{
    [Token(Token = "0x4012273")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int Columns__BackingField;

    [Token(Token = "0x4012274")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private int Rows__BackingField;

    [Token(Token = "0x17003814")]
    public int Columns
    {
        [Token(Token = "0x6015918")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015918 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Columns__BackingField;
        }
        [Token(Token = "0x6015919")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06015919 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Columns__BackingField = value;
        }
    }

    [Token(Token = "0x17003815")]
    public int Rows
    {
        [Token(Token = "0x601591A")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601591A nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rows__BackingField;
        }
        [Token(Token = "0x601591B")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601591B nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Rows__BackingField = value;
        }
    }

    [Token(Token = "0x601591C")]
    [Address(RVA = "0x150A870", Offset = "0x1509270", VA = "0x18150A870")]
    public void SetSize(int columns, int rows)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601591C token=0x601591C RVA=0x150A870");
    }

    [Token(Token = "0x601591D")]
    [Address(RVA = "0x150AAC0", Offset = "0x15094C0", VA = "0x18150AAC0")]
    public GridSpanElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601591D token=0x601591D RVA=0x150AAC0");
    }
}

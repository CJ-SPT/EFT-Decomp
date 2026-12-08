// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002864")]
public class EditorView : MonoBehaviour
{
    [Token(Token = "0x400E173")]
    [FieldOffset(Offset = "0x20")]
    private EditorGridView _editorGridView;

    [Token(Token = "0x400E174")]
    [FieldOffset(Offset = "0x28")]
    private EditorApproximationView _editorApproximationView;

    [Token(Token = "0x1700256C")]
    public EditorGridView EditorGridView
    {
        [Token(Token = "0x600FCAD")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600FCAD nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._editorGridView;
        }
    }

    [Token(Token = "0x1700256D")]
    public EditorApproximationView EditorApproximationView
    {
        [Token(Token = "0x600FCAE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600FCAE nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._editorApproximationView;
        }
    }

    [Token(Token = "0x600FCAF")]
    [Address(RVA = "0xE9A310", Offset = "0xE98D10", VA = "0x180E9A310")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCAF token=0x600FCAF RVA=0xE9A310");
    }

    [Token(Token = "0x600FCB0")]
    [Address(RVA = "0xE9A450", Offset = "0xE98E50", VA = "0x180E9A450")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCB0 token=0x600FCB0 RVA=0xE9A450");
    }

    [Token(Token = "0x600FCB1")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EditorView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCB1 token=0x600FCB1 RVA=0x6C3700");
    }
}

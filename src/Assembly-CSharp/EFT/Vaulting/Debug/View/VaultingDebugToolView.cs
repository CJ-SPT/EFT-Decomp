// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x200286E")]
public class VaultingDebugToolView : MonoBehaviour
{
    [Token(Token = "0x400E1B7")]
    [FieldOffset(Offset = "0x20")]
    private PageViewer _pageViewer;

    [Token(Token = "0x17002575")]
    public PageViewer PageViewer
    {
        [Token(Token = "0x600FD2A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600FD2A nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pageViewer;
        }
    }

    [Token(Token = "0x600FD2B")]
    [Address(RVA = "0xEA7A60", Offset = "0xEA6460", VA = "0x180EA7A60")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD2B token=0x600FD2B RVA=0xEA7A60");
    }

    [Token(Token = "0x600FD2C")]
    [Address(RVA = "0xEA7B00", Offset = "0xEA6500", VA = "0x180EA7B00")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD2C token=0x600FD2C RVA=0xEA7B00");
    }

    [Token(Token = "0x600FD2D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public VaultingDebugToolView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD2D token=0x600FD2D RVA=0x6C3700");
    }
}

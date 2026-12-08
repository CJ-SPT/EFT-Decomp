// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200020A")]
public class AIMonoDebug : MonoBehaviour
{
    [Token(Token = "0x40009D9")]
    [FieldOffset(Offset = "0x20")]
    private BotsController _botsController;

    [Token(Token = "0x40009DA")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsInited__BackingField;

    [Token(Token = "0x170002AD")]
    public BotZoneGroupsDictionary ZoneGroups
    {
        [Token(Token = "0x6000B5A")]
        [Address(RVA = "0x1FDE1F0", Offset = "0x1FDCBF0", VA = "0x181FDE1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5A token=0x6000B5A RVA=0x1FDE1F0"); }
    }

    [Token(Token = "0x170002AE")]
    public bool IsInited
    {
        [Token(Token = "0x6000B5B")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B5B nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInited__BackingField;
        }
        [Token(Token = "0x6000B5C")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000B5C nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInited__BackingField = value;
        }
    }

    [Token(Token = "0x6000B5D")]
    [Address(RVA = "0x1FDE220", Offset = "0x1FDCC20", VA = "0x181FDE220")]
    public void Init(BotsController bController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5D token=0x6000B5D RVA=0x1FDE220");
    }

    [Token(Token = "0x6000B5E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AIMonoDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B5E token=0x6000B5E RVA=0x6C3700");
    }
}

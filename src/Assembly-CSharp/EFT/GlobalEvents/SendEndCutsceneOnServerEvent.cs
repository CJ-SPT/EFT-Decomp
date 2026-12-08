// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032BC")]
public class SendEndCutsceneOnServerEvent : BaseEvent
{
    [Token(Token = "0x40105D8")]
    [FieldOffset(Offset = "0x18")]
    private int _cutsceneID;

    [Token(Token = "0x40105D9")]
    [FieldOffset(Offset = "0x20")]
    private string _sceneName;

    [Token(Token = "0x1700316F")]
    public int CutsceneID
    {
        [Token(Token = "0x60133AB")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060133AB nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cutsceneID;
        }
    }

    [Token(Token = "0x17003170")]
    public string SceneName
    {
        [Token(Token = "0x60133AC")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060133AC nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sceneName;
        }
    }

    [Token(Token = "0x60133AD")]
    [Address(RVA = "0x1221BB0", Offset = "0x12205B0", VA = "0x181221BB0")]
    public void Invoke(string sceneName, int cutsceneID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133AD token=0x60133AD RVA=0x1221BB0");
    }

    [Token(Token = "0x60133AE")]
    [Address(RVA = "0x1223910", Offset = "0x1222310", VA = "0x181223910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133AE token=0x60133AE RVA=0x1223910");
    }

    [Token(Token = "0x60133AF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SendEndCutsceneOnServerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133AF token=0x60133AF RVA=0x6C2000");
    }
}

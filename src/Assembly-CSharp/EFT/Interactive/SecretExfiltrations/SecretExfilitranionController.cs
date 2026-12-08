// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game;
using Il2CppDummyDll;

namespace EFT.Interactive.SecretExfiltrations;

[Token(Token = "0x2003627")]
public abstract class SecretExfilitranionController : IDisposable
{
    [Token(Token = "0x401153D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ExfiltrationController _exfiltrationController__BackingField;

    [Token(Token = "0x17003667")]
    protected ExfiltrationController _exfiltrationController
    {
        [Token(Token = "0x6014C24")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C24 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._exfiltrationController__BackingField;
        }
        [Token(Token = "0x6014C25")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C25 token=0x6014C25 RVA=0x700780"); }
    }

    [Token(Token = "0x6014C26")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public SecretExfilitranionController(ExfiltrationController exfiltrationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C26 token=0x6014C26 RVA=0x700780");
    }

    [Token(Token = "0x6014C27")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C27 token=0x6014C27 RVA=0x6C2000");
    }
}

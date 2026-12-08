// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200354E")]
public abstract class InteractableObject : PoolSafeMonoBehaviour, IKillable, IInteractive
{
    [Token(Token = "0x40110D6")]
    [FieldOffset(Offset = "0x28")]
    public ESpecificInteractionContext specificInteractionContext;

    [Token(Token = "0x40110D7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ContextKey;

    [Token(Token = "0x40110D8")]
    [FieldOffset(Offset = "0x2C")]
    private int _capturedContext;

    [Token(Token = "0x40110D9")]
    [FieldOffset(Offset = "0x30")]
    private int _capturedContextInverted;

    [Token(Token = "0x40110DA")]
    [FieldOffset(Offset = "0x34")]
    private bool _contextCaptured;

    [Token(Token = "0x40110DB")]
    [FieldOffset(Offset = "0x35")]
    private bool _contextTamperReported;

    [Token(Token = "0x40110DC")]
    [FieldOffset(Offset = "0x38")]
    private float _stateUpdateTime;

    [Token(Token = "0x40110DD")]
    [FieldOffset(Offset = "0x3C")]
    public float InteractionDot;

    [Token(Token = "0x40110DE")]
    [FieldOffset(Offset = "0x40")]
    public Vector3 InteractionDirection;

    [Token(Token = "0x40110DF")]
    [FieldOffset(Offset = "0x50")]
    private BetterSource _source;

    [Token(Token = "0x1700355F")]
    public virtual Transform TrackableTransform
    {
        [Token(Token = "0x60146FE")]
        [Address(RVA = "0x80BD20", Offset = "0x80A720", VA = "0x18080BD20", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146FE token=0x60146FE RVA=0x80BD20"); }
    }

    [Token(Token = "0x17003560")]
    public ESpecificInteractionContext InteractionContext
    {
        [Token(Token = "0x60146FF")]
        [Address(RVA = "0x137F5D0", Offset = "0x137DFD0", VA = "0x18137F5D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146FF token=0x60146FF RVA=0x137F5D0"); }
    }

    [Token(Token = "0x17003561")]
    public float StateUpdateTime
    {
        [Token(Token = "0x6014703")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06014703 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateUpdateTime;
        }
    }

    [Token(Token = "0x17003562")]
    public Vector3 WorldInteractionDirection
    {
        [Token(Token = "0x6014704")]
        [Address(RVA = "0x137F760", Offset = "0x137E160", VA = "0x18137F760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014704 token=0x6014704 RVA=0x137F760"); }
    }

    [Token(Token = "0x6014700")]
    [Address(RVA = "0x137F670", Offset = "0x137E070", VA = "0x18137F670")]
    protected void CaptureInteractionContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014700 token=0x6014700 RVA=0x137F670");
    }

    [Token(Token = "0x6014701")]
    [Address(RVA = "0x137F6F0", Offset = "0x137E0F0", VA = "0x18137F6F0")]
    private static int CreateContextKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014701 token=0x6014701 RVA=0x137F6F0");
    }

    [Token(Token = "0x6014702")]
    [Address(RVA = "0xDE5BF0", Offset = "0xDE45F0", VA = "0x180DE5BF0")]
    protected void SetStateUpdateTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014702 token=0x6014702 RVA=0xDE5BF0");
    }

    [Token(Token = "0x6014705")]
    [Address(RVA = "0x137F880", Offset = "0x137E280", VA = "0x18137F880")]
    public bool InteractsFromAppropriateDirection(Vector3 playerForward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014705 token=0x6014705 RVA=0x137F880");
    }

    [Token(Token = "0x6014706")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public virtual void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014706 token=0x6014706 RVA=0x6C2000");
    }

    [Token(Token = "0x6014707")]
    [Address(RVA = "0x137F920", Offset = "0x137E320", VA = "0x18137F920", Slot = "19")]
    public virtual void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014707 token=0x6014707 RVA=0x137F920");
    }

    [Token(Token = "0x6014708")]
    [Address(RVA = "0x137FCF0", Offset = "0x137E6F0", VA = "0x18137FCF0")]
    protected InteractableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014708 token=0x6014708 RVA=0x137FCF0");
    }

    [Token(Token = "0x6014709")]
    [Address(RVA = "0x137FD70", Offset = "0x137E770", VA = "0x18137FD70")]
    static InteractableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014709 token=0x6014709 RVA=0x137FD70");
    }
}

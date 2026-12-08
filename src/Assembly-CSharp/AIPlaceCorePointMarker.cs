// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200068E")]
public class AIPlaceCorePointMarker : MonoBehaviour, IAICorePointLink
{
    [Token(Token = "0x40027EB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _debugInfo;

    [Token(Token = "0x40027EC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _corePointId;

    [Token(Token = "0x40027ED")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _isIndoor;

    [Token(Token = "0x40027EE")]
    [FieldOffset(Offset = "0x2D")]
    [SerializeField]
    private bool _lastCheckValid;

    [Token(Token = "0x40027EF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _maxPersons;

    [Token(Token = "0x40027F0")]
    [FieldOffset(Offset = "0x38")]
    private AICorePoint _corePointInGame;

    [Token(Token = "0x17000845")]
    public Vector3 Position
    {
        [Token(Token = "0x6003159")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003159 token=0x6003159 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000846")]
    public int CorePointId
    {
        [Token(Token = "0x600315A")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x0600315A nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePointId;
        }
    }

    [Token(Token = "0x17000847")]
    public bool IsIndoor
    {
        [Token(Token = "0x600315B")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
        get
        {
            // Reimplemented token=0x0600315B nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isIndoor;
        }
    }

    [Token(Token = "0x17000848")]
    public bool LastCheckValid
    {
        [Token(Token = "0x600315C")]
        [Address(RVA = "0x1BD01C0", Offset = "0x1BCEBC0", VA = "0x181BD01C0")]
        get
        {
            // Reimplemented token=0x0600315C nativeRVA=0x1BD01C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastCheckValid;
        }
    }

    [Token(Token = "0x17000849")]
    public string DebugInfo
    {
        [Token(Token = "0x600315D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600315D nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._debugInfo;
        }
    }

    [Token(Token = "0x1700084A")]
    public int MaxPersons
    {
        [Token(Token = "0x600315E")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x0600315E nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxPersons;
        }
    }

    [Token(Token = "0x1700084B")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6003160")]
        [Address(RVA = "0x1BD01E0", Offset = "0x1BCEBE0", VA = "0x181BD01E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003160 token=0x6003160 RVA=0x1BD01E0"); }
    }

    [Token(Token = "0x600315F")]
    [Address(RVA = "0x1BD01D0", Offset = "0x1BCEBD0", VA = "0x181BD01D0")]
    public bool CanFitPersons(int personsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600315F token=0x600315F RVA=0x1BD01D0");
    }

    [Token(Token = "0x6003161")]
    [Address(RVA = "0x1BD03D0", Offset = "0x1BCEDD0", VA = "0x181BD03D0")]
    public void ApplyEditorCheckResult(AICorePoint corePoint, bool isIndoor, bool isValid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003161 token=0x6003161 RVA=0x1BD03D0");
    }

    [Token(Token = "0x6003162")]
    [Address(RVA = "0x1BD0780", Offset = "0x1BCF180", VA = "0x181BD0780")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003162 token=0x6003162 RVA=0x1BD0780");
    }

    [Token(Token = "0x6003163")]
    [Address(RVA = "0x1BD0A90", Offset = "0x1BCF490", VA = "0x181BD0A90")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003163 token=0x6003163 RVA=0x1BD0A90");
    }

    [Token(Token = "0x6003164")]
    [Address(RVA = "0x1BD0C10", Offset = "0x1BCF610", VA = "0x181BD0C10")]
    public AIPlaceCorePointMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003164 token=0x6003164 RVA=0x1BD0C10");
    }
}

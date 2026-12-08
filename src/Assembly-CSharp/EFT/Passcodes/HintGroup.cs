// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace EFT.Passcodes;

[Token(Token = "0x200326C")]
public class HintGroup : SerializedMonoBehaviour
{
    [Token(Token = "0x4010532")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string _passlockId;

    [Token(Token = "0x4010533")]
    [FieldOffset(Offset = "0x68")]
    [OdinSerialize]
    [SerializeField]
    private IHintObject[] _hintObjects;

    [Token(Token = "0x4010534")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private int _hintObjectsAmount;

    [Token(Token = "0x1700311D")]
    public string PasslockId
    {
        [Token(Token = "0x6013225")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06013225 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._passlockId;
        }
    }

    [Token(Token = "0x1700311E")]
    public IHintObject[] HintObjects
    {
        [Token(Token = "0x6013226")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06013226 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hintObjects;
        }
    }

    [Token(Token = "0x1700311F")]
    public int HintObjectsAmount
    {
        [Token(Token = "0x6013227")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get
        {
            // Reimplemented token=0x06013227 nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hintObjectsAmount;
        }
    }

    [Token(Token = "0x6013223")]
    [Address(RVA = "0x1217F40", Offset = "0x1216940", VA = "0x181217F40")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013223 token=0x6013223 RVA=0x1217F40");
    }

    [Token(Token = "0x6013224")]
    [Address(RVA = "0x1217F60", Offset = "0x1216960", VA = "0x181217F60", Slot = "8")]
    protected override void OnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013224 token=0x6013224 RVA=0x1217F60");
    }

    [Token(Token = "0x6013228")]
    [Address(RVA = "0x1217F80", Offset = "0x1216980", VA = "0x181217F80")]
    public HintGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013228 token=0x6013228 RVA=0x1217F80");
    }
}

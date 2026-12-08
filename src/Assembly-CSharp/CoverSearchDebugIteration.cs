// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000AA1")]
public class CoverSearchDebugIteration
{
    [Token(Token = "0x4004021")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private CoverSearchDebugPointsGroup _coverPointGroups;

    [Token(Token = "0x4004022")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public Vector3 CenterPoint;

    [Token(Token = "0x4004023")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public Vector3? ResultCover;

    [Token(Token = "0x4004024")]
    [FieldOffset(Offset = "0x38")]
    public string timeMark;

    [Token(Token = "0x4004025")]
    [FieldOffset(Offset = "0x40")]
    public string searchLabel;

    [Token(Token = "0x17000BC6")]
    public CoverSearchDebugPointsGroup CoverPointGroups
    {
        [Token(Token = "0x6004B05")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06004B05 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverPointGroups;
        }
    }

    [Token(Token = "0x6004B06")]
    [Address(RVA = "0x1E0CDA0", Offset = "0x1E0B7A0", VA = "0x181E0CDA0")]
    public CoverSearchDebugIteration(string label = "Default")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B06 token=0x6004B06 RVA=0x1E0CDA0");
    }

    [Token(Token = "0x6004B07")]
    [Address(RVA = "0x1E0D090", Offset = "0x1E0BA90", VA = "0x181E0D090")]
    public void AddPointToIteration(Vector3 point, int level, float sqrRadius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B07 token=0x6004B07 RVA=0x1E0D090");
    }

    [Token(Token = "0x6004B08")]
    [Address(RVA = "0x1E0D170", Offset = "0x1E0BB70", VA = "0x181E0D170")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B08 token=0x6004B08 RVA=0x1E0D170");
    }
}

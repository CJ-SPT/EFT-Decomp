// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Passcodes;

[Token(Token = "0x2003275")]
public sealed class PasscodeTerminal : InteractableObject
{
    [Token(Token = "0x4010540")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private string _passcodeId;

    [Token(Token = "0x4010541")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private WorldInteractiveObject _objectToUnlock;

    [Token(Token = "0x4010542")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private WorldInteractiveObject[] _additionalObjectsToUnlock;

    [Token(Token = "0x4010543")]
    [FieldOffset(Offset = "0x70")]
    [Header("Audio")]
    [SerializeField]
    private AudioClip _successClip;

    [Token(Token = "0x4010544")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private AudioClip _failureClip;

    [Token(Token = "0x4010545")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private int _maxDistance;

    [Token(Token = "0x4010546")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _volume;

    [Token(Token = "0x4010547")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private EOcclusionTest _occlusionTest;

    [Token(Token = "0x4010548")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Transform _soundOverrideTransfrom;

    [Token(Token = "0x4010549")]
    [FieldOffset(Offset = "0x98")]
    private int _netId;

    [Token(Token = "0x17003120")]
    public string PasscodeId
    {
        [Token(Token = "0x601323F")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x0601323F nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._passcodeId;
        }
    }

    [Token(Token = "0x17003121")]
    public WorldInteractiveObject ObjectToUnlock
    {
        [Token(Token = "0x6013240")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06013240 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._objectToUnlock;
        }
    }

    [Token(Token = "0x17003122")]
    public WorldInteractiveObject[] AdditionalObjectsToUnlock
    {
        [Token(Token = "0x6013241")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06013241 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._additionalObjectsToUnlock;
        }
    }

    [Token(Token = "0x17003123")]
    public bool IsInteractable
    {
        [Token(Token = "0x6013242")]
        [Address(RVA = "0x121A6E0", Offset = "0x12190E0", VA = "0x18121A6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013242 token=0x6013242 RVA=0x121A6E0"); }
    }

    [Token(Token = "0x17003124")]
    public int NetId
    {
        [Token(Token = "0x6013243")]
        [Address(RVA = "0x121A710", Offset = "0x1219110", VA = "0x18121A710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013243 token=0x6013243 RVA=0x121A710"); }
    }

    [Token(Token = "0x6013244")]
    [Address(RVA = "0x121A7C0", Offset = "0x12191C0", VA = "0x18121A7C0")]
    public void PlayResultSound(bool successful, bool playAsLocal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013244 token=0x6013244 RVA=0x121A7C0");
    }

    [Token(Token = "0x6013245")]
    [Address(RVA = "0x121AE00", Offset = "0x1219800", VA = "0x18121AE00")]
    public PasscodeTerminal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013245 token=0x6013245 RVA=0x121AE00");
    }
}

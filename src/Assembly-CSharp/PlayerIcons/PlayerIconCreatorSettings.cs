// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace PlayerIcons;

[Token(Token = "0x200100B")]
[CreateAssetMenu(fileName = "PlayerIconCreatorSettings", menuName = "Scriptable objects/PlayerIconCreatorSettings")]
public class PlayerIconCreatorSettings : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x200100C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40063FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40063FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<GameObject> _003C_003E9__33_0;

        [Token(Token = "0x6006BB2")]
        [Address(RVA = "0x2175760", Offset = "0x2174160", VA = "0x182175760")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB2 token=0x6006BB2 RVA=0x2175760");
        }

        [Token(Token = "0x6006BB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB3 token=0x6006BB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6006BB4")]
        [Address(RVA = "0x2175800", Offset = "0x2174200", VA = "0x182175800")]
        internal void _003CCheckForcePause_003Eb__33_0(GameObject o)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB4 token=0x6006BB4 RVA=0x2175800");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200100D")]
    [CompilerGenerated]
    private struct _003CCheckForcePause_003Ed__33 : IAsyncStateMachine
    {
        [Token(Token = "0x4006400")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4006401")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4006402")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerIconCreatorSettings _003C_003E4__this;

        [Token(Token = "0x4006403")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GameObject[] objects;

        [Token(Token = "0x4006404")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private object _003C_003Eu__1;

        [Token(Token = "0x6006BB5")]
        [Address(RVA = "0x2175830", Offset = "0x2174230", VA = "0x182175830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB5 token=0x6006BB5 RVA=0x2175830");
        }

        [Token(Token = "0x6006BB6")]
        [Address(RVA = "0x2175C60", Offset = "0x2174660", VA = "0x182175C60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB6 token=0x6006BB6 RVA=0x2175C60");
        }
    }

    [Token(Token = "0x40063E4")]
    public const string PlayerIconCreatorSettingsName = "PlayerIconCreatorSettings";

    [Token(Token = "0x40063E5")]
    public const float GRAPHIC_SETTINGS_PREPARE = 0.1f;

    [Token(Token = "0x40063E6")]
    public const float MODEL_VIEW_PREPARE = 0.2f;

    [Token(Token = "0x40063E7")]
    public const float BUNDLES_LOADED = 0.6f;

    [Token(Token = "0x40063E8")]
    public const float PLAYER_BODY_INITED = 0.7f;

    [Token(Token = "0x40063E9")]
    public const float MODEL_CREATED = 0.8f;

    [Token(Token = "0x40063EA")]
    public const float SPRITE_RENDER_PREPARE = 0.9f;

    [Token(Token = "0x40063EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [Space]
    public Vector3 orthographicLocalPosition;

    [Token(Token = "0x40063EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public Vector3 orthographicRotation;

    [Token(Token = "0x40063ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public RenderingPath orthographicRenderingPath;

    [Token(Token = "0x40063EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public float orthographicSize;

    [Token(Token = "0x40063EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [Space]
    public Vector3 perspectiveLocalPosition;

    [Token(Token = "0x40063F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public Vector3 perspectiveRotation;

    [Token(Token = "0x40063F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public RenderingPath perspectiveRenderingPath;

    [Token(Token = "0x40063F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [Space]
    public bool isOrthographic;

    [Token(Token = "0x40063F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [Space]
    [Range(0.01f, 179f)]
    public float fieldOfView;

    [Token(Token = "0x40063F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public float nearClipPlane;

    [Token(Token = "0x40063F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public float farClipPlane;

    [Token(Token = "0x40063F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    [Space]
    public bool isForceRenderActive;

    [Token(Token = "0x40063F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x65")]
    [Space]
    public bool isForceSetHelmetState;

    [Token(Token = "0x40063F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x66")]
    public bool isHelmetOn;

    [Token(Token = "0x40063F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [Space]
    public Vector2 textureSize;

    [Token(Token = "0x40063FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [Space]
    public List<MeshMaterialSetting> meshMaterialSettings;

    [Token(Token = "0x40063FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [Space]
    public bool isEnablePreview;

    [NonSerialized]
    [Token(Token = "0x40063FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    public bool isEditInProgress;

    [Token(Token = "0x40063FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private PlayerIconRequest _lastRequest;

    [Token(Token = "0x17001079")]
    public Vector3 LocalPosition
    {
        [Token(Token = "0x6006BAB")]
        [Address(RVA = "0x2175150", Offset = "0x2173B50", VA = "0x182175150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BAB token=0x6006BAB RVA=0x2175150"); }
    }

    [Token(Token = "0x1700107A")]
    public Quaternion Rotation
    {
        [Token(Token = "0x6006BAC")]
        [Address(RVA = "0x2175180", Offset = "0x2173B80", VA = "0x182175180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BAC token=0x6006BAC RVA=0x2175180"); }
    }

    [Token(Token = "0x1700107B")]
    public RenderingPath RenderingPath
    {
        [Token(Token = "0x6006BAD")]
        [Address(RVA = "0x2175240", Offset = "0x2173C40", VA = "0x182175240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BAD token=0x6006BAD RVA=0x2175240"); }
    }

    [Token(Token = "0x6006BAE")]
    [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
    public void SaveLastRequest(PlayerIconRequest lastRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BAE token=0x6006BAE RVA=0x722970");
    }

    [Token(Token = "0x6006BAF")]
    [Address(RVA = "0x2175250", Offset = "0x2173C50", VA = "0x182175250")]
    [AsyncStateMachine(typeof(_003CCheckForcePause_003Ed__33))]
    public Task CheckForcePause(params GameObject[] objects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BAF token=0x6006BAF RVA=0x2175250");
    }

    [Token(Token = "0x6006BB0")]
    [Address(RVA = "0x2175450", Offset = "0x2173E50", VA = "0x182175450")]
    public bool TryForceRenderLastIco(out ItemIcon icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB0 token=0x6006BB0 RVA=0x2175450");
    }

    [Token(Token = "0x6006BB1")]
    [Address(RVA = "0x2175610", Offset = "0x2174010", VA = "0x182175610")]
    public PlayerIconCreatorSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BB1 token=0x6006BB1 RVA=0x2175610");
    }
}

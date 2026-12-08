// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001C8")]
public sealed class ImpostorType : ScriptableObject
{
    [Token(Token = "0x4000D9F")]
    public const int ContourVertexCount = 8;

    [Token(Token = "0x4000DA0")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<ImpostorType, ImpostorTypeChange> m_Changed;

    [Token(Token = "0x4000DA1")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private Vector2 _dither;

    [Token(Token = "0x4000DA2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _lightContrast;

    [Token(Token = "0x4000DA3")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Multiplier for the smoothness baked from the source materials.")]
    private float _smoothnessScale;

    [Token(Token = "0x4000DA4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Tooltip("Frame resolution for the next bake. Auto picks it from the LOD group size.")]
    private ImpostorFrameResolution _frameResolution;

    [Token(Token = "0x4000DA5")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Tooltip("Frame width to height for the next bake. Auto picks it from the captured silhouette.")]
    private ImpostorFrameAspect _frameAspect;

    [Token(Token = "0x4000DA6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [HideInInspector]
    private GameObject _source;

    [Token(Token = "0x4000DA7")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspector]
    private Texture2D _albedo;

    [Token(Token = "0x4000DA8")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [HideInInspector]
    private Texture2D _surface;

    [Token(Token = "0x4000DA9")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [HideInInspector]
    private int _frameCount;

    [Token(Token = "0x4000DAA")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [HideInInspector]
    private float _size;

    [Token(Token = "0x4000DAB")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [HideInInspector]
    private float _width;

    [Token(Token = "0x4000DAC")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [HideInInspector]
    private float _depthSize;

    [Token(Token = "0x4000DAD")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [HideInInspector]
    private Vector3 _center;

    [Token(Token = "0x4000DAE")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [HideInInspector]
    private Vector2[] _contour;

    [Token(Token = "0x4000DAF")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [HideInInspector]
    private Color _hueVariation;

    [Token(Token = "0x4000DB0")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [HideInInspector]
    private float _smoothness;

    [Token(Token = "0x4000DB1")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    [HideInInspector]
    private Color _transmission;

    [Token(Token = "0x17000561")]
    public GameObject Source
    {
        [Token(Token = "0x6000CB7")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000CB7 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._source;
        }
    }

    [Token(Token = "0x17000562")]
    public Texture2D Albedo
    {
        [Token(Token = "0x6000CB8")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000CB8 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x17000563")]
    public Texture2D Surface
    {
        [Token(Token = "0x6000CB9")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000CB9 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._surface;
        }
    }

    [Token(Token = "0x17000564")]
    public int FrameCount
    {
        [Token(Token = "0x6000CBA")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x06000CBA nativeRVA=0xBE6A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._frameCount;
        }
    }

    [Token(Token = "0x17000565")]
    public float Size
    {
        [Token(Token = "0x6000CBB")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000CBB nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._size;
        }
    }

    [Token(Token = "0x17000566")]
    public ReadOnlySpan<Vector2> Contour
    {
        [Token(Token = "0x6000CBC")]
        [Address(RVA = "0x4B21FD0", Offset = "0x4B209D0", VA = "0x184B21FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBC token=0x6000CBC RVA=0x4B21FD0"); }
    }

    [Token(Token = "0x17000567")]
    public bool IsBaked
    {
        [Token(Token = "0x6000CBD")]
        [Address(RVA = "0x4B22070", Offset = "0x4B20A70", VA = "0x184B22070")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBD token=0x6000CBD RVA=0x4B22070"); }
    }

    [Token(Token = "0x14000011")]
    public static event Action<ImpostorType, ImpostorTypeChange> Changed
    {
        [Token(Token = "0x6000CB5")]
        [Address(RVA = "0x4B21D70", Offset = "0x4B20770", VA = "0x184B21D70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB5 token=0x6000CB5 RVA=0x4B21D70"); }
        [Token(Token = "0x6000CB6")]
        [Address(RVA = "0x4B21EA0", Offset = "0x4B208A0", VA = "0x184B21EA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB6 token=0x6000CB6 RVA=0x4B21EA0"); }
    }

    [Token(Token = "0x6000CBE")]
    [Address(RVA = "0x4B22200", Offset = "0x4B20C00", VA = "0x184B22200")]
    public ImpostorTypeData Build()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBE token=0x6000CBE RVA=0x4B22200");
    }

    [Token(Token = "0x6000CBF")]
    [Address(RVA = "0x4B22430", Offset = "0x4B20E30", VA = "0x184B22430")]
    public void Refresh(ImpostorTypeChange change)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBF token=0x6000CBF RVA=0x4B22430");
    }

    [Token(Token = "0x6000CC0")]
    [Address(RVA = "0x4B224A0", Offset = "0x4B20EA0", VA = "0x184B224A0")]
    private Vector4 ContourRect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC0 token=0x6000CC0 RVA=0x4B224A0");
    }

    [Token(Token = "0x6000CC1")]
    [Address(RVA = "0x4B225C0", Offset = "0x4B20FC0", VA = "0x184B225C0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC1 token=0x6000CC1 RVA=0x4B225C0");
    }

    [Token(Token = "0x6000CC2")]
    [Address(RVA = "0x4B22620", Offset = "0x4B21020", VA = "0x184B22620")]
    public ImpostorType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC2 token=0x6000CC2 RVA=0x4B22620");
    }
}

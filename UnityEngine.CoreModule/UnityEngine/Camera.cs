using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000030 RID: 48
	[Token(Token = "0x2000030")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42F40", Offset = "0x42340")]
	public sealed class Camera : Behaviour
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		[NativeProperty]
		public float nearClipPlane
		{
			[Token(Token = "0x6000073")]
			[Address(RVA = "0xA8E010", Offset = "0xA8D410", VA = "0x10A8E010")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000074")]
			[Address(RVA = "0xA8E660", Offset = "0xA8DA60", VA = "0x10A8E660")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		[NativeProperty]
		public float farClipPlane
		{
			[Token(Token = "0x6000075")]
			[Address(RVA = "0xA8DF90", Offset = "0xA8D390", VA = "0x10A8DF90")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000076")]
			[Address(RVA = "0xA8E5B0", Offset = "0xA8D9B0", VA = "0x10A8E5B0")]
			set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000016")]
		[NativeProperty]
		public float fieldOfView
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0xA8DFC0", Offset = "0xA8D3C0", VA = "0x10A8DFC0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000078")]
			[Address(RVA = "0xA8E5F0", Offset = "0xA8D9F0", VA = "0x10A8E5F0")]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002400 File Offset: 0x00000600
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		public RenderingPath renderingPath
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0xA8E250", Offset = "0xA8D650", VA = "0x10A8E250")]
			get
			{
				return RenderingPath.VertexLit;
			}
			[Token(Token = "0x600007A")]
			[Address(RVA = "0xA8E830", Offset = "0xA8DC30", VA = "0x10A8E830")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x17000018")]
		public RenderingPath actualRenderingPath
		{
			[Token(Token = "0x600007B")]
			[Address(RVA = "0xA8DC70", Offset = "0xA8D070", VA = "0x10A8DC70")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x43200", Offset = "0x42600")]
			get
			{
				return RenderingPath.VertexLit;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000019")]
		public bool allowHDR
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0xA8DD50", Offset = "0xA8D150", VA = "0x10A8DD50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600007D")]
			[Address(RVA = "0xA8E3B0", Offset = "0xA8D7B0", VA = "0x10A8E3B0")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002448 File Offset: 0x00000648
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public bool allowMSAA
		{
			[Token(Token = "0x600007E")]
			[Address(RVA = "0xA8DD80", Offset = "0xA8D180", VA = "0x10A8DD80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600007F")]
			[Address(RVA = "0xA8E3E0", Offset = "0xA8D7E0", VA = "0x10A8E3E0")]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x1700001B")]
		public bool allowDynamicResolution
		{
			[Token(Token = "0x6000080")]
			[Address(RVA = "0xA8DD20", Offset = "0xA8D120", VA = "0x10A8DD20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001C")]
		[NativeProperty]
		public bool forceIntoRenderTexture
		{
			[Token(Token = "0x6000081")]
			[Address(RVA = "0xA8E630", Offset = "0xA8DA30", VA = "0x10A8E630")]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		public float orthographicSize
		{
			[Token(Token = "0x6000082")]
			[Address(RVA = "0xA8E040", Offset = "0xA8D440", VA = "0x10A8E040")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000083")]
			[Address(RVA = "0xA8E700", Offset = "0xA8DB00", VA = "0x10A8E700")]
			set
			{
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002490 File Offset: 0x00000690
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public bool orthographic
		{
			[Token(Token = "0x6000084")]
			[Address(RVA = "0xA8E070", Offset = "0xA8D470", VA = "0x10A8E070")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000085")]
			[Address(RVA = "0xA8E740", Offset = "0xA8DB40", VA = "0x10A8E740")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000024A8 File Offset: 0x000006A8
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public float depth
		{
			[Token(Token = "0x6000086")]
			[Address(RVA = "0xA8DF30", Offset = "0xA8D330", VA = "0x10A8DF30")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000087")]
			[Address(RVA = "0xA8E570", Offset = "0xA8D970", VA = "0x10A8E570")]
			set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000024C0 File Offset: 0x000006C0
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public float aspect
		{
			[Token(Token = "0x6000088")]
			[Address(RVA = "0xA8DDB0", Offset = "0xA8D1B0", VA = "0x10A8DDB0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000089")]
			[Address(RVA = "0xA8E410", Offset = "0xA8D810", VA = "0x10A8E410")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000021")]
		public int cullingMask
		{
			[Token(Token = "0x600008A")]
			[Address(RVA = "0xA8DEB0", Offset = "0xA8D2B0", VA = "0x10A8DEB0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600008B")]
			[Address(RVA = "0xA8E510", Offset = "0xA8D910", VA = "0x10A8E510")]
			set
			{
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x17000022")]
		public int eventMask
		{
			[Token(Token = "0x600008C")]
			[Address(RVA = "0xA8DF60", Offset = "0xA8D360", VA = "0x10A8DF60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000023")]
		public CameraType cameraType
		{
			[Token(Token = "0x600008D")]
			[Address(RVA = "0xA8DE50", Offset = "0xA8D250", VA = "0x10A8DE50")]
			get
			{
				return (CameraType)0;
			}
			[Token(Token = "0x600008E")]
			[Address(RVA = "0xA8E4B0", Offset = "0xA8D8B0", VA = "0x10A8E4B0")]
			set
			{
			}
		}

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000024")]
		public bool useOcclusionCulling
		{
			[Token(Token = "0x600008F")]
			[Address(RVA = "0xA8E920", Offset = "0xA8DD20", VA = "0x10A8E920")]
			set
			{
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002520 File Offset: 0x00000720
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000025")]
		public Color backgroundColor
		{
			[Token(Token = "0x6000090")]
			[Address(RVA = "0xA8DE10", Offset = "0xA8D210", VA = "0x10A8DE10")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000091")]
			[Address(RVA = "0xA8E480", Offset = "0xA8D880", VA = "0x10A8E480")]
			set
			{
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002538 File Offset: 0x00000738
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000026")]
		public CameraClearFlags clearFlags
		{
			[Token(Token = "0x6000092")]
			[Address(RVA = "0xA8DE80", Offset = "0xA8D280", VA = "0x10A8DE80")]
			get
			{
				return (CameraClearFlags)0;
			}
			[Token(Token = "0x6000093")]
			[Address(RVA = "0xA8E4E0", Offset = "0xA8D8E0", VA = "0x10A8E4E0")]
			set
			{
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000027")]
		public DepthTextureMode depthTextureMode
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0xA8DF00", Offset = "0xA8D300", VA = "0x10A8DF00")]
			get
			{
				return DepthTextureMode.None;
			}
			[Token(Token = "0x6000095")]
			[Address(RVA = "0xA8E540", Offset = "0xA8D940", VA = "0x10A8E540")]
			set
			{
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002568 File Offset: 0x00000768
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000028")]
		[NativeProperty]
		public Rect rect
		{
			[Token(Token = "0x6000096")]
			[Address(RVA = "0xA8E210", Offset = "0xA8D610", VA = "0x10A8E210")]
			get
			{
				return default(Rect);
			}
			[Token(Token = "0x6000097")]
			[Address(RVA = "0xA8E800", Offset = "0xA8DC00", VA = "0x10A8E800")]
			set
			{
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x17000029")]
		[NativeProperty]
		public Rect pixelRect
		{
			[Token(Token = "0x6000098")]
			[Address(RVA = "0xA8E100", Offset = "0xA8D500", VA = "0x10A8E100")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x1700002A")]
		public int pixelWidth
		{
			[Token(Token = "0x6000099")]
			[Address(RVA = "0xA8E140", Offset = "0xA8D540", VA = "0x10A8E140")]
			[FreeFunction]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x1700002B")]
		public int pixelHeight
		{
			[Token(Token = "0x600009A")]
			[Address(RVA = "0xA8E0A0", Offset = "0xA8D4A0", VA = "0x10A8E0A0")]
			[FreeFunction]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002C")]
		public RenderTexture targetTexture
		{
			[Token(Token = "0x600009B")]
			[Address(RVA = "0xA8E310", Offset = "0xA8D710", VA = "0x10A8E310")]
			get
			{
				return null;
			}
			[Token(Token = "0x600009C")]
			[Address(RVA = "0xA8E8C0", Offset = "0xA8DCC0", VA = "0x10A8E8C0")]
			set
			{
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002D")]
		public int targetDisplay
		{
			[Token(Token = "0x600009D")]
			[Address(RVA = "0xA8E2E0", Offset = "0xA8D6E0", VA = "0x10A8E2E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600009E")]
			[Address(RVA = "0xA8E890", Offset = "0xA8DC90", VA = "0x10A8E890")]
			set
			{
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0xA8D9D0", Offset = "0xA8CDD0", VA = "0x10A8D9D0")]
		[FreeFunction]
		private void SetTargetBuffersImpl(RenderBuffer color, RenderBuffer depth)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0xA8DA00", Offset = "0xA8CE00", VA = "0x10A8DA00")]
		public void SetTargetBuffers(RenderBuffer colorBuffer, RenderBuffer depthBuffer)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002E")]
		public Matrix4x4 worldToCameraMatrix
		{
			[Token(Token = "0x60000A1")]
			[Address(RVA = "0xA8E370", Offset = "0xA8D770", VA = "0x10A8E370")]
			get
			{
				return default(Matrix4x4);
			}
			[Token(Token = "0x60000A2")]
			[Address(RVA = "0xA8E980", Offset = "0xA8DD80", VA = "0x10A8E980")]
			set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000025F8 File Offset: 0x000007F8
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002F")]
		public Matrix4x4 projectionMatrix
		{
			[Token(Token = "0x60000A3")]
			[Address(RVA = "0xA8E1A0", Offset = "0xA8D5A0", VA = "0x10A8E1A0")]
			get
			{
				return default(Matrix4x4);
			}
			[Token(Token = "0x60000A4")]
			[Address(RVA = "0xA8E7A0", Offset = "0xA8DBA0", VA = "0x10A8E7A0")]
			set
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000030")]
		public Matrix4x4 nonJitteredProjectionMatrix
		{
			[Token(Token = "0x60000A5")]
			[Address(RVA = "0xA8E6D0", Offset = "0xA8DAD0", VA = "0x10A8E6D0")]
			set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000031")]
		[NativeProperty]
		public bool useJitteredProjectionMatrixForTransparentRendering
		{
			[Token(Token = "0x60000A6")]
			[Address(RVA = "0xA8E8F0", Offset = "0xA8DCF0", VA = "0x10A8E8F0")]
			set
			{
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0xA8D6C0", Offset = "0xA8CAC0", VA = "0x10A8D6C0")]
		public void ResetWorldToCameraMatrix()
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0xA8D690", Offset = "0xA8CA90", VA = "0x10A8D690")]
		public void ResetProjectionMatrix()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0xA8D1C0", Offset = "0xA8C5C0", VA = "0x10A8D1C0")]
		[FreeFunction]
		public Matrix4x4 CalculateObliqueMatrix(Vector4 clipPlane)
		{
			return default(Matrix4x4);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0xA8DA90", Offset = "0xA8CE90", VA = "0x10A8DA90")]
		public Vector3 WorldToScreenPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			return default(Vector3);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0xA8DBA0", Offset = "0xA8CFA0", VA = "0x10A8DBA0")]
		public Vector3 WorldToViewportPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			return default(Vector3);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0xA8DAE0", Offset = "0xA8CEE0", VA = "0x10A8DAE0")]
		public Vector3 WorldToScreenPoint(Vector3 position)
		{
			return default(Vector3);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0xA8DBF0", Offset = "0xA8CFF0", VA = "0x10A8DBF0")]
		public Vector3 WorldToViewportPoint(Vector3 position)
		{
			return default(Vector3);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0xA8D950", Offset = "0xA8CD50", VA = "0x10A8D950")]
		public Vector3 ScreenToViewportPoint(Vector3 position)
		{
			return default(Vector3);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0xA8D8D0", Offset = "0xA8CCD0", VA = "0x10A8D8D0")]
		private Ray ScreenPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye)
		{
			return default(Ray);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0xA8D800", Offset = "0xA8CC00", VA = "0x10A8D800")]
		public Ray ScreenPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye)
		{
			return default(Ray);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0xA8D730", Offset = "0xA8CB30", VA = "0x10A8D730")]
		public Ray ScreenPointToRay(Vector3 pos)
		{
			return default(Ray);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000032")]
		public static Camera main
		{
			[Token(Token = "0x60000B2")]
			[Address(RVA = "0xA8DFF0", Offset = "0xA8D3F0", VA = "0x10A8DFF0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000033")]
		public static Camera current
		{
			[Token(Token = "0x60000B3")]
			[Address(RVA = "0xA8DEE0", Offset = "0xA8D2E0", VA = "0x10A8DEE0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x17000034")]
		public bool stereoEnabled
		{
			[Token(Token = "0x60000B4")]
			[Address(RVA = "0xA8E2B0", Offset = "0xA8D6B0", VA = "0x10A8E2B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000035 RID: 53
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000035")]
		public StereoTargetEyeMask stereoTargetEye
		{
			[Token(Token = "0x60000B5")]
			[Address(RVA = "0xA8E860", Offset = "0xA8DC60", VA = "0x10A8E860")]
			set
			{
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x17000036")]
		public Camera.MonoOrStereoscopicEye stereoActiveEye
		{
			[Token(Token = "0x60000B6")]
			[Address(RVA = "0xA8E280", Offset = "0xA8D680", VA = "0x10A8E280")]
			[FreeFunction]
			get
			{
				return Camera.MonoOrStereoscopicEye.Left;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0xA8D4E0", Offset = "0xA8C8E0", VA = "0x10A8D4E0")]
		[FreeFunction]
		public Matrix4x4 GetStereoViewMatrix(Camera.StereoscopicEye eye)
		{
			return default(Matrix4x4);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0xA8D470", Offset = "0xA8C870", VA = "0x10A8D470")]
		[FreeFunction]
		public Matrix4x4 GetStereoProjectionMatrix(Camera.StereoscopicEye eye)
		{
			return default(Matrix4x4);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0xA8D300", Offset = "0xA8C700", VA = "0x10A8D300")]
		[FreeFunction]
		private static int GetAllCamerasCount()
		{
			return 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0xA8D320", Offset = "0xA8C720", VA = "0x10A8D320")]
		[FreeFunction]
		private static int GetAllCamerasImpl([NotNull] [Out] Camera[] cam)
		{
			return 0;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x17000037")]
		public static int allCamerasCount
		{
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0xA8D300", Offset = "0xA8C700", VA = "0x10A8D300")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000038")]
		public static Camera[] allCameras
		{
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0xA8DCA0", Offset = "0xA8D0A0", VA = "0x10A8DCA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0xA8D350", Offset = "0xA8C750", VA = "0x10A8D350")]
		public static int GetAllCameras(Camera[] cameras)
		{
			return 0;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0xA8D660", Offset = "0xA8CA60", VA = "0x10A8D660")]
		[FreeFunction]
		public void Render()
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0xA8D630", Offset = "0xA8CA30", VA = "0x10A8D630")]
		[FreeFunction]
		public void RenderWithShader(Shader shader, string replacementTag)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0xA8D210", Offset = "0xA8C610", VA = "0x10A8D210")]
		[FreeFunction]
		public void CopyFrom(Camera other)
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0xA8D080", Offset = "0xA8C480", VA = "0x10A8D080")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x43F80", Offset = "0x43380")]
		private void AddCommandBufferImpl(CameraEvent evt, [NotNull] CommandBuffer buffer)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0xA8D520", Offset = "0xA8C920", VA = "0x10A8D520")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x44260", Offset = "0x43660")]
		private void RemoveCommandBufferImpl(CameraEvent evt, [NotNull] CommandBuffer buffer)
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0xA8D0B0", Offset = "0xA8C4B0", VA = "0x10A8D0B0")]
		public void AddCommandBuffer(CameraEvent evt, CommandBuffer buffer)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0xA8D550", Offset = "0xA8C950", VA = "0x10A8D550")]
		public void RemoveCommandBuffer(CameraEvent evt, CommandBuffer buffer)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0xA8D410", Offset = "0xA8C810", VA = "0x10A8D410")]
		[FreeFunction]
		public CommandBuffer[] GetCommandBuffers(CameraEvent evt)
		{
			return null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0xA8D280", Offset = "0xA8C680", VA = "0x10A8D280")]
		[RequiredByNativeCode]
		private static void FireOnPreCull(Camera cam)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0xA8D2C0", Offset = "0xA8C6C0", VA = "0x10A8D2C0")]
		[RequiredByNativeCode]
		private static void FireOnPreRender(Camera cam)
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0xA8D240", Offset = "0xA8C640", VA = "0x10A8D240")]
		[RequiredByNativeCode]
		private static void FireOnPostRender(Camera cam)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0xA8C430", Offset = "0xA8B830", VA = "0x10A8C430")]
		public Camera()
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0xA8DDE0", Offset = "0xA8D1E0", VA = "0x10A8DDE0")]
		private void get_backgroundColor_Injected(out Color ret)
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0xA8E450", Offset = "0xA8D850", VA = "0x10A8E450")]
		private void set_backgroundColor_Injected(ref Color value)
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0xA8E1E0", Offset = "0xA8D5E0", VA = "0x10A8E1E0")]
		private void get_rect_Injected(out Rect ret)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0xA8E7D0", Offset = "0xA8DBD0", VA = "0x10A8E7D0")]
		private void set_rect_Injected(ref Rect value)
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0xA8E0D0", Offset = "0xA8D4D0", VA = "0x10A8E0D0")]
		private void get_pixelRect_Injected(out Rect ret)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0xA8D9A0", Offset = "0xA8CDA0", VA = "0x10A8D9A0")]
		private void SetTargetBuffersImpl_Injected(ref RenderBuffer color, ref RenderBuffer depth)
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0xA8E340", Offset = "0xA8D740", VA = "0x10A8E340")]
		private void get_worldToCameraMatrix_Injected(out Matrix4x4 ret)
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0xA8E950", Offset = "0xA8DD50", VA = "0x10A8E950")]
		private void set_worldToCameraMatrix_Injected(ref Matrix4x4 value)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0xA8E170", Offset = "0xA8D570", VA = "0x10A8E170")]
		private void get_projectionMatrix_Injected(out Matrix4x4 ret)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0xA8E770", Offset = "0xA8DB70", VA = "0x10A8E770")]
		private void set_projectionMatrix_Injected(ref Matrix4x4 value)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0xA8E6A0", Offset = "0xA8DAA0", VA = "0x10A8E6A0")]
		private void set_nonJitteredProjectionMatrix_Injected(ref Matrix4x4 value)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0xA8D190", Offset = "0xA8C590", VA = "0x10A8D190")]
		private void CalculateObliqueMatrix_Injected(ref Vector4 clipPlane, out Matrix4x4 ret)
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0xA8DA50", Offset = "0xA8CE50", VA = "0x10A8DA50")]
		private void WorldToScreenPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret)
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0xA8DB60", Offset = "0xA8CF60", VA = "0x10A8DB60")]
		private void WorldToViewportPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0xA8D920", Offset = "0xA8CD20", VA = "0x10A8D920")]
		private void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0xA8D6F0", Offset = "0xA8CAF0", VA = "0x10A8D6F0")]
		private void ScreenPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret)
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0xA8D4B0", Offset = "0xA8C8B0", VA = "0x10A8D4B0")]
		private void GetStereoViewMatrix_Injected(Camera.StereoscopicEye eye, out Matrix4x4 ret)
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0xA8D440", Offset = "0xA8C840", VA = "0x10A8D440")]
		private void GetStereoProjectionMatrix_Injected(Camera.StereoscopicEye eye, out Matrix4x4 ret)
		{
		}

		// Token: 0x0400006B RID: 107
		[Token(Token = "0x400006B")]
		public static Camera.CameraCallback onPreCull;

		// Token: 0x0400006C RID: 108
		[Token(Token = "0x400006C")]
		public static Camera.CameraCallback onPreRender;

		// Token: 0x0400006D RID: 109
		[Token(Token = "0x400006D")]
		public static Camera.CameraCallback onPostRender;

		// Token: 0x02000031 RID: 49
		[Token(Token = "0x2000031")]
		public enum StereoscopicEye
		{
			// Token: 0x0400006F RID: 111
			[Token(Token = "0x400006F")]
			Left,
			// Token: 0x04000070 RID: 112
			[Token(Token = "0x4000070")]
			Right
		}

		// Token: 0x02000032 RID: 50
		[Token(Token = "0x2000032")]
		public enum MonoOrStereoscopicEye
		{
			// Token: 0x04000072 RID: 114
			[Token(Token = "0x4000072")]
			Left,
			// Token: 0x04000073 RID: 115
			[Token(Token = "0x4000073")]
			Right,
			// Token: 0x04000074 RID: 116
			[Token(Token = "0x4000074")]
			Mono
		}

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060000DD RID: 221
		[Token(Token = "0x2000033")]
		public delegate void CameraCallback(Camera cam);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x47D10", Offset = "0x47110")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47D10", Offset = "0x47110")]
	public sealed class CanvasRenderer : Component
	{
		// Token: 0x17000005 RID: 5
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000005")]
		public bool hasPopInstruction
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x1066250", Offset = "0x1065650", VA = "0x11066250")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020C8 File Offset: 0x000002C8
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000006")]
		public int materialCount
		{
			[Token(Token = "0x6000009")]
			[Address(RVA = "0x1066160", Offset = "0x1065560", VA = "0x11066160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x1066280", Offset = "0x1065680", VA = "0x11066280")]
			set
			{
			}
		}

		// Token: 0x17000007 RID: 7
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000007")]
		public int popMaterialCount
		{
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x10662B0", Offset = "0x10656B0", VA = "0x110662B0")]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020E0 File Offset: 0x000002E0
		[Token(Token = "0x17000008")]
		public int absoluteDepth
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x10660A0", Offset = "0x10654A0", VA = "0x110660A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000020F8 File Offset: 0x000002F8
		[Token(Token = "0x17000009")]
		public bool hasMoved
		{
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x1066130", Offset = "0x1065530", VA = "0x11066130")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002110 File Offset: 0x00000310
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000A")]
		public bool cullTransparentMesh
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x10660D0", Offset = "0x10654D0", VA = "0x110660D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600000F")]
			[Address(RVA = "0x10661F0", Offset = "0x10655F0", VA = "0x110661F0")]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000B")]
		[NativeProperty]
		public bool cull
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x1066100", Offset = "0x1065500", VA = "0x11066100")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x1066220", Offset = "0x1065620", VA = "0x11066220")]
			set
			{
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1065E20", Offset = "0x1065220", VA = "0x11065E20")]
		public void SetColor(Color color)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002140 File Offset: 0x00000340
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1065D20", Offset = "0x1065120", VA = "0x11065D20")]
		public Color GetColor()
		{
			return default(Color);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x1065CC0", Offset = "0x10650C0", VA = "0x11065CC0")]
		public void EnableRectClipping(Rect rect)
		{
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000C")]
		public Vector2 clippingSoftness
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x10661C0", Offset = "0x10655C0", VA = "0x110661C0")]
			set
			{
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x1065C60", Offset = "0x1065060", VA = "0x11065C60")]
		public void DisableRectClipping()
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x1065E50", Offset = "0x1065250", VA = "0x11065E50")]
		public void SetMaterial(Material material, int index)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1065D90", Offset = "0x1065190", VA = "0x11065D90")]
		public Material GetMaterial(int index)
		{
			return null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1065FA0", Offset = "0x10653A0", VA = "0x11065FA0")]
		public void SetPopMaterial(Material material, int index)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1065FD0", Offset = "0x10653D0", VA = "0x11065FD0")]
		public void SetTexture(Texture texture)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1065DC0", Offset = "0x10651C0", VA = "0x11065DC0")]
		public void SetAlphaTexture(Texture texture)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1065F70", Offset = "0x1065370", VA = "0x11065F70")]
		public void SetMesh(Mesh mesh)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1065BE0", Offset = "0x1064FE0", VA = "0x11065BE0")]
		public void Clear()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1065E80", Offset = "0x1065280", VA = "0x11065E80")]
		public void SetMaterial(Material material, Texture texture)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1065D60", Offset = "0x1065160", VA = "0x11065D60")]
		public Material GetMaterial()
		{
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1066030", Offset = "0x1065430", VA = "0x11066030")]
		public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector2> uv2S, List<Vector2> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1065C10", Offset = "0x1065010", VA = "0x11065C10")]
		public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector2> uv2S, List<Vector2> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x1065BA0", Offset = "0x1064FA0", VA = "0x11065BA0")]
		public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector2> uv2S, List<Vector2> uv3S, List<Vector3> normals, List<Vector4> tangents)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1066000", Offset = "0x1065400", VA = "0x11066000")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x47E50", Offset = "0x47250")]
		private static void SplitIndicesStreamsInternal(object verts, object indices)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x1065BA0", Offset = "0x1064FA0", VA = "0x11065BA0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x47E50", Offset = "0x47250")]
		private static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x1065C10", Offset = "0x1065010", VA = "0x11065C10")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x47E50", Offset = "0x47250")]
		private static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents, object indices)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x1065DF0", Offset = "0x10651F0", VA = "0x11065DF0")]
		private void SetColor_Injected(ref Color color)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1065CF0", Offset = "0x10650F0", VA = "0x11065CF0")]
		private void GetColor_Injected(out Color ret)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1065C90", Offset = "0x1065090", VA = "0x11065C90")]
		private void EnableRectClipping_Injected(ref Rect rect)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1066190", Offset = "0x1065590", VA = "0x11066190")]
		private void set_clippingSoftness_Injected(ref Vector2 value)
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <isMask>k__BackingField;
	}
}

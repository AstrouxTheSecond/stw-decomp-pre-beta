using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000080 RID: 128
	[Token(Token = "0x200003F")]
	public class VertexHelper : IDisposable
	{
		// Token: 0x060004F7 RID: 1271 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000478")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public VertexHelper()
		{
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000479")]
		[Address(RVA = "0x102C960", Offset = "0x102BD60", VA = "0x1102C960")]
		public VertexHelper(Mesh m)
		{
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047A")]
		[Address(RVA = "0x102C3B0", Offset = "0x102B7B0", VA = "0x1102C3B0")]
		private void InitializeListIfRequired()
		{
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047B")]
		[Address(RVA = "0x102C0C0", Offset = "0x102B4C0", VA = "0x1102C0C0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047C")]
		[Address(RVA = "0x102BFB0", Offset = "0x102B3B0", VA = "0x1102BFB0")]
		public void Clear()
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00003E88 File Offset: 0x00002088
		[Token(Token = "0x1700013E")]
		public int currentVertCount
		{
			[Token(Token = "0x600047D")]
			[Address(RVA = "0x102CB20", Offset = "0x102BF20", VA = "0x1102CB20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00003EA0 File Offset: 0x000020A0
		[Token(Token = "0x1700013F")]
		public int currentIndexCount
		{
			[Token(Token = "0x600047E")]
			[Address(RVA = "0x102CAE0", Offset = "0x102BEE0", VA = "0x1102CAE0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047F")]
		[Address(RVA = "0x102C510", Offset = "0x102B910", VA = "0x1102C510")]
		public void PopulateUIVertex(ref UIVertex vertex, int i)
		{
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000480")]
		[Address(RVA = "0x102C700", Offset = "0x102BB00", VA = "0x1102C700")]
		public void SetUIVertex(UIVertex vertex, int i)
		{
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000481")]
		[Address(RVA = "0x102C260", Offset = "0x102B660", VA = "0x1102C260")]
		public void FillMesh(Mesh mesh)
		{
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000482")]
		[Address(RVA = "0x102BCF0", Offset = "0x102B0F0", VA = "0x1102BCF0")]
		public void AddVert(Vector3 position, Color32 color, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3, Vector3 normal, Vector4 tangent)
		{
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000483")]
		[Address(RVA = "0x102BF00", Offset = "0x102B300", VA = "0x1102BF00")]
		public void AddVert(Vector3 position, Color32 color, Vector2 uv0, Vector2 uv1, Vector3 normal, Vector4 tangent)
		{
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000484")]
		[Address(RVA = "0x102BC20", Offset = "0x102B020", VA = "0x1102BC20")]
		public void AddVert(Vector3 position, Color32 color, Vector2 uv0)
		{
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000485")]
		[Address(RVA = "0x102BE40", Offset = "0x102B240", VA = "0x1102BE40")]
		public void AddVert(UIVertex v)
		{
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000486")]
		[Address(RVA = "0x102B8D0", Offset = "0x102ACD0", VA = "0x1102B8D0")]
		public void AddTriangle(int idx0, int idx1, int idx2)
		{
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000487")]
		[Address(RVA = "0x102B960", Offset = "0x102AD60", VA = "0x1102B960")]
		public void AddUIVertexQuad(UIVertex[] verts)
		{
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000488")]
		[Address(RVA = "0x102BB50", Offset = "0x102AF50", VA = "0x1102BB50")]
		public void AddUIVertexStream(List<UIVertex> verts, List<int> indices)
		{
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000489")]
		[Address(RVA = "0x102BBE0", Offset = "0x102AFE0", VA = "0x1102BBE0")]
		public void AddUIVertexTriangleStream(List<UIVertex> verts)
		{
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600048A")]
		[Address(RVA = "0x102C370", Offset = "0x102B770", VA = "0x1102C370")]
		public void GetUIVertexStream(List<UIVertex> stream)
		{
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x102C8B0", Offset = "0x102BCB0", VA = "0x1102C8B0")]
		static VertexHelper()
		{
		}

		// Token: 0x04000258 RID: 600
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400017F")]
		private List<Vector3> m_Positions;

		// Token: 0x04000259 RID: 601
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000180")]
		private List<Color32> m_Colors;

		// Token: 0x0400025A RID: 602
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000181")]
		private List<Vector2> m_Uv0S;

		// Token: 0x0400025B RID: 603
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000182")]
		private List<Vector2> m_Uv1S;

		// Token: 0x0400025C RID: 604
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000183")]
		private List<Vector2> m_Uv2S;

		// Token: 0x0400025D RID: 605
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000184")]
		private List<Vector2> m_Uv3S;

		// Token: 0x0400025E RID: 606
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000185")]
		private List<Vector3> m_Normals;

		// Token: 0x0400025F RID: 607
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000186")]
		private List<Vector4> m_Tangents;

		// Token: 0x04000260 RID: 608
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000187")]
		private List<int> m_Indices;

		// Token: 0x04000261 RID: 609
		[Token(Token = "0x4000188")]
		private static readonly Vector4 s_DefaultTangent;

		// Token: 0x04000262 RID: 610
		[Token(Token = "0x4000189")]
		private static readonly Vector3 s_DefaultNormal;

		// Token: 0x04000263 RID: 611
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400018A")]
		private bool m_ListsInitalized;
	}
}

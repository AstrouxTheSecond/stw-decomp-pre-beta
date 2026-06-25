using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000046")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2E6F0", Offset = "0x2DAF0")]
	public class Shadow : BaseMeshEffect
	{
		// Token: 0x0600051B RID: 1307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x8E17C0", Offset = "0x8E0BC0", VA = "0x108E17C0")]
		protected Shadow()
		{
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00003EB8 File Offset: 0x000020B8
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000141")]
		public Color effectColor
		{
			[Token(Token = "0x600049D")]
			[Address(RVA = "0x48FAC0", Offset = "0x48EEC0", VA = "0x1048FAC0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600049E")]
			[Address(RVA = "0x8EE250", Offset = "0x8ED650", VA = "0x108EE250")]
			set
			{
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00003ED0 File Offset: 0x000020D0
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000142")]
		public Vector2 effectDistance
		{
			[Token(Token = "0x600049F")]
			[Address(RVA = "0x8EE220", Offset = "0x8ED620", VA = "0x108EE220")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60004A0")]
			[Address(RVA = "0x8EE2F0", Offset = "0x8ED6F0", VA = "0x108EE2F0")]
			set
			{
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00003EE8 File Offset: 0x000020E8
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000143")]
		public bool useGraphicAlpha
		{
			[Token(Token = "0x60004A1")]
			[Address(RVA = "0x5FDE20", Offset = "0x5FD220", VA = "0x105FDE20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004A2")]
			[Address(RVA = "0x8EE440", Offset = "0x8ED840", VA = "0x108EE440")]
			set
			{
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x8EDEC0", Offset = "0x8ED2C0", VA = "0x108EDEC0")]
		protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
		{
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0x8EE0F0", Offset = "0x8ED4F0", VA = "0x108EE0F0")]
		protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
		{
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x8EE130", Offset = "0x8ED530", VA = "0x108EE130", Slot = "20")]
		public override void ModifyMesh(VertexHelper vh)
		{
		}

		// Token: 0x04000265 RID: 613
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400018C")]
		[SerializeField]
		private Color m_EffectColor;

		// Token: 0x04000266 RID: 614
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400018D")]
		[SerializeField]
		private Vector2 m_EffectDistance;

		// Token: 0x04000267 RID: 615
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400018E")]
		[SerializeField]
		private bool m_UseGraphicAlpha;

		// Token: 0x04000268 RID: 616
		[Token(Token = "0x400018F")]
		private const float kMaxEffectDistance = 600f;
	}
}

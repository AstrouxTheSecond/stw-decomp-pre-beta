using System;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000082 RID: 130
	[Token(Token = "0x2000041")]
	[ExecuteAlways]
	public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000140")]
		protected Graphic graphic
		{
			[Token(Token = "0x600048E")]
			[Address(RVA = "0x48C7E0", Offset = "0x48BBE0", VA = "0x1048C7E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x48C750", Offset = "0x48BB50", VA = "0x1048C750", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x48C6C0", Offset = "0x48BAC0", VA = "0x1048C6C0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x48C630", Offset = "0x48BA30", VA = "0x1048C630", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x48C520", Offset = "0x48B920", VA = "0x1048C520", Slot = "19")]
		public virtual void ModifyMesh(Mesh mesh)
		{
		}

		// Token: 0x06000512 RID: 1298
		[Token(Token = "0x6000493")]
		[Address(Slot = "20")]
		public abstract void ModifyMesh(VertexHelper vh);

		// Token: 0x06000513 RID: 1299 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected BaseMeshEffect()
		{
		}

		// Token: 0x04000264 RID: 612
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400018B")]
		[NonSerialized]
		private Graphic m_Graphic;
	}
}

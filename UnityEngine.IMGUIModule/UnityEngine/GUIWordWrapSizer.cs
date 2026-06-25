using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	internal sealed class GUIWordWrapSizer : GUILayoutEntry
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0xBAC390", Offset = "0xBAB790", VA = "0x10BAC390")]
		public GUIWordWrapSizer(GUIStyle style, GUIContent content, GUILayoutOption[] options)
		{
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0xBAC260", Offset = "0xBAB660", VA = "0x10BAC260", Slot = "8")]
		public override void CalcWidth()
		{
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0xBAC1A0", Offset = "0xBAB5A0", VA = "0x10BAC1A0", Slot = "9")]
		public override void CalcHeight()
		{
		}

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000BF")]
		private readonly GUIContent m_Content;

		// Token: 0x040000C0 RID: 192
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C0")]
		private readonly float m_ForcedMinHeight;

		// Token: 0x040000C1 RID: 193
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C1")]
		private readonly float m_ForcedMaxHeight;
	}
}

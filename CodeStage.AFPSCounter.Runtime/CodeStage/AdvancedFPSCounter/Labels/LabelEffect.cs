using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.Labels
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	internal class LabelEffect
	{
		// Token: 0x0600006F RID: 111 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006F")]
		[Address(RVA = "0xE9B1E0", Offset = "0xE9A5E0", VA = "0x10E9B1E0")]
		internal LabelEffect(bool enabled, Color color, int padding)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000070")]
		[Address(RVA = "0xE9B270", Offset = "0xE9A670", VA = "0x10E9B270")]
		internal LabelEffect(bool enabled, Color color, Vector2 distance)
		{
		}

		// Token: 0x04000057 RID: 87
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000057")]
		public bool enabled;

		// Token: 0x04000058 RID: 88
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000058")]
		public Color color;

		// Token: 0x04000059 RID: 89
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000059")]
		public Vector2 distance;

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400005A")]
		public int padding;
	}
}

using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine
{
	// Token: 0x02000043 RID: 67
	[Token(Token = "0x2000043")]
	internal static class BeforeRenderHelper
	{
		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0xA8C240", Offset = "0xA8B640", VA = "0x10A8C240")]
		public static void Invoke()
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000164")]
		[Address(RVA = "0xA8C3E0", Offset = "0xA8B7E0", VA = "0x10A8C3E0")]
		static BeforeRenderHelper()
		{
		}

		// Token: 0x04000092 RID: 146
		[Token(Token = "0x4000092")]
		private static List<BeforeRenderHelper.OrderBlock> s_OrderBlocks;

		// Token: 0x02000044 RID: 68
		[Token(Token = "0x2000044")]
		private struct OrderBlock
		{
			// Token: 0x04000093 RID: 147
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000093")]
			internal int order;

			// Token: 0x04000094 RID: 148
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000094")]
			internal UnityAction callback;
		}
	}
}

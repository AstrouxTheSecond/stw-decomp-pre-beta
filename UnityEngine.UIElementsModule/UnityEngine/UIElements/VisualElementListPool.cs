using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000027 RID: 39
	[Token(Token = "0x2000027")]
	internal static class VisualElementListPool
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x105F530", Offset = "0x105E930", VA = "0x1105F530")]
		public static List<VisualElement> Get(int initialCapacity = 0)
		{
			return null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x105F5D0", Offset = "0x105E9D0", VA = "0x1105F5D0")]
		public static void Release(List<VisualElement> elements)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x105F650", Offset = "0x105EA50", VA = "0x1105F650")]
		static VisualElementListPool()
		{
		}

		// Token: 0x0400008A RID: 138
		[Token(Token = "0x400008A")]
		private static ObjectPool<List<VisualElement>> pool;
	}
}

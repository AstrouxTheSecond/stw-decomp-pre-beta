using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000BE RID: 190
	[Token(Token = "0x20000BE")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16F90", Offset = "0x16390")]
	internal sealed class NoAllocHelpers
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x000052B0 File Offset: 0x000034B0
		[Token(Token = "0x6000569")]
		[Address(RVA = "0xA24250", Offset = "0xA23650", VA = "0x10A24250")]
		public static int SafeLength(Array values)
		{
			return 0;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000052C8 File Offset: 0x000034C8
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x5A5CE0", Offset = "0x5A50E0", VA = "0x105A5CE0")]
		public static int SafeLength<T>(List<T> values)
		{
			return 0;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600056B")]
		[Address(RVA = "0xA24220", Offset = "0xA23620", VA = "0x10A24220")]
		[FreeFunction]
		public static Array ExtractArrayFromList(object list)
		{
			return null;
		}
	}
}

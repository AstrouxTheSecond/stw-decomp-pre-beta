using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000029 RID: 41
	[Token(Token = "0x2000029")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x405C0", Offset = "0x3F9C0")]
	public struct SortingLayer
	{
		// Token: 0x06000035 RID: 53 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xCA34A0", Offset = "0xCA28A0", VA = "0x10CA34A0")]
		[FreeFunction]
		public static int GetLayerValueFromID(int id)
		{
			return 0;
		}

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005A")]
		private int m_Id;
	}
}

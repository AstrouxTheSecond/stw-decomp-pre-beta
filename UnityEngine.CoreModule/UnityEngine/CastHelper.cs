using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000B1 RID: 177
	[Token(Token = "0x20000B1")]
	internal struct CastHelper<T>
	{
		// Token: 0x0400036E RID: 878
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400036E")]
		public T t;

		// Token: 0x0400036F RID: 879
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400036F")]
		public IntPtr onePointerFurtherThanT;
	}
}

using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005D RID: 93
	[Token(Token = "0x200005D")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal static class BufferUtils
	{
		// Token: 0x060001DB RID: 475 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x438500", Offset = "0x437900", VA = "0x10438500")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static char[] RentBuffer([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] IArrayPool<char> bufferPool, int minSize)
		{
			return null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x438550", Offset = "0x437950", VA = "0x10438550")]
		public static void ReturnBuffer(IArrayPool<char> bufferPool, char[] buffer)
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x438490", Offset = "0x437890", VA = "0x10438490")]
		public static char[] EnsureBufferSize(IArrayPool<char> bufferPool, int size, char[] buffer)
		{
			return null;
		}
	}
}

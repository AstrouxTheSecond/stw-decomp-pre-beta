using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200009D RID: 157
	[Token(Token = "0x200009D")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xDC40", Offset = "0xD040")]
	internal class PropertyNameUtils
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00004F68 File Offset: 0x00003168
		[Token(Token = "0x60004BD")]
		[Address(RVA = "0xA291F0", Offset = "0xA285F0", VA = "0x10A291F0")]
		[FreeFunction]
		public static PropertyName PropertyNameFromString([Unmarshalled] string name)
		{
			return default(PropertyName);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BE")]
		[Address(RVA = "0xA291C0", Offset = "0xA285C0", VA = "0x10A291C0")]
		private static void PropertyNameFromString_Injected(string name, out PropertyName ret)
		{
		}
	}
}

using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x0200040B RID: 1035
	[Token(Token = "0x200040B")]
	internal static class SerializationEventsCache
	{
		// Token: 0x06002170 RID: 8560 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002170")]
		[Address(RVA = "0x358CF0", Offset = "0x3580F0", VA = "0x10358CF0")]
		internal static SerializationEvents GetSerializationEventsForType(Type t)
		{
			return null;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002171")]
		[Address(RVA = "0x359040", Offset = "0x358440", VA = "0x10359040")]
		static SerializationEventsCache()
		{
		}

		// Token: 0x040012C4 RID: 4804
		[Token(Token = "0x40012C4")]
		private static Hashtable cache;
	}
}

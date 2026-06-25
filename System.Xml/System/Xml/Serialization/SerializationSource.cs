using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000115 RID: 277
	[Token(Token = "0x2000115")]
	internal abstract class SerializationSource
	{
		// Token: 0x06000C99 RID: 3225 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C99")]
		[Address(RVA = "0x50BC90", Offset = "0x50B090", VA = "0x1050BC90")]
		public SerializationSource(string namspace, Type[] includedTypes)
		{
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00006A08 File Offset: 0x00004C08
		[Token(Token = "0x6000C9A")]
		[Address(RVA = "0x50BBB0", Offset = "0x50AFB0", VA = "0x1050BBB0")]
		protected bool BaseEquals(SerializationSource other)
		{
			return default(bool);
		}

		// Token: 0x0400069E RID: 1694
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400069E")]
		private Type[] includedTypes;

		// Token: 0x0400069F RID: 1695
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400069F")]
		private string namspace;

		// Token: 0x040006A0 RID: 1696
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006A0")]
		private bool canBeGenerated;
	}
}

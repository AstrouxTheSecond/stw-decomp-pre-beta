using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200044F RID: 1103
	[Token(Token = "0x200044F")]
	internal sealed class InternalFE
	{
		// Token: 0x06002336 RID: 9014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002336")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public InternalFE()
		{
		}

		// Token: 0x040014DA RID: 5338
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014DA")]
		internal FormatterTypeStyle FEtypeFormat;

		// Token: 0x040014DB RID: 5339
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014DB")]
		internal FormatterAssemblyStyle FEassemblyFormat;

		// Token: 0x040014DC RID: 5340
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014DC")]
		internal TypeFilterLevel FEsecurityLevel;

		// Token: 0x040014DD RID: 5341
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40014DD")]
		internal InternalSerializerTypeE FEserializerTypeEnum;
	}
}

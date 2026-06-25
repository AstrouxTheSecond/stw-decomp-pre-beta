using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000423 RID: 1059
	[Token(Token = "0x2000423")]
	internal sealed class BinaryCrossAppDomainMap
	{
		// Token: 0x060021F3 RID: 8691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryCrossAppDomainMap()
		{
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F4")]
		[Address(RVA = "0x65EFC0", Offset = "0x65E3C0", VA = "0x1065EFC0", Slot = "4")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0400131E RID: 4894
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400131E")]
		internal int crossAppDomainArrayIndex;
	}
}

using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000422 RID: 1058
	[Token(Token = "0x2000422")]
	internal sealed class BinaryCrossAppDomainString
	{
		// Token: 0x060021F0 RID: 8688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryCrossAppDomainString()
		{
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F1")]
		[Address(RVA = "0x65EF80", Offset = "0x65E380", VA = "0x1065EF80", Slot = "4")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0400131C RID: 4892
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400131C")]
		internal int objectId;

		// Token: 0x0400131D RID: 4893
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400131D")]
		internal int value;
	}
}

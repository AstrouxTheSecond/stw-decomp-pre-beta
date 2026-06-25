using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200041D RID: 1053
	[Token(Token = "0x200041D")]
	internal sealed class BinaryCrossAppDomainAssembly
	{
		// Token: 0x060021DC RID: 8668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021DC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryCrossAppDomainAssembly()
		{
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021DD")]
		[Address(RVA = "0x65EF80", Offset = "0x65E380", VA = "0x1065EF80", Slot = "4")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021DE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x04001307 RID: 4871
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001307")]
		internal int assemId;

		// Token: 0x04001308 RID: 4872
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001308")]
		internal int assemblyIndex;
	}
}

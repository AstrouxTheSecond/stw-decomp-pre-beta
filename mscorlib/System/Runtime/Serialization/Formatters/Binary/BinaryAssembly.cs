using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200041C RID: 1052
	[Token(Token = "0x200041C")]
	internal sealed class BinaryAssembly
	{
		// Token: 0x060021D7 RID: 8663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryAssembly()
		{
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D8")]
		[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
		internal void Set(int assemId, string assemblyString)
		{
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D9")]
		[Address(RVA = "0x65E210", Offset = "0x65D610", VA = "0x1065E210", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021DA")]
		[Address(RVA = "0x65E1B0", Offset = "0x65D5B0", VA = "0x1065E1B0", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021DB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x04001305 RID: 4869
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001305")]
		internal int assemId;

		// Token: 0x04001306 RID: 4870
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001306")]
		internal string assemblyString;
	}
}

using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200041E RID: 1054
	[Token(Token = "0x200041E")]
	internal sealed class BinaryObject
	{
		// Token: 0x060021DF RID: 8671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021DF")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryObject()
		{
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E0")]
		[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
		internal void Set(int objectId, int mapId)
		{
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E1")]
		[Address(RVA = "0x6603D0", Offset = "0x65F7D0", VA = "0x106603D0", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E2")]
		[Address(RVA = "0x65EF80", Offset = "0x65E380", VA = "0x1065EF80", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x04001309 RID: 4873
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001309")]
		internal int objectId;

		// Token: 0x0400130A RID: 4874
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400130A")]
		internal int mapId;
	}
}

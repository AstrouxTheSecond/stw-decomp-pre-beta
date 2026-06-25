using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200042A RID: 1066
	[Token(Token = "0x200042A")]
	internal sealed class ObjectNull
	{
		// Token: 0x06002216 RID: 8726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002216")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal ObjectNull()
		{
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002217")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		internal void SetNullCount(int nullCount)
		{
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002218")]
		[Address(RVA = "0x666120", Offset = "0x665520", VA = "0x10666120", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002219")]
		[Address(RVA = "0x6660A0", Offset = "0x6654A0", VA = "0x106660A0")]
		public void Read(__BinaryParser input, BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600221A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0400133C RID: 4924
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400133C")]
		internal int nullCount;
	}
}

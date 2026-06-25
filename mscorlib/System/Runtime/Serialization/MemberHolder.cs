using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003F7 RID: 1015
	[Token(Token = "0x20003F7")]
	[Serializable]
	internal class MemberHolder
	{
		// Token: 0x060020EC RID: 8428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020EC")]
		[Address(RVA = "0x34A0D0", Offset = "0x3494D0", VA = "0x1034A0D0")]
		internal MemberHolder(Type type, StreamingContext ctx)
		{
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x00014178 File Offset: 0x00012378
		[Token(Token = "0x60020ED")]
		[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x00014190 File Offset: 0x00012390
		[Token(Token = "0x60020EE")]
		[Address(RVA = "0x34A010", Offset = "0x349410", VA = "0x1034A010", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0400128A RID: 4746
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400128A")]
		internal Type memberType;

		// Token: 0x0400128B RID: 4747
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400128B")]
		internal StreamingContext context;
	}
}

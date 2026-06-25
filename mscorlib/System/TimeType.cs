using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000197 RID: 407
	[Token(Token = "0x2000197")]
	internal class TimeType
	{
		// Token: 0x06000F85 RID: 3973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F85")]
		[Address(RVA = "0x9DA230", Offset = "0x9D9630", VA = "0x109DA230")]
		public TimeType(int offset, bool is_dst, string abbrev)
		{
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F86")]
		[Address(RVA = "0x9D9FF0", Offset = "0x9D93F0", VA = "0x109D9FF0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000848 RID: 2120
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000848")]
		public readonly int Offset;

		// Token: 0x04000849 RID: 2121
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000849")]
		public readonly bool IsDst;

		// Token: 0x0400084A RID: 2122
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400084A")]
		public string Name;
	}
}

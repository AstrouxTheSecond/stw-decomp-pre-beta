using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000167 RID: 359
	[Token(Token = "0x2000167")]
	internal sealed class DelegateData
	{
		// Token: 0x06000E27 RID: 3623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E27")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DelegateData()
		{
		}

		// Token: 0x040005EC RID: 1516
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005EC")]
		public Type target_type;

		// Token: 0x040005ED RID: 1517
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005ED")]
		public string method_name;

		// Token: 0x040005EE RID: 1518
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005EE")]
		public bool curried_first_arg;
	}
}

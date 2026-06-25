using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public class CommandAttribute : Attribute
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x62C750", Offset = "0x62BB50", VA = "0x1062C750")]
		public CommandAttribute()
		{
		}

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000002")]
		public int channel;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000003")]
		public bool requiresAuthority;
	}
}

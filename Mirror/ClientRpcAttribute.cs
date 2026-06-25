using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	public class ClientRpcAttribute : Attribute
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x62C750", Offset = "0x62BB50", VA = "0x1062C750")]
		public ClientRpcAttribute()
		{
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000004")]
		public int channel;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000005")]
		public bool includeOwner;
	}
}

using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000347 RID: 839
	[Token(Token = "0x2000347")]
	[FriendAccessAllowed]
	internal enum AsyncCausalityStatus
	{
		// Token: 0x0400104D RID: 4173
		[Token(Token = "0x400104D")]
		Started,
		// Token: 0x0400104E RID: 4174
		[Token(Token = "0x400104E")]
		Completed,
		// Token: 0x0400104F RID: 4175
		[Token(Token = "0x400104F")]
		Canceled,
		// Token: 0x04001050 RID: 4176
		[Token(Token = "0x4001050")]
		Error
	}
}

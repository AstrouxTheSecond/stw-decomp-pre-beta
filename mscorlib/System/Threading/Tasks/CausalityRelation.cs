using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000348 RID: 840
	[Token(Token = "0x2000348")]
	internal enum CausalityRelation
	{
		// Token: 0x04001052 RID: 4178
		[Token(Token = "0x4001052")]
		AssignDelegate,
		// Token: 0x04001053 RID: 4179
		[Token(Token = "0x4001053")]
		Join,
		// Token: 0x04001054 RID: 4180
		[Token(Token = "0x4001054")]
		Choice,
		// Token: 0x04001055 RID: 4181
		[Token(Token = "0x4001055")]
		Cancel,
		// Token: 0x04001056 RID: 4182
		[Token(Token = "0x4001056")]
		Error
	}
}

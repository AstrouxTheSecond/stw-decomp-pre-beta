using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000323 RID: 803
	[Token(Token = "0x2000323")]
	[Serializable]
	internal enum StackCrawlMark
	{
		// Token: 0x04000FC4 RID: 4036
		[Token(Token = "0x4000FC4")]
		LookForMe,
		// Token: 0x04000FC5 RID: 4037
		[Token(Token = "0x4000FC5")]
		LookForMyCaller,
		// Token: 0x04000FC6 RID: 4038
		[Token(Token = "0x4000FC6")]
		LookForMyCallersCaller,
		// Token: 0x04000FC7 RID: 4039
		[Token(Token = "0x4000FC7")]
		LookForThread
	}
}

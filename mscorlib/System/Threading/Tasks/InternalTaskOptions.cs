using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000361 RID: 865
	[Token(Token = "0x2000361")]
	[Flags]
	[Serializable]
	internal enum InternalTaskOptions
	{
		// Token: 0x040010C5 RID: 4293
		[Token(Token = "0x40010C5")]
		None = 0,
		// Token: 0x040010C6 RID: 4294
		[Token(Token = "0x40010C6")]
		InternalOptionsMask = 65280,
		// Token: 0x040010C7 RID: 4295
		[Token(Token = "0x40010C7")]
		ChildReplica = 256,
		// Token: 0x040010C8 RID: 4296
		[Token(Token = "0x40010C8")]
		ContinuationTask = 512,
		// Token: 0x040010C9 RID: 4297
		[Token(Token = "0x40010C9")]
		PromiseTask = 1024,
		// Token: 0x040010CA RID: 4298
		[Token(Token = "0x40010CA")]
		SelfReplicating = 2048,
		// Token: 0x040010CB RID: 4299
		[Token(Token = "0x40010CB")]
		LazyCancellation = 4096,
		// Token: 0x040010CC RID: 4300
		[Token(Token = "0x40010CC")]
		QueuedByRuntime = 8192,
		// Token: 0x040010CD RID: 4301
		[Token(Token = "0x40010CD")]
		DoNotDispose = 16384
	}
}

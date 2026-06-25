using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x0200035E RID: 862
	[Token(Token = "0x200035E")]
	internal sealed class CompletionActionInvoker : IThreadPoolWorkItem
	{
		// Token: 0x06001DDD RID: 7645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DDD")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal CompletionActionInvoker(ITaskCompletionAction action, Task completingTask)
		{
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DDE")]
		[Address(RVA = "0x883EB0", Offset = "0x8832B0", VA = "0x10883EB0", Slot = "4")]
		public void ExecuteWorkItem()
		{
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DDF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public void MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x040010BA RID: 4282
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40010BA")]
		private readonly ITaskCompletionAction m_action;

		// Token: 0x040010BB RID: 4283
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40010BB")]
		private readonly Task m_completingTask;
	}
}

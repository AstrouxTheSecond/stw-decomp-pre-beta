using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000369 RID: 873
	[Token(Token = "0x2000369")]
	internal class StandardTaskContinuation : TaskContinuation
	{
		// Token: 0x06001DED RID: 7661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DED")]
		[Address(RVA = "0x88C210", Offset = "0x88B610", VA = "0x1088C210")]
		internal StandardTaskContinuation(Task task, TaskContinuationOptions options, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DEE")]
		[Address(RVA = "0x88C0B0", Offset = "0x88B4B0", VA = "0x1088C0B0", Slot = "4")]
		internal override void Run(Task completedTask, bool bCanInlineContinuationTask)
		{
		}

		// Token: 0x040010E2 RID: 4322
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40010E2")]
		internal readonly Task m_task;

		// Token: 0x040010E3 RID: 4323
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40010E3")]
		internal readonly TaskContinuationOptions m_options;

		// Token: 0x040010E4 RID: 4324
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010E4")]
		private readonly TaskScheduler m_taskScheduler;
	}
}

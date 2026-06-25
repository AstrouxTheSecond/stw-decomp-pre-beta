using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x0200036C RID: 876
	[Token(Token = "0x200036C")]
	internal sealed class TaskSchedulerAwaitTaskContinuation : AwaitTaskContinuation
	{
		// Token: 0x06001DF7 RID: 7671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DF7")]
		[Address(RVA = "0x88C620", Offset = "0x88BA20", VA = "0x1088C620")]
		internal TaskSchedulerAwaitTaskContinuation(TaskScheduler scheduler, Action action, bool flowExecutionContext, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DF8")]
		[Address(RVA = "0x88E370", Offset = "0x88D770", VA = "0x1088E370", Slot = "4")]
		internal sealed override void Run(Task ignored, bool canInlineContinuationTask)
		{
		}

		// Token: 0x040010E9 RID: 4329
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010E9")]
		private readonly TaskScheduler m_scheduler;

		// Token: 0x0200036D RID: 877
		[Token(Token = "0x200036D")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001DF9 RID: 7673 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001DF9")]
			[Address(RVA = "0x896A20", Offset = "0x895E20", VA = "0x10896A20")]
			static <>c()
			{
			}

			// Token: 0x06001DFA RID: 7674 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DFA")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001DFB RID: 7675 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DFB")]
			[Address(RVA = "0x896330", Offset = "0x895730", VA = "0x10896330")]
			internal void <Run>b__2_0(object state)
			{
			}

			// Token: 0x040010EA RID: 4330
			[Token(Token = "0x40010EA")]
			public static readonly TaskSchedulerAwaitTaskContinuation.<>c <>9;

			// Token: 0x040010EB RID: 4331
			[Token(Token = "0x40010EB")]
			public static Action<object> <>9__2_0;
		}
	}
}

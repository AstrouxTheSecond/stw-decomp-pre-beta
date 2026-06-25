using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x0200036E RID: 878
	[Token(Token = "0x200036E")]
	internal class AwaitTaskContinuation : TaskContinuation, IThreadPoolWorkItem
	{
		// Token: 0x06001DFC RID: 7676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DFC")]
		[Address(RVA = "0x881B40", Offset = "0x880F40", VA = "0x10881B40")]
		internal AwaitTaskContinuation(Action action, bool flowExecutionContext, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DFD")]
		[Address(RVA = "0x881AD0", Offset = "0x880ED0", VA = "0x10881AD0")]
		internal AwaitTaskContinuation(Action action, bool flowExecutionContext)
		{
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DFE")]
		[Address(RVA = "0x881210", Offset = "0x880610", VA = "0x10881210")]
		protected Task CreateTask(Action<object> action, object state, TaskScheduler scheduler)
		{
			return null;
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DFF")]
		[Address(RVA = "0x881880", Offset = "0x880C80", VA = "0x10881880", Slot = "4")]
		internal override void Run(Task task, bool canInlineContinuationTask)
		{
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x00013368 File Offset: 0x00011568
		[Token(Token = "0x17000412")]
		internal static bool IsValidLocationForInlining
		{
			[Token(Token = "0x6001E00")]
			[Address(RVA = "0x881BB0", Offset = "0x880FB0", VA = "0x10881BB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E01")]
		[Address(RVA = "0x8812E0", Offset = "0x8806E0", VA = "0x108812E0")]
		private void ExecuteWorkItemHelper()
		{
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E02")]
		[Address(RVA = "0x881920", Offset = "0x880D20", VA = "0x10881920", Slot = "5")]
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E03")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E04")]
		[Address(RVA = "0x881500", Offset = "0x880900", VA = "0x10881500")]
		private static void InvokeAction(object state)
		{
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E05")]
		[Address(RVA = "0x881440", Offset = "0x880840", VA = "0x10881440")]
		protected static ContextCallback GetInvokeActionCallback()
		{
			return null;
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E06")]
		[Address(RVA = "0x881560", Offset = "0x880960", VA = "0x10881560")]
		protected void RunCallback(ContextCallback callback, object state, ref Task currentTask)
		{
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E07")]
		[Address(RVA = "0x881720", Offset = "0x880B20", VA = "0x10881720")]
		internal static void RunOrScheduleAction(Action action, bool allowInlining, ref Task currentTask)
		{
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E08")]
		[Address(RVA = "0x881A60", Offset = "0x880E60", VA = "0x10881A60")]
		internal static void UnsafeScheduleAction(Action action, Task task)
		{
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E09")]
		[Address(RVA = "0x881960", Offset = "0x880D60", VA = "0x10881960")]
		protected static void ThrowAsyncIfNecessary(Exception exc)
		{
		}

		// Token: 0x040010EC RID: 4332
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40010EC")]
		private readonly ExecutionContext m_capturedContext;

		// Token: 0x040010ED RID: 4333
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40010ED")]
		protected readonly Action m_action;

		// Token: 0x040010EE RID: 4334
		[Token(Token = "0x40010EE")]
		private static ContextCallback s_invokeActionCallback;

		// Token: 0x0200036F RID: 879
		[Token(Token = "0x200036F")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001E0A RID: 7690 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001E0A")]
			[Address(RVA = "0x896B10", Offset = "0x895F10", VA = "0x10896B10")]
			static <>c()
			{
			}

			// Token: 0x06001E0B RID: 7691 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E0B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001E0C RID: 7692 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E0C")]
			[Address(RVA = "0x896420", Offset = "0x895820", VA = "0x10896420")]
			internal void <ThrowAsyncIfNecessary>b__17_0(object s)
			{
			}

			// Token: 0x040010EF RID: 4335
			[Token(Token = "0x40010EF")]
			public static readonly AwaitTaskContinuation.<>c <>9;

			// Token: 0x040010F0 RID: 4336
			[Token(Token = "0x40010F0")]
			public static WaitCallback <>9__17_0;
		}
	}
}

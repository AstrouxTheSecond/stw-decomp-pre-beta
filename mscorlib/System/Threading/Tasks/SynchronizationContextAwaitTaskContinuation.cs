using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x0200036A RID: 874
	[Token(Token = "0x200036A")]
	internal sealed class SynchronizationContextAwaitTaskContinuation : AwaitTaskContinuation
	{
		// Token: 0x06001DEF RID: 7663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DEF")]
		[Address(RVA = "0x88C620", Offset = "0x88BA20", VA = "0x1088C620")]
		internal SynchronizationContextAwaitTaskContinuation(SynchronizationContext context, Action action, bool flowExecutionContext, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DF0")]
		[Address(RVA = "0x88C3E0", Offset = "0x88B7E0", VA = "0x1088C3E0", Slot = "4")]
		internal sealed override void Run(Task task, bool canInlineContinuationTask)
		{
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DF1")]
		[Address(RVA = "0x88C350", Offset = "0x88B750", VA = "0x1088C350")]
		private static void PostAction(object state)
		{
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DF2")]
		[Address(RVA = "0x88C2B0", Offset = "0x88B6B0", VA = "0x1088C2B0")]
		private static ContextCallback GetPostActionCallback()
		{
			return null;
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001DF3")]
		[Address(RVA = "0x88C5A0", Offset = "0x88B9A0", VA = "0x1088C5A0")]
		static SynchronizationContextAwaitTaskContinuation()
		{
		}

		// Token: 0x040010E5 RID: 4325
		[Token(Token = "0x40010E5")]
		private static readonly SendOrPostCallback s_postCallback;

		// Token: 0x040010E6 RID: 4326
		[Token(Token = "0x40010E6")]
		private static ContextCallback s_postActionCallback;

		// Token: 0x040010E7 RID: 4327
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010E7")]
		private readonly SynchronizationContext m_syncContext;

		// Token: 0x0200036B RID: 875
		[Token(Token = "0x200036B")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001DF4 RID: 7668 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001DF4")]
			[Address(RVA = "0x896A70", Offset = "0x895E70", VA = "0x10896A70")]
			static <>c()
			{
			}

			// Token: 0x06001DF5 RID: 7669 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DF5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001DF6 RID: 7670 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DF6")]
			[Address(RVA = "0x8965B0", Offset = "0x8959B0", VA = "0x108965B0")]
			internal void <.cctor>b__7_0(object state)
			{
			}

			// Token: 0x040010E8 RID: 4328
			[Token(Token = "0x40010E8")]
			public static readonly SynchronizationContextAwaitTaskContinuation.<>c <>9;
		}
	}
}

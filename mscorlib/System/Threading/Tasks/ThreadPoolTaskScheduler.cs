using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x0200037A RID: 890
	[Token(Token = "0x200037A")]
	internal sealed class ThreadPoolTaskScheduler : TaskScheduler
	{
		// Token: 0x06001E44 RID: 7748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E44")]
		[Address(RVA = "0x9D5E70", Offset = "0x9D5270", VA = "0x109D5E70")]
		internal ThreadPoolTaskScheduler()
		{
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E45")]
		[Address(RVA = "0x9D5AF0", Offset = "0x9D4EF0", VA = "0x109D5AF0")]
		private static void LongRunningThreadWork(object obj)
		{
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E46")]
		[Address(RVA = "0x9D5BF0", Offset = "0x9D4FF0", VA = "0x109D5BF0", Slot = "4")]
		protected internal override void QueueTask(Task task)
		{
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00013440 File Offset: 0x00011640
		[Token(Token = "0x6001E47")]
		[Address(RVA = "0x9D5D30", Offset = "0x9D5130", VA = "0x109D5D30", Slot = "5")]
		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			return default(bool);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00013458 File Offset: 0x00011658
		[Token(Token = "0x6001E48")]
		[Address(RVA = "0x9D5D10", Offset = "0x9D5110", VA = "0x109D5D10", Slot = "6")]
		protected internal override bool TryDequeue(Task task)
		{
			return default(bool);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E49")]
		[Address(RVA = "0x9D5B60", Offset = "0x9D4F60", VA = "0x109D5B60", Slot = "7")]
		internal override void NotifyWorkItemProgress()
		{
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x00013470 File Offset: 0x00011670
		[Token(Token = "0x1700041D")]
		internal override bool RequiresAtomicStartTransition
		{
			[Token(Token = "0x6001E4A")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001E4B")]
		[Address(RVA = "0x9D5E20", Offset = "0x9D5220", VA = "0x109D5E20")]
		static ThreadPoolTaskScheduler()
		{
		}

		// Token: 0x0400110B RID: 4363
		[Token(Token = "0x400110B")]
		private static readonly ParameterizedThreadStart s_longRunningThreadWork;
	}
}

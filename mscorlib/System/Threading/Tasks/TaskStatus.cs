using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Represents the current stage in the lifecycle of a <see cref="T:System.Threading.Tasks.Task" />.</summary>
	// Token: 0x02000357 RID: 855
	[Token(Token = "0x2000357")]
	public enum TaskStatus
	{
		/// <summary>The task has been initialized but has not yet been scheduled.</summary>
		// Token: 0x04001077 RID: 4215
		[Token(Token = "0x4001077")]
		Created,
		/// <summary>The task is waiting to be activated and scheduled internally by the .NET Framework infrastructure.</summary>
		// Token: 0x04001078 RID: 4216
		[Token(Token = "0x4001078")]
		WaitingForActivation,
		/// <summary>The task has been scheduled for execution but has not yet begun executing.</summary>
		// Token: 0x04001079 RID: 4217
		[Token(Token = "0x4001079")]
		WaitingToRun,
		/// <summary>The task is running but has not yet completed.</summary>
		// Token: 0x0400107A RID: 4218
		[Token(Token = "0x400107A")]
		Running,
		/// <summary>The task has finished executing and is implicitly waiting for attached child tasks to complete.</summary>
		// Token: 0x0400107B RID: 4219
		[Token(Token = "0x400107B")]
		WaitingForChildrenToComplete,
		/// <summary>The task completed execution successfully.</summary>
		// Token: 0x0400107C RID: 4220
		[Token(Token = "0x400107C")]
		RanToCompletion,
		/// <summary>The task acknowledged cancellation by throwing an OperationCanceledException with its own CancellationToken while the token was in signaled state, or the task's CancellationToken was already signaled before the task started executing. For more information, see Task Cancellation.</summary>
		// Token: 0x0400107D RID: 4221
		[Token(Token = "0x400107D")]
		Canceled,
		/// <summary>The task completed due to an unhandled exception.</summary>
		// Token: 0x0400107E RID: 4222
		[Token(Token = "0x400107E")]
		Faulted
	}
}

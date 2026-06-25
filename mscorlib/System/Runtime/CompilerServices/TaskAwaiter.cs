using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides an object that waits for the completion of an asynchronous task.</summary>
	// Token: 0x020004F5 RID: 1269
	[Token(Token = "0x20004F5")]
	public struct TaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x0600268A RID: 9866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600268A")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal TaskAwaiter(Task task)
		{
		}

		/// <summary>Gets a value that indicates whether the asynchronous task has completed.</summary>
		/// <returns>
		///   <see langword="true" /> if the task has completed; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Runtime.CompilerServices.TaskAwaiter" /> object was not properly initialized.</exception>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x000151E0 File Offset: 0x000133E0
		[Token(Token = "0x170005A5")]
		public bool IsCompleted
		{
			[Token(Token = "0x600268B")]
			[Address(RVA = "0x6903B0", Offset = "0x68F7B0", VA = "0x106903B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Sets the action to perform when the <see cref="T:System.Runtime.CompilerServices.TaskAwaiter" /> object stops waiting for the asynchronous task to complete.</summary>
		/// <param name="continuation">The action to perform when the wait operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="continuation" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Runtime.CompilerServices.TaskAwaiter" /> object was not properly initialized.</exception>
		// Token: 0x0600268C RID: 9868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600268C")]
		[Address(RVA = "0x6A0780", Offset = "0x69FB80", VA = "0x106A0780", Slot = "5")]
		public void OnCompleted(Action continuation)
		{
		}

		/// <summary>Schedules the continuation action for the asynchronous task that is associated with this awaiter.</summary>
		/// <param name="continuation">The action to invoke when the await operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="continuation" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
		// Token: 0x0600268D RID: 9869 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600268D")]
		[Address(RVA = "0x6A08B0", Offset = "0x69FCB0", VA = "0x106A08B0", Slot = "4")]
		public void UnsafeOnCompleted(Action continuation)
		{
		}

		/// <summary>Ends the wait for the completion of the asynchronous task.</summary>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Runtime.CompilerServices.TaskAwaiter" /> object was not properly initialized.</exception>
		/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
		/// <exception cref="T:System.Exception">The task completed in a <see cref="F:System.Threading.Tasks.TaskStatus.Faulted" /> state.</exception>
		// Token: 0x0600268E RID: 9870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600268E")]
		[Address(RVA = "0x690350", Offset = "0x68F750", VA = "0x10690350")]
		public void GetResult()
		{
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600268F")]
		[Address(RVA = "0x6A08D0", Offset = "0x69FCD0", VA = "0x106A08D0")]
		internal static void ValidateEnd(Task task)
		{
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002690")]
		[Address(RVA = "0x6A05B0", Offset = "0x69F9B0", VA = "0x106A05B0")]
		private static void HandleNonSuccessAndDebuggerNotification(Task task)
		{
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002691")]
		[Address(RVA = "0x6A07A0", Offset = "0x69FBA0", VA = "0x106A07A0")]
		private static void ThrowForNonSuccess(Task task)
		{
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002692")]
		[Address(RVA = "0x6A06F0", Offset = "0x69FAF0", VA = "0x106A06F0")]
		internal static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext)
		{
		}

		// Token: 0x04001676 RID: 5750
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001676")]
		private readonly Task m_task;
	}
}

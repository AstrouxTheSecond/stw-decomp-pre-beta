using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents an object that waits for the completion of an asynchronous task and provides a parameter for the result.</summary>
	/// <typeparam name="TResult">The result for the task.</typeparam>
	// Token: 0x020004F6 RID: 1270
	[Token(Token = "0x20004F6")]
	public struct TaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x06002693 RID: 9875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002693")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal TaskAwaiter(Task<TResult> task)
		{
		}

		/// <summary>Gets a value that indicates whether the asynchronous task has completed.</summary>
		/// <returns>
		///   <see langword="true" /> if the task has completed; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Runtime.CompilerServices.TaskAwaiter`1" /> object was not properly initialized.</exception>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x000151F8 File Offset: 0x000133F8
		[Token(Token = "0x170005A6")]
		public bool IsCompleted
		{
			[Token(Token = "0x6002694")]
			[Address(RVA = "0x6903B0", Offset = "0x68F7B0", VA = "0x106903B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Sets the action to perform when the <see cref="T:System.Runtime.CompilerServices.TaskAwaiter`1" /> object stops waiting for the asynchronous task to complete.</summary>
		/// <param name="continuation">The action to perform when the wait operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="continuation" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Runtime.CompilerServices.TaskAwaiter`1" /> object was not properly initialized.</exception>
		// Token: 0x06002695 RID: 9877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002695")]
		[Address(RVA = "0x6A0780", Offset = "0x69FB80", VA = "0x106A0780", Slot = "5")]
		public void OnCompleted(Action continuation)
		{
		}

		/// <summary>Schedules the continuation action for the asynchronous task associated with this awaiter.</summary>
		/// <param name="continuation">The action to invoke when the await operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="continuation" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
		// Token: 0x06002696 RID: 9878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002696")]
		[Address(RVA = "0x6A08B0", Offset = "0x69FCB0", VA = "0x106A08B0", Slot = "4")]
		public void UnsafeOnCompleted(Action continuation)
		{
		}

		/// <summary>Ends the wait for the completion of the asynchronous task.</summary>
		/// <returns>The result of the completed task.</returns>
		/// <exception cref="T:System.NullReferenceException">The <see cref="T:System.Runtime.CompilerServices.TaskAwaiter`1" /> object was not properly initialized.</exception>
		/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
		/// <exception cref="T:System.Exception">The task completed in a <see cref="F:System.Threading.Tasks.TaskStatus.Faulted" /> state.</exception>
		// Token: 0x06002697 RID: 9879 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002697")]
		[Address(RVA = "0xB40E50", Offset = "0xB40250", VA = "0x10B40E50")]
		public TResult GetResult()
		{
			return null;
		}

		// Token: 0x04001677 RID: 5751
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001677")]
		private readonly Task<TResult> m_task;
	}
}

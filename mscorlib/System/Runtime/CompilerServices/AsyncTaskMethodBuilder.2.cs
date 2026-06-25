using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents a builder for asynchronous methods that returns a task and provides a parameter for the result.</summary>
	/// <typeparam name="TResult">The result to use to complete the task.</typeparam>
	// Token: 0x020004E6 RID: 1254
	[Token(Token = "0x20004E6")]
	public struct AsyncTaskMethodBuilder<TResult>
	{
		/// <summary>Creates an instance of the <see cref="T:System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1" /> class.</summary>
		/// <returns>A new instance of the builder.</returns>
		// Token: 0x0600265B RID: 9819 RVA: 0x000151C8 File Offset: 0x000133C8
		[Token(Token = "0x600265B")]
		[Address(RVA = "0x68CFA0", Offset = "0x68C3A0", VA = "0x1068CFA0")]
		public static AsyncTaskMethodBuilder<TResult> Create()
		{
			return default(AsyncTaskMethodBuilder<TResult>);
		}

		/// <summary>Begins running the builder with the associated state machine.</summary>
		/// <param name="stateMachine">The state machine instance, passed by reference.</param>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stateMachine" /> is <see langword="null" />.</exception>
		// Token: 0x0600265C RID: 9820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600265C")]
		[Address(RVA = "0x26DE50", Offset = "0x26D250", VA = "0x1026DE50")]
		[DebuggerStepThrough]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
		}

		/// <summary>Associates the builder with the specified state machine.</summary>
		/// <param name="stateMachine">The state machine instance to associate with the builder.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stateMachine" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The state machine was previously set.</exception>
		// Token: 0x0600265D RID: 9821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600265D")]
		[Address(RVA = "0xAA3FC0", Offset = "0xAA33C0", VA = "0x10AA3FC0")]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		/// <summary>Schedules the state machine to proceed to the next action when the specified awaiter completes.</summary>
		/// <param name="awaiter">The awaiter.</param>
		/// <param name="stateMachine">The state machine.</param>
		/// <typeparam name="TAwaiter">The type of the awaiter.</typeparam>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		// Token: 0x0600265E RID: 9822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600265E")]
		[Address(RVA = "0x2690D0", Offset = "0x2684D0", VA = "0x102690D0")]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
		}

		/// <summary>Schedules the state machine to proceed to the next action when the specified awaiter completes. This method can be called from partially trusted code.</summary>
		/// <param name="awaiter">The awaiter.</param>
		/// <param name="stateMachine">The state machine.</param>
		/// <typeparam name="TAwaiter">The type of the awaiter.</typeparam>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		// Token: 0x0600265F RID: 9823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600265F")]
		[Address(RVA = "0x26D660", Offset = "0x26CA60", VA = "0x1026D660")]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
		}

		/// <summary>Gets the task for this builder.</summary>
		/// <returns>The task for this builder.</returns>
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005A1")]
		public Task<TResult> Task
		{
			[Token(Token = "0x6002660")]
			[Address(RVA = "0xAA4540", Offset = "0xAA3940", VA = "0x10AA4540")]
			get
			{
				return null;
			}
		}

		/// <summary>Marks the task as successfully completed.</summary>
		/// <param name="result">The result to use to complete the task.</param>
		/// <exception cref="T:System.InvalidOperationException">The task has already completed.</exception>
		// Token: 0x06002661 RID: 9825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002661")]
		[Address(RVA = "0xAA3CD0", Offset = "0xAA30D0", VA = "0x10AA3CD0")]
		public void SetResult(TResult result)
		{
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002662")]
		[Address(RVA = "0xAA36D0", Offset = "0xAA2AD0", VA = "0x10AA36D0")]
		internal void SetResult(Task<TResult> completedTask)
		{
		}

		/// <summary>Marks the task as failed and binds the specified exception to the task.</summary>
		/// <param name="exception">The exception to bind to the task.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="exception" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The task has already completed.</exception>
		// Token: 0x06002663 RID: 9827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002663")]
		[Address(RVA = "0xAA2CB0", Offset = "0xAA20B0", VA = "0x10AA2CB0")]
		public void SetException(Exception exception)
		{
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002664")]
		[Address(RVA = "0xA9E850", Offset = "0xA9DC50", VA = "0x10A9E850")]
		private Task<TResult> GetTaskForResult(TResult result)
		{
			return null;
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002665")]
		[Address(RVA = "0xAA40A0", Offset = "0xAA34A0", VA = "0x10AA40A0")]
		static AsyncTaskMethodBuilder()
		{
		}

		// Token: 0x04001660 RID: 5728
		[Token(Token = "0x4001660")]
		internal static readonly Task<TResult> s_defaultResultTask;

		// Token: 0x04001661 RID: 5729
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001661")]
		private AsyncMethodBuilderCore m_coreState;

		// Token: 0x04001662 RID: 5730
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001662")]
		private Task<TResult> m_task;
	}
}

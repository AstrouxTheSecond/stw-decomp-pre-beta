using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents a builder for asynchronous methods that return a task.</summary>
	// Token: 0x020004E5 RID: 1253
	[Token(Token = "0x20004E5")]
	public struct AsyncTaskMethodBuilder
	{
		/// <summary>Creates an instance of the <see cref="T:System.Runtime.CompilerServices.AsyncTaskMethodBuilder" /> class.</summary>
		/// <returns>A new instance of the builder.</returns>
		// Token: 0x06002652 RID: 9810 RVA: 0x000151B0 File Offset: 0x000133B0
		[Token(Token = "0x6002652")]
		[Address(RVA = "0x68CFA0", Offset = "0x68C3A0", VA = "0x1068CFA0")]
		public static AsyncTaskMethodBuilder Create()
		{
			return default(AsyncTaskMethodBuilder);
		}

		/// <summary>Begins running the builder with the associated state machine.</summary>
		/// <param name="stateMachine">The state machine instance, passed by reference.</param>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stateMachine" /> is <see langword="null" />.</exception>
		// Token: 0x06002653 RID: 9811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002653")]
		[Address(RVA = "0x5CE1F0", Offset = "0x5CD5F0", VA = "0x105CE1F0")]
		[DebuggerStepThrough]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
		}

		/// <summary>Associates the builder with the specified state machine.</summary>
		/// <param name="stateMachine">The state machine instance to associate with the builder.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stateMachine" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The state machine was previously set.</exception>
		// Token: 0x06002654 RID: 9812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002654")]
		[Address(RVA = "0x68D060", Offset = "0x68C460", VA = "0x1068D060")]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		/// <summary>Schedules the state machine to proceed to the next action when the specified awaiter completes.</summary>
		/// <param name="awaiter">The awaiter.</param>
		/// <param name="stateMachine">The state machine.</param>
		/// <typeparam name="TAwaiter">The type of the awaiter.</typeparam>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		// Token: 0x06002655 RID: 9813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002655")]
		[Address(RVA = "0x5CDDE0", Offset = "0x5CD1E0", VA = "0x105CDDE0")]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
		}

		/// <summary>Schedules the state machine to proceed to the next action when the specified awaiter completes. This method can be called from partially trusted code.</summary>
		/// <param name="awaiter">The awaiter.</param>
		/// <param name="stateMachine">The state machine.</param>
		/// <typeparam name="TAwaiter">The type of the awaiter.</typeparam>
		/// <typeparam name="TStateMachine">The type of the state machine.</typeparam>
		// Token: 0x06002656 RID: 9814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002656")]
		[Address(RVA = "0x5CDF20", Offset = "0x5CD320", VA = "0x105CDF20")]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
		}

		/// <summary>Gets the task for this builder.</summary>
		/// <returns>The task for this builder.</returns>
		/// <exception cref="T:System.InvalidOperationException">The builder is not initialized.</exception>
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005A0")]
		public Task Task
		{
			[Token(Token = "0x6002657")]
			[Address(RVA = "0x68D100", Offset = "0x68C500", VA = "0x1068D100")]
			get
			{
				return null;
			}
		}

		/// <summary>Marks the task as successfully completed.</summary>
		/// <exception cref="T:System.InvalidOperationException">The task has already completed.  
		///  -or-  
		///  The builder is not initialized.</exception>
		// Token: 0x06002658 RID: 9816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002658")]
		[Address(RVA = "0x68D000", Offset = "0x68C400", VA = "0x1068D000")]
		public void SetResult()
		{
		}

		/// <summary>Marks the task as failed and binds the specified exception to the task.</summary>
		/// <param name="exception">The exception to bind to the task.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="exception" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The task has already completed.  
		///  -or-  
		///  The builder is not initialized.</exception>
		// Token: 0x06002659 RID: 9817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002659")]
		[Address(RVA = "0x68CFC0", Offset = "0x68C3C0", VA = "0x1068CFC0")]
		public void SetException(Exception exception)
		{
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600265A")]
		[Address(RVA = "0x68D0A0", Offset = "0x68C4A0", VA = "0x1068D0A0")]
		static AsyncTaskMethodBuilder()
		{
		}

		// Token: 0x0400165E RID: 5726
		[Token(Token = "0x400165E")]
		private static readonly Task<VoidTaskResult> s_cachedCompleted;

		// Token: 0x0400165F RID: 5727
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400165F")]
		private AsyncTaskMethodBuilder<VoidTaskResult> m_builder;
	}
}

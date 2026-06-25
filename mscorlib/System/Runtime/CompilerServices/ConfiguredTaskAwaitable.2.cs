using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides an awaitable object that enables configured awaits on a task.</summary>
	/// <typeparam name="TResult">The type of the result produced by this <see cref="T:System.Threading.Tasks.Task`1" />.</typeparam>
	// Token: 0x020004F9 RID: 1273
	[Token(Token = "0x20004F9")]
	public struct ConfiguredTaskAwaitable<TResult>
	{
		// Token: 0x0600269F RID: 9887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600269F")]
		[Address(RVA = "0xB40DA0", Offset = "0xB401A0", VA = "0x10B40DA0")]
		internal ConfiguredTaskAwaitable(Task<TResult> task, bool continueOnCapturedContext)
		{
		}

		/// <summary>Returns an awaiter for this awaitable object.</summary>
		/// <returns>The awaiter.</returns>
		// Token: 0x060026A0 RID: 9888 RVA: 0x00015240 File Offset: 0x00013440
		[Token(Token = "0x60026A0")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310")]
		public ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter GetAwaiter()
		{
			return default(ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter);
		}

		// Token: 0x0400167B RID: 5755
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400167B")]
		private readonly ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter m_configuredTaskAwaiter;

		/// <summary>Provides an awaiter for an awaitable object(<see cref="T:System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1" />).</summary>
		/// <typeparam name="TResult" />
		// Token: 0x020004FA RID: 1274
		[Token(Token = "0x20004FA")]
		public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x060026A1 RID: 9889 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026A1")]
			[Address(RVA = "0x4CC470", Offset = "0x4CB870", VA = "0x104CC470")]
			internal ConfiguredTaskAwaiter(Task<TResult> task, bool continueOnCapturedContext)
			{
			}

			/// <summary>Gets a value that specifies whether the task being awaited has been completed.</summary>
			/// <returns>
			///   <see langword="true" /> if the task being awaited has been completed; otherwise, <see langword="false" />.</returns>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x170005A8 RID: 1448
			// (get) Token: 0x060026A2 RID: 9890 RVA: 0x00015258 File Offset: 0x00013458
			[Token(Token = "0x170005A8")]
			public bool IsCompleted
			{
				[Token(Token = "0x60026A2")]
				[Address(RVA = "0x6903B0", Offset = "0x68F7B0", VA = "0x106903B0")]
				get
				{
					return default(bool);
				}
			}

			/// <summary>Schedules the continuation action for the task associated with this awaiter.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is <see langword="null" />.</exception>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x060026A3 RID: 9891 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026A3")]
			[Address(RVA = "0x690370", Offset = "0x68F770", VA = "0x10690370", Slot = "5")]
			public void OnCompleted(Action continuation)
			{
			}

			/// <summary>Schedules the continuation action for the task associated with this awaiter.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is <see langword="null" />.</exception>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x060026A4 RID: 9892 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026A4")]
			[Address(RVA = "0x690390", Offset = "0x68F790", VA = "0x10690390", Slot = "4")]
			public void UnsafeOnCompleted(Action continuation)
			{
			}

			/// <summary>Ends the await on the completed task.</summary>
			/// <returns>The result of the completed task.</returns>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
			/// <exception cref="T:System.Exception">The task completed in a faulted state.</exception>
			// Token: 0x060026A5 RID: 9893 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60026A5")]
			[Address(RVA = "0xB40DE0", Offset = "0xB401E0", VA = "0x10B40DE0")]
			public TResult GetResult()
			{
				return null;
			}

			// Token: 0x0400167C RID: 5756
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400167C")]
			private readonly Task<TResult> m_task;

			// Token: 0x0400167D RID: 5757
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400167D")]
			private readonly bool m_continueOnCapturedContext;
		}
	}
}

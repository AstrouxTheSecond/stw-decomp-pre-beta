using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides an awaitable object that enables configured awaits on a task.</summary>
	// Token: 0x020004F7 RID: 1271
	[Token(Token = "0x20004F7")]
	public struct ConfiguredTaskAwaitable
	{
		// Token: 0x06002698 RID: 9880 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002698")]
		[Address(RVA = "0x690320", Offset = "0x68F720", VA = "0x10690320")]
		internal ConfiguredTaskAwaitable(Task task, bool continueOnCapturedContext)
		{
		}

		/// <summary>Returns an awaiter for this awaitable object.</summary>
		/// <returns>The awaiter.</returns>
		// Token: 0x06002699 RID: 9881 RVA: 0x00015210 File Offset: 0x00013410
		[Token(Token = "0x6002699")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310")]
		public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter GetAwaiter()
		{
			return default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
		}

		// Token: 0x04001678 RID: 5752
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001678")]
		private readonly ConfiguredTaskAwaitable.ConfiguredTaskAwaiter m_configuredTaskAwaiter;

		/// <summary>Provides an awaiter for an awaitable (<see cref="T:System.Runtime.CompilerServices.ConfiguredTaskAwaitable" />) object.</summary>
		// Token: 0x020004F8 RID: 1272
		[Token(Token = "0x20004F8")]
		public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x0600269A RID: 9882 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600269A")]
			[Address(RVA = "0x4CC470", Offset = "0x4CB870", VA = "0x104CC470")]
			internal ConfiguredTaskAwaiter(Task task, bool continueOnCapturedContext)
			{
			}

			/// <summary>Gets a value that specifies whether the task being awaited is completed.</summary>
			/// <returns>
			///   <see langword="true" /> if the task being awaited is completed; otherwise, <see langword="false" />.</returns>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x170005A7 RID: 1447
			// (get) Token: 0x0600269B RID: 9883 RVA: 0x00015228 File Offset: 0x00013428
			[Token(Token = "0x170005A7")]
			public bool IsCompleted
			{
				[Token(Token = "0x600269B")]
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
			// Token: 0x0600269C RID: 9884 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600269C")]
			[Address(RVA = "0x690370", Offset = "0x68F770", VA = "0x10690370", Slot = "5")]
			public void OnCompleted(Action continuation)
			{
			}

			/// <summary>Schedules the continuation action for the task associated with this awaiter.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is <see langword="null" />.</exception>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x0600269D RID: 9885 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600269D")]
			[Address(RVA = "0x690390", Offset = "0x68F790", VA = "0x10690390", Slot = "4")]
			public void UnsafeOnCompleted(Action continuation)
			{
			}

			/// <summary>Ends the await on the completed task.</summary>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
			/// <exception cref="T:System.Exception">The task completed in a faulted state.</exception>
			// Token: 0x0600269E RID: 9886 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600269E")]
			[Address(RVA = "0x690350", Offset = "0x68F750", VA = "0x10690350")]
			public void GetResult()
			{
			}

			// Token: 0x04001679 RID: 5753
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001679")]
			private readonly Task m_task;

			// Token: 0x0400167A RID: 5754
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400167A")]
			private readonly bool m_continueOnCapturedContext;
		}
	}
}

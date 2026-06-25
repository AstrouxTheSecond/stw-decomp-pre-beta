using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Represents an asynchronous operation that can return a value.</summary>
	/// <typeparam name="TResult">The type of the result produced by this <see cref="T:System.Threading.Tasks.Task`1" />.</typeparam>
	// Token: 0x0200034D RID: 845
	[Token(Token = "0x200034D")]
	[DebuggerTypeProxy(typeof(SystemThreadingTasks_FutureDebugView<>))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x207C0", Offset = "0x1FBC0")]
	public class Task<TResult> : Task
	{
		// Token: 0x06001D1B RID: 7451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D1B")]
		[Address(RVA = "0xB4BED0", Offset = "0xB4B2D0", VA = "0x10B4BED0")]
		internal Task()
		{
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D1C")]
		[Address(RVA = "0xB4B6B0", Offset = "0xB4AAB0", VA = "0x10B4B6B0")]
		internal Task(object state, TaskCreationOptions options)
		{
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D1D")]
		[Address(RVA = "0xB4B990", Offset = "0xB4AD90", VA = "0x10B4B990")]
		internal Task(TResult result)
		{
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D1E")]
		[Address(RVA = "0xB4BFC0", Offset = "0xB4B3C0", VA = "0x10B4BFC0")]
		internal Task(bool canceled, TResult result, TaskCreationOptions creationOptions, CancellationToken ct)
		{
		}

		/// <summary>Initializes a new <see cref="T:System.Threading.Tasks.Task`1" /> with the specified action, state, and options.</summary>
		/// <param name="function">The delegate that represents the code to execute in the task. When the function has completed, the task's <see cref="P:System.Threading.Tasks.Task`1.Result" /> property will be set to return the result value of the function.</param>
		/// <param name="state">An object representing data to be used by the function.</param>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> to be assigned to the new task.</param>
		/// <param name="creationOptions">The <see cref="T:System.Threading.Tasks.TaskCreationOptions" /> used to customize the task's behavior.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.CancellationTokenSource" /> that created <paramref name="cancellationToken" /> has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="creationOptions" /> argument specifies an invalid value for <see cref="T:System.Threading.Tasks.TaskCreationOptions" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06001D1F RID: 7455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D1F")]
		[Address(RVA = "0xB4BA90", Offset = "0xB4AE90", VA = "0x10B4BA90")]
		public Task(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions)
		{
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D20")]
		[Address(RVA = "0xB4BA00", Offset = "0xB4AE00", VA = "0x10B4BA00")]
		internal Task(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D21")]
		[Address(RVA = "0xB4B8D0", Offset = "0xB4ACD0", VA = "0x10B4B8D0")]
		internal Task(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D22")]
		[Address(RVA = "0xB4C300", Offset = "0xB4B700", VA = "0x10B4C300")]
		internal Task(Func<object, TResult> valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D23")]
		[Address(RVA = "0xB4B260", Offset = "0xB4A660", VA = "0x10B4B260")]
		internal Task(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D24")]
		[Address(RVA = "0xB4ADD0", Offset = "0xB4A1D0", VA = "0x10B4ADD0")]
		internal static Task<TResult> StartNew(Task parent, Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D25")]
		[Address(RVA = "0xB4A650", Offset = "0xB49A50", VA = "0x10B4A650")]
		internal static Task<TResult> StartNew(Task parent, Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x00012EA0 File Offset: 0x000110A0
		[Token(Token = "0x6001D26")]
		[Address(RVA = "0xB4AF50", Offset = "0xB4A350", VA = "0x10B4AF50")]
		internal bool TrySetResult(TResult result)
		{
			return default(bool);
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D27")]
		[Address(RVA = "0xB4A1A0", Offset = "0xB495A0", VA = "0x10B4A1A0")]
		internal void DangerousSetResult(TResult result)
		{
		}

		/// <summary>Gets the result value of this <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
		/// <returns>The result value of this <see cref="T:System.Threading.Tasks.Task`1" />, which is of the same type as the task's type parameter.</returns>
		/// <exception cref="T:System.AggregateException">The task was canceled. The <see cref="P:System.AggregateException.InnerExceptions" /> collection contains a <see cref="T:System.Threading.Tasks.TaskCanceledException" /> object.  
		///  -or-  
		///  An exception was thrown during the execution of the task. The <see cref="P:System.AggregateException.InnerExceptions" /> collection contains information about the exception or exceptions.</exception>
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003EE")]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x20920", Offset = "0x1FD20")]
		public TResult Result
		{
			[Token(Token = "0x6001D28")]
			[Address(RVA = "0xB4C3B0", Offset = "0xB4B7B0", VA = "0x10B4C3B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003EF")]
		internal TResult ResultOnSuccess
		{
			[Token(Token = "0x6001D29")]
			[Address(RVA = "0xB4C390", Offset = "0xB4B790", VA = "0x10B4C390")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D2A")]
		[Address(RVA = "0xB4A210", Offset = "0xB49610", VA = "0x10B4A210")]
		internal TResult GetResultCore(bool waitCompletionNotification)
		{
			return null;
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x00012EB8 File Offset: 0x000110B8
		[Token(Token = "0x6001D2B")]
		[Address(RVA = "0x954080", Offset = "0x953480", VA = "0x10954080")]
		internal bool TrySetException(object exceptionObject)
		{
			return default(bool);
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x00012ED0 File Offset: 0x000110D0
		[Token(Token = "0x6001D2C")]
		[Address(RVA = "0x954050", Offset = "0x953450", VA = "0x10954050")]
		internal bool TrySetCanceled(CancellationToken tokenToRecord)
		{
			return default(bool);
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00012EE8 File Offset: 0x000110E8
		[Token(Token = "0x6001D2D")]
		[Address(RVA = "0x954000", Offset = "0x953400", VA = "0x10954000")]
		internal bool TrySetCanceled(CancellationToken tokenToRecord, object cancellationException)
		{
			return default(bool);
		}

		/// <summary>Provides access to factory methods for creating and configuring <see cref="T:System.Threading.Tasks.Task`1" /> instances.</summary>
		/// <returns>A factory object that can create a variety of <see cref="T:System.Threading.Tasks.Task`1" /> objects.</returns>
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003F0")]
		public new static TaskFactory<TResult> Factory
		{
			[Token(Token = "0x6001D2E")]
			[Address(RVA = "0x9558D0", Offset = "0x954CD0", VA = "0x109558D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D2F")]
		[Address(RVA = "0xB4A290", Offset = "0xB49690", VA = "0x10B4A290", Slot = "19")]
		internal override void InnerInvoke()
		{
		}

		/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
		/// <returns>An awaiter instance.</returns>
		// Token: 0x06001D30 RID: 7472 RVA: 0x00012F00 File Offset: 0x00011100
		[Token(Token = "0x6001D30")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public new TaskAwaiter<TResult> GetAwaiter()
		{
			return default(TaskAwaiter<TResult>);
		}

		/// <summary>Configures an awaiter used to await this <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
		/// <param name="continueOnCapturedContext">true to attempt to marshal the continuation back to the original context captured; otherwise, false.</param>
		/// <returns>An object used to await this task.</returns>
		// Token: 0x06001D31 RID: 7473 RVA: 0x00012F18 File Offset: 0x00011118
		[Token(Token = "0x6001D31")]
		[Address(RVA = "0x952F60", Offset = "0x952360", VA = "0x10952F60")]
		public new ConfiguredTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext)
		{
			return default(ConfiguredTaskAwaitable<TResult>);
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001D32")]
		[Address(RVA = "0x9542C0", Offset = "0x9536C0", VA = "0x109542C0")]
		static Task()
		{
		}

		// Token: 0x04001060 RID: 4192
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001060")]
		internal TResult m_result;

		// Token: 0x04001061 RID: 4193
		[Token(Token = "0x4001061")]
		private static readonly TaskFactory<TResult> s_Factory;

		// Token: 0x04001062 RID: 4194
		[Token(Token = "0x4001062")]
		internal static readonly Func<Task<Task>, Task<TResult>> TaskWhenAnyCast;

		// Token: 0x0200034E RID: 846
		[Token(Token = "0x200034E")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001D33 RID: 7475 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001D33")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c()
			{
			}

			// Token: 0x06001D34 RID: 7476 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D34")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c()
			{
			}

			// Token: 0x06001D35 RID: 7477 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001D35")]
			[Address(RVA = "0xB4C6E0", Offset = "0xB4BAE0", VA = "0x10B4C6E0")]
			internal Task<TResult> <.cctor>b__64_0(Task<Task> completed)
			{
				return null;
			}

			// Token: 0x04001063 RID: 4195
			[Token(Token = "0x4001063")]
			public static readonly Task<TResult>.<>c <>9;
		}
	}
}

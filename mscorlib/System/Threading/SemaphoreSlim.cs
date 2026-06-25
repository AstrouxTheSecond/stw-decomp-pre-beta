using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a lightweight alternative to <see cref="T:System.Threading.Semaphore" /> that limits the number of threads that can access a resource or pool of resources concurrently.</summary>
	// Token: 0x020002FE RID: 766
	[Token(Token = "0x20002FE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x19DA0", Offset = "0x191A0")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x19DA0", Offset = "0x191A0")]
	public class SemaphoreSlim : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SemaphoreSlim" /> class, specifying the initial and maximum number of requests that can be granted concurrently.</summary>
		/// <param name="initialCount">The initial number of requests for the semaphore that can be granted concurrently.</param>
		/// <param name="maxCount">The maximum number of requests for the semaphore that can be granted concurrently.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="initialCount" /> is less than 0, or <paramref name="initialCount" /> is greater than <paramref name="maxCount" />, or <paramref name="maxCount" /> is equal to or less than 0.</exception>
		// Token: 0x06001B73 RID: 7027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B73")]
		[Address(RVA = "0x88B480", Offset = "0x88A880", VA = "0x1088B480")]
		public SemaphoreSlim(int initialCount, int maxCount)
		{
		}

		/// <summary>Blocks the current thread until it can enter the <see cref="T:System.Threading.SemaphoreSlim" />.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		// Token: 0x06001B74 RID: 7028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B74")]
		[Address(RVA = "0x88B3E0", Offset = "0x88A7E0", VA = "0x1088B3E0")]
		public void Wait()
		{
		}

		/// <summary>Blocks the current thread until it can enter the <see cref="T:System.Threading.SemaphoreSlim" />, using a 32-bit signed integer that specifies the timeout, while observing a <see cref="T:System.Threading.CancellationToken" />.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, <see cref="F:System.Threading.Timeout.Infinite" />(-1) to wait indefinitely, or zero to test the state of the wait handle and return immediately.</param>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> to observe.</param>
		/// <returns>
		///   <see langword="true" /> if the current thread successfully entered the <see cref="T:System.Threading.SemaphoreSlim" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.OperationCanceledException">
		///   <paramref name="cancellationToken" /> was canceled.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite timeout -or- timeout is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.SemaphoreSlim" /> instance has been disposed, or the <see cref="T:System.Threading.CancellationTokenSource" /> that created <paramref name="cancellationToken" /> has been disposed.</exception>
		// Token: 0x06001B75 RID: 7029 RVA: 0x00012420 File Offset: 0x00010620
		[Token(Token = "0x6001B75")]
		[Address(RVA = "0x88AEB0", Offset = "0x88A2B0", VA = "0x1088AEB0")]
		public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return default(bool);
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00012438 File Offset: 0x00010638
		[Token(Token = "0x6001B76")]
		[Address(RVA = "0x88AE30", Offset = "0x88A230", VA = "0x1088AE30")]
		private bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken)
		{
			return default(bool);
		}

		/// <summary>Asynchronously waits to enter the <see cref="T:System.Threading.SemaphoreSlim" />.</summary>
		/// <returns>A task that will complete when the semaphore has been entered.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.SemaphoreSlim" /> has been disposed.</exception>
		// Token: 0x06001B77 RID: 7031 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B77")]
		[Address(RVA = "0x88AD30", Offset = "0x88A130", VA = "0x1088AD30")]
		public Task WaitAsync()
		{
			return null;
		}

		/// <summary>Asynchronously waits to enter the <see cref="T:System.Threading.SemaphoreSlim" />, using a 32-bit signed integer to measure the time interval, while observing a <see cref="T:System.Threading.CancellationToken" />.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, <see cref="F:System.Threading.Timeout.Infinite" /> (-1) to wait indefinitely, or zero to test the state of the wait handle and return immediately.</param>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> to observe.</param>
		/// <returns>A task that will complete with a result of <see langword="true" /> if the current thread successfully entered the <see cref="T:System.Threading.SemaphoreSlim" />, otherwise with a result of <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a number other than -1, which represents an infinite timeout -or- timeout is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		/// <exception cref="T:System.OperationCanceledException">
		///   <paramref name="cancellationToken" /> was canceled.</exception>
		// Token: 0x06001B78 RID: 7032 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B78")]
		[Address(RVA = "0x88A8F0", Offset = "0x889CF0", VA = "0x1088A8F0")]
		public Task<bool> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B79")]
		[Address(RVA = "0x88A380", Offset = "0x889780", VA = "0x1088A380")]
		private SemaphoreSlim.TaskNode CreateAndAddAsyncWaiter()
		{
			return null;
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00012450 File Offset: 0x00010650
		[Token(Token = "0x6001B7A")]
		[Address(RVA = "0x88A870", Offset = "0x889C70", VA = "0x1088A870")]
		private bool RemoveAsyncWaiter(SemaphoreSlim.TaskNode task)
		{
			return default(bool);
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B7B")]
		[Address(RVA = "0x88AD50", Offset = "0x88A150", VA = "0x1088AD50")]
		private Task<bool> WaitUntilCountOrTimeoutAsync(SemaphoreSlim.TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Releases the <see cref="T:System.Threading.SemaphoreSlim" /> object once.</summary>
		/// <returns>The previous count of the <see cref="T:System.Threading.SemaphoreSlim" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		/// <exception cref="T:System.Threading.SemaphoreFullException">The <see cref="T:System.Threading.SemaphoreSlim" /> has already reached its maximum size.</exception>
		// Token: 0x06001B7C RID: 7036 RVA: 0x00012468 File Offset: 0x00010668
		[Token(Token = "0x6001B7C")]
		[Address(RVA = "0x88A540", Offset = "0x889940", VA = "0x1088A540")]
		public int Release()
		{
			return 0;
		}

		/// <summary>Releases the <see cref="T:System.Threading.SemaphoreSlim" /> object a specified number of times.</summary>
		/// <param name="releaseCount">The number of times to exit the semaphore.</param>
		/// <returns>The previous count of the <see cref="T:System.Threading.SemaphoreSlim" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="releaseCount" /> is less than 1.</exception>
		/// <exception cref="T:System.Threading.SemaphoreFullException">The <see cref="T:System.Threading.SemaphoreSlim" /> has already reached its maximum size.</exception>
		// Token: 0x06001B7D RID: 7037 RVA: 0x00012480 File Offset: 0x00010680
		[Token(Token = "0x6001B7D")]
		[Address(RVA = "0x88A560", Offset = "0x889960", VA = "0x1088A560")]
		public int Release(int releaseCount)
		{
			return 0;
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B7E")]
		[Address(RVA = "0x88A520", Offset = "0x889920", VA = "0x1088A520")]
		private static void QueueWaiterTask(SemaphoreSlim.TaskNode waiterTask)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.SemaphoreSlim" /> class.</summary>
		// Token: 0x06001B7F RID: 7039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B7F")]
		[Address(RVA = "0x88A4B0", Offset = "0x8898B0", VA = "0x1088A4B0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Threading.SemaphoreSlim" />, and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001B80 RID: 7040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B80")]
		[Address(RVA = "0x88A440", Offset = "0x889840", VA = "0x1088A440", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B81")]
		[Address(RVA = "0x88A180", Offset = "0x889580", VA = "0x1088A180")]
		private static void CancellationTokenCanceledEventHandler(object obj)
		{
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B82")]
		[Address(RVA = "0x88A2F0", Offset = "0x8896F0", VA = "0x1088A2F0")]
		private void CheckDispose()
		{
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B83")]
		[Address(RVA = "0x692DC0", Offset = "0x6921C0", VA = "0x10692DC0")]
		private static string GetResourceString(string str)
		{
			return null;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001B84")]
		[Address(RVA = "0x88B400", Offset = "0x88A800", VA = "0x1088B400")]
		static SemaphoreSlim()
		{
		}

		// Token: 0x04000F67 RID: 3943
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F67")]
		private int m_currentCount;

		// Token: 0x04000F68 RID: 3944
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F68")]
		private readonly int m_maxCount;

		// Token: 0x04000F69 RID: 3945
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F69")]
		private int m_waitCount;

		// Token: 0x04000F6A RID: 3946
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000F6A")]
		private object m_lockObj;

		// Token: 0x04000F6B RID: 3947
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F6B")]
		private ManualResetEvent m_waitHandle;

		// Token: 0x04000F6C RID: 3948
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000F6C")]
		private SemaphoreSlim.TaskNode m_asyncHead;

		// Token: 0x04000F6D RID: 3949
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000F6D")]
		private SemaphoreSlim.TaskNode m_asyncTail;

		// Token: 0x04000F6E RID: 3950
		[Token(Token = "0x4000F6E")]
		private static readonly Task<bool> s_trueTask;

		// Token: 0x04000F6F RID: 3951
		[Token(Token = "0x4000F6F")]
		private const int NO_MAXIMUM = 2147483647;

		// Token: 0x04000F70 RID: 3952
		[Token(Token = "0x4000F70")]
		private static Action<object> s_cancellationTokenCanceledEventHandler;

		// Token: 0x020002FF RID: 767
		[Token(Token = "0x20002FF")]
		private sealed class TaskNode : Task<bool>, IThreadPoolWorkItem
		{
			// Token: 0x06001B85 RID: 7045 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001B85")]
			[Address(RVA = "0x88E310", Offset = "0x88D710", VA = "0x1088E310")]
			internal TaskNode()
			{
			}

			// Token: 0x06001B86 RID: 7046 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001B86")]
			[Address(RVA = "0x88E2D0", Offset = "0x88D6D0", VA = "0x1088E2D0", Slot = "4")]
			void IThreadPoolWorkItem.ExecuteWorkItem()
			{
			}

			// Token: 0x06001B87 RID: 7047 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001B87")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
			{
			}

			// Token: 0x04000F71 RID: 3953
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000F71")]
			internal SemaphoreSlim.TaskNode Prev;

			// Token: 0x04000F72 RID: 3954
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000F72")]
			internal SemaphoreSlim.TaskNode Next;
		}

		// Token: 0x02000300 RID: 768
		[Token(Token = "0x2000300")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <WaitUntilCountOrTimeoutAsync>d__31 : IAsyncStateMachine
		{
			// Token: 0x06001B88 RID: 7048 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001B88")]
			[Address(RVA = "0x896C00", Offset = "0x896000", VA = "0x10896C00", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001B89 RID: 7049 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001B89")]
			[Address(RVA = "0x8972F0", Offset = "0x8966F0", VA = "0x108972F0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000F73 RID: 3955
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000F73")]
			public int <>1__state;

			// Token: 0x04000F74 RID: 3956
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000F74")]
			public AsyncTaskMethodBuilder<bool> <>t__builder;

			// Token: 0x04000F75 RID: 3957
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000F75")]
			public CancellationToken cancellationToken;

			// Token: 0x04000F76 RID: 3958
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000F76")]
			public SemaphoreSlim.TaskNode asyncWaiter;

			// Token: 0x04000F77 RID: 3959
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000F77")]
			public int millisecondsTimeout;

			// Token: 0x04000F78 RID: 3960
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000F78")]
			private CancellationTokenSource <cts>5__1;

			// Token: 0x04000F79 RID: 3961
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000F79")]
			public SemaphoreSlim <>4__this;

			// Token: 0x04000F7A RID: 3962
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000F7A")]
			private object <>7__wrap1;

			// Token: 0x04000F7B RID: 3963
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000F7B")]
			private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter <>u__1;

			// Token: 0x04000F7C RID: 3964
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000F7C")]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter <>u__2;
		}
	}
}

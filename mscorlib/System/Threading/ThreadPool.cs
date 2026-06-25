using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides a pool of threads that can be used to execute tasks, post work items, process asynchronous I/O, wait on behalf of other threads, and process timers.</summary>
	// Token: 0x02000331 RID: 817
	[Token(Token = "0x2000331")]
	public static class ThreadPool
	{
		// Token: 0x06001C90 RID: 7312 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C90")]
		[Address(RVA = "0x9D70C0", Offset = "0x9D64C0", VA = "0x109D70C0")]
		private static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack)
		{
			return null;
		}

		/// <summary>Registers a delegate to wait for a <see cref="T:System.Threading.WaitHandle" />, specifying a <see cref="T:System.TimeSpan" /> value for the time-out.</summary>
		/// <param name="waitObject">The <see cref="T:System.Threading.WaitHandle" /> to register. Use a <see cref="T:System.Threading.WaitHandle" /> other than <see cref="T:System.Threading.Mutex" />.</param>
		/// <param name="callBack">The <see cref="T:System.Threading.WaitOrTimerCallback" /> delegate to call when the <paramref name="waitObject" /> parameter is signaled.</param>
		/// <param name="state">The object passed to the delegate.</param>
		/// <param name="timeout">The time-out represented by a <see cref="T:System.TimeSpan" />. If <paramref name="timeout" /> is 0 (zero), the function tests the object's state and returns immediately. If <paramref name="timeout" /> is -1, the function's time-out interval never elapses.</param>
		/// <param name="executeOnlyOnce">
		///   <see langword="true" /> to indicate that the thread will no longer wait on the <paramref name="waitObject" /> parameter after the delegate has been called; <see langword="false" /> to indicate that the timer is reset every time the wait operation completes until the wait is unregistered.</param>
		/// <returns>The <see cref="T:System.Threading.RegisteredWaitHandle" /> that encapsulates the native handle.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="timeout" /> parameter is less than -1.</exception>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="timeout" /> parameter is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06001C91 RID: 7313 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C91")]
		[Address(RVA = "0x9D7210", Offset = "0x9D6610", VA = "0x109D7210")]
		public static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, TimeSpan timeout, bool executeOnlyOnce)
		{
			return null;
		}

		/// <summary>Queues a method for execution, and specifies an object containing data to be used by the method. The method executes when a thread pool thread becomes available.</summary>
		/// <param name="callBack">A <see cref="T:System.Threading.WaitCallback" /> representing the method to execute.</param>
		/// <param name="state">An object containing data to be used by the method.</param>
		/// <returns>
		///   <see langword="true" /> if the method is successfully queued; <see cref="T:System.NotSupportedException" /> is thrown if the work item could not be queued.</returns>
		/// <exception cref="T:System.NotSupportedException">The common language runtime (CLR) is hosted, and the host does not support this action.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="callBack" /> is <see langword="null" />.</exception>
		// Token: 0x06001C92 RID: 7314 RVA: 0x000129C0 File Offset: 0x00010BC0
		[Token(Token = "0x6001C92")]
		[Address(RVA = "0x9D7090", Offset = "0x9D6490", VA = "0x109D7090")]
		public static bool QueueUserWorkItem(WaitCallback callBack, object state)
		{
			return default(bool);
		}

		/// <summary>Queues a method for execution. The method executes when a thread pool thread becomes available.</summary>
		/// <param name="callBack">A <see cref="T:System.Threading.WaitCallback" /> that represents the method to be executed.</param>
		/// <returns>
		///   <see langword="true" /> if the method is successfully queued; <see cref="T:System.NotSupportedException" /> is thrown if the work item could not be queued.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="callBack" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The common language runtime (CLR) is hosted, and the host does not support this action.</exception>
		// Token: 0x06001C93 RID: 7315 RVA: 0x000129D8 File Offset: 0x00010BD8
		[Token(Token = "0x6001C93")]
		[Address(RVA = "0x9D7060", Offset = "0x9D6460", VA = "0x109D7060")]
		public static bool QueueUserWorkItem(WaitCallback callBack)
		{
			return default(bool);
		}

		/// <summary>Queues the specified delegate to the thread pool, but does not propagate the calling stack to the worker thread.</summary>
		/// <param name="callBack">A <see cref="T:System.Threading.WaitCallback" /> that represents the delegate to invoke when a thread in the thread pool picks up the work item.</param>
		/// <param name="state">The object that is passed to the delegate when serviced from the thread pool.</param>
		/// <returns>
		///   <see langword="true" /> if the method succeeds; <see cref="T:System.OutOfMemoryException" /> is thrown if the work item could not be queued.</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.ApplicationException">An out-of-memory condition was encountered.</exception>
		/// <exception cref="T:System.OutOfMemoryException">The work item could not be queued.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="callBack" /> is <see langword="null" />.</exception>
		// Token: 0x06001C94 RID: 7316 RVA: 0x000129F0 File Offset: 0x00010BF0
		[Token(Token = "0x6001C94")]
		[Address(RVA = "0x9D75C0", Offset = "0x9D69C0", VA = "0x109D75C0")]
		public static bool UnsafeQueueUserWorkItem(WaitCallback callBack, object state)
		{
			return default(bool);
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x00012A08 File Offset: 0x00010C08
		[Token(Token = "0x6001C95")]
		[Address(RVA = "0x9D6F80", Offset = "0x9D6380", VA = "0x109D6F80")]
		private static bool QueueUserWorkItemHelper(WaitCallback callBack, object state, ref StackCrawlMark stackMark, bool compressStack)
		{
			return default(bool);
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C96")]
		[Address(RVA = "0x9D7530", Offset = "0x9D6930", VA = "0x109D7530")]
		internal static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal)
		{
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00012A20 File Offset: 0x00010C20
		[Token(Token = "0x6001C97")]
		[Address(RVA = "0x9D7450", Offset = "0x9D6850", VA = "0x109D7450")]
		internal static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem)
		{
			return default(bool);
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x00012A38 File Offset: 0x00010C38
		[Token(Token = "0x6001C98")]
		[Address(RVA = "0x9D7440", Offset = "0x9D6840", VA = "0x109D7440")]
		internal static bool RequestWorkerThread()
		{
			return default(bool);
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C99")]
		[Address(RVA = "0x9D6EB0", Offset = "0x9D62B0", VA = "0x109D6EB0")]
		private static void EnsureVMInitialized()
		{
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00012A50 File Offset: 0x00010C50
		[Token(Token = "0x6001C9A")]
		[Address(RVA = "0x9D6F60", Offset = "0x9D6360", VA = "0x109D6F60")]
		internal static bool NotifyWorkItemComplete()
		{
			return default(bool);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C9B")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		internal static void ReportThreadStatus(bool isWorking)
		{
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C9C")]
		[Address(RVA = "0x9D5B60", Offset = "0x9D4F60", VA = "0x109D5B60")]
		internal static void NotifyWorkItemProgress()
		{
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C9D")]
		[Address(RVA = "0x9D6F70", Offset = "0x9D6370", VA = "0x109D6F70")]
		internal static void NotifyWorkItemProgressNative()
		{
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00012A68 File Offset: 0x00010C68
		[Token(Token = "0x6001C9E")]
		[Address(RVA = "0x997C50", Offset = "0x997050", VA = "0x10997C50")]
		internal static bool IsThreadPoolHosted()
		{
			return default(bool);
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C9F")]
		[Address(RVA = "0x9D6F50", Offset = "0x9D6350", VA = "0x109D6F50")]
		private static void InitializeVMTp(ref bool enableWorkerTracking)
		{
		}
	}
}

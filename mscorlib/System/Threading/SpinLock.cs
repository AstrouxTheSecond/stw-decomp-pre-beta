using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides a mutual exclusion lock primitive where a thread trying to acquire the lock waits in a loop repeatedly checking until the lock becomes available.</summary>
	// Token: 0x02000301 RID: 769
	[Token(Token = "0x2000301")]
	[DebuggerTypeProxy(typeof(SpinLock.SystemThreading_SpinLockDebugView))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x1B1D0", Offset = "0x1A5D0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x1B1D0", Offset = "0x1A5D0")]
	public struct SpinLock
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SpinLock" /> structure with the option to track thread IDs to improve debugging.</summary>
		/// <param name="enableThreadOwnerTracking">Whether to capture and use thread IDs for debugging purposes.</param>
		// Token: 0x06001B8A RID: 7050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B8A")]
		[Address(RVA = "0x88BEA0", Offset = "0x88B2A0", VA = "0x1088BEA0")]
		public SpinLock(bool enableThreadOwnerTracking)
		{
		}

		/// <summary>Acquires the lock in a reliable manner, such that even if an exception occurs within the method call, <paramref name="lockTaken" /> can be examined reliably to determine whether the lock was acquired.</summary>
		/// <param name="lockTaken">True if the lock is acquired; otherwise, false. <paramref name="lockTaken" /> must be initialized to false prior to calling this method.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="lockTaken" /> argument must be initialized to false prior to calling Enter.</exception>
		/// <exception cref="T:System.Threading.LockRecursionException">Thread ownership tracking is enabled, and the current thread has already acquired this lock.</exception>
		// Token: 0x06001B8B RID: 7051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B8B")]
		[Address(RVA = "0x88BC60", Offset = "0x88B060", VA = "0x1088BC60")]
		public void Enter(ref bool lockTaken)
		{
		}

		/// <summary>Attempts to acquire the lock in a reliable manner, such that even if an exception occurs within the method call, <paramref name="lockTaken" /> can be examined reliably to determine whether the lock was acquired.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="F:System.Threading.Timeout.Infinite" /> (-1) to wait indefinitely.</param>
		/// <param name="lockTaken">True if the lock is acquired; otherwise, false. <paramref name="lockTaken" /> must be initialized to false prior to calling this method.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite time-out.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="lockTaken" /> argument must be initialized to false prior to calling TryEnter.</exception>
		/// <exception cref="T:System.Threading.LockRecursionException">Thread ownership tracking is enabled, and the current thread has already acquired this lock.</exception>
		// Token: 0x06001B8C RID: 7052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B8C")]
		[Address(RVA = "0x88BE00", Offset = "0x88B200", VA = "0x1088BE00")]
		public void TryEnter(int millisecondsTimeout, ref bool lockTaken)
		{
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B8D")]
		[Address(RVA = "0x88B7D0", Offset = "0x88ABD0", VA = "0x1088B7D0")]
		private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken)
		{
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B8E")]
		[Address(RVA = "0x88BB70", Offset = "0x88AF70", VA = "0x1088BB70")]
		private void DecrementWaiters()
		{
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B8F")]
		[Address(RVA = "0x88B6B0", Offset = "0x88AAB0", VA = "0x1088B6B0")]
		private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken)
		{
		}

		/// <summary>Releases the lock.</summary>
		/// <param name="useMemoryBarrier">A Boolean value that indicates whether a memory fence should be issued in order to immediately publish the exit operation to other threads.</param>
		/// <exception cref="T:System.Threading.SynchronizationLockException">Thread ownership tracking is enabled, and the current thread is not the owner of this lock.</exception>
		// Token: 0x06001B90 RID: 7056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B90")]
		[Address(RVA = "0x88BDA0", Offset = "0x88B1A0", VA = "0x1088BDA0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void Exit(bool useMemoryBarrier)
		{
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B91")]
		[Address(RVA = "0x88BCC0", Offset = "0x88B0C0", VA = "0x1088BCC0")]
		private void ExitSlowPath(bool useMemoryBarrier)
		{
		}

		/// <summary>Gets whether the lock is held by the current thread.</summary>
		/// <returns>true if the lock is held by the current thread; otherwise false.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thread ownership tracking is disabled.</exception>
		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x00012498 File Offset: 0x00010698
		[Token(Token = "0x170003C0")]
		public bool IsHeldByCurrentThread
		{
			[Token(Token = "0x6001B92")]
			[Address(RVA = "0x88BED0", Offset = "0x88B2D0", VA = "0x1088BED0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets whether thread ownership tracking is enabled for this instance.</summary>
		/// <returns>true if thread ownership tracking is enabled for this instance; otherwise false.</returns>
		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x000124B0 File Offset: 0x000106B0
		[Token(Token = "0x170003C1")]
		public bool IsThreadOwnerTrackingEnabled
		{
			[Token(Token = "0x6001B93")]
			[Address(RVA = "0x88BF70", Offset = "0x88B370", VA = "0x1088BF70")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001B94")]
		[Address(RVA = "0x88BE70", Offset = "0x88B270", VA = "0x1088BE70")]
		static SpinLock()
		{
		}

		// Token: 0x04000F7D RID: 3965
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F7D")]
		private int m_owner;

		// Token: 0x04000F7E RID: 3966
		[Token(Token = "0x4000F7E")]
		private static int MAXIMUM_WAITERS;

		// Token: 0x02000302 RID: 770
		[Token(Token = "0x2000302")]
		internal class SystemThreading_SpinLockDebugView
		{
		}
	}
}

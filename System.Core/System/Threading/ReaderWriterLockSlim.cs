using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a lock that is used to manage access to a resource, allowing multiple threads for reading or exclusive access for writing.</summary>
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	public class ReaderWriterLockSlim : IDisposable
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xFE1410", Offset = "0xFE0810", VA = "0x10FE1410")]
		private void InitializeThreadCounts()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ReaderWriterLockSlim" /> class with default property values.</summary>
		// Token: 0x06000048 RID: 72 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xFE2020", Offset = "0xFE1420", VA = "0x10FE2020")]
		public ReaderWriterLockSlim()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ReaderWriterLockSlim" /> class, specifying the lock recursion policy.</summary>
		/// <param name="recursionPolicy">One of the enumeration values that specifies the lock recursion policy.</param>
		// Token: 0x06000049 RID: 73 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xFE2080", Offset = "0xFE1480", VA = "0x10FE2080")]
		public ReaderWriterLockSlim(LockRecursionPolicy recursionPolicy)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xFE1430", Offset = "0xFE0830", VA = "0x10FE1430")]
		private static bool IsRWEntryEmpty(ReaderWriterCount rwc)
		{
			return default(bool);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x600004B")]
		[Address(RVA = "0xFE1470", Offset = "0xFE0870", VA = "0x10FE1470")]
		private bool IsRwHashEntryChanged(ReaderWriterCount lrwc)
		{
			return default(bool);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004C")]
		[Address(RVA = "0xFE1250", Offset = "0xFE0650", VA = "0x10FE1250")]
		private ReaderWriterCount GetThreadRWCount(bool dontAllocate)
		{
			return null;
		}

		/// <summary>Tries to enter the lock in write mode.</summary>
		/// <exception cref="T:System.Threading.LockRecursionException">The <see cref="P:System.Threading.ReaderWriterLockSlim.RecursionPolicy" /> property is <see cref="F:System.Threading.LockRecursionPolicy.NoRecursion" /> and the current thread has already entered the lock in any mode. -or-The current thread has entered read mode, so trying to enter the lock in write mode would create the possibility of a deadlock. -or-The recursion number would exceed the capacity of the counter. The limit is so large that applications should never encounter it.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.ReaderWriterLockSlim" /> object has been disposed. </exception>
		// Token: 0x0600004D RID: 77 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xFE0D30", Offset = "0xFE0130", VA = "0x10FE0D30")]
		public void EnterWriteLock()
		{
		}

		/// <summary>Tries to enter the lock in write mode, with an optional time-out.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or -1 (<see cref="F:System.Threading.Timeout.Infinite" />) to wait indefinitely.</param>
		/// <returns>
		///     <see langword="true" /> if the calling thread entered write mode, otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Threading.LockRecursionException">The <see cref="P:System.Threading.ReaderWriterLockSlim.RecursionPolicy" /> property is <see cref="F:System.Threading.LockRecursionPolicy.NoRecursion" /> and the current thread has already entered the lock. -or-The current thread initially entered the lock in read mode, and therefore trying to enter write mode would create the possibility of a deadlock. -or-The recursion number would exceed the capacity of the counter. The limit is so large that applications should never encounter it.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of <paramref name="millisecondsTimeout" /> is negative, but it is not equal to <see cref="F:System.Threading.Timeout.Infinite" /> (-1), which is the only negative value allowed. </exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.ReaderWriterLockSlim" /> object has been disposed. </exception>
		// Token: 0x0600004E RID: 78 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xFE1E10", Offset = "0xFE1210", VA = "0x10FE1E10")]
		public bool TryEnterWriteLock(int millisecondsTimeout)
		{
			return default(bool);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xFE1E50", Offset = "0xFE1250", VA = "0x10FE1E50")]
		private bool TryEnterWriteLock(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			return default(bool);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000050")]
		[Address(RVA = "0xFE1A30", Offset = "0xFE0E30", VA = "0x10FE1A30")]
		private bool TryEnterWriteLockCore(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			return default(bool);
		}

		/// <summary>Tries to enter the lock in upgradeable mode.</summary>
		/// <exception cref="T:System.Threading.LockRecursionException">The <see cref="P:System.Threading.ReaderWriterLockSlim.RecursionPolicy" /> property is <see cref="F:System.Threading.LockRecursionPolicy.NoRecursion" /> and the current thread has already entered the lock in any mode. -or-The current thread has entered read mode, so trying to enter upgradeable mode would create the possibility of a deadlock. -or-The recursion number would exceed the capacity of the counter. The limit is so large that applications should never encounter it.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.ReaderWriterLockSlim" /> object has been disposed. </exception>
		// Token: 0x06000051 RID: 81 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xFE0CF0", Offset = "0xFE00F0", VA = "0x10FE0CF0")]
		public void EnterUpgradeableReadLock()
		{
		}

		/// <summary>Tries to enter the lock in upgradeable mode, with an optional time-out.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or -1 (<see cref="F:System.Threading.Timeout.Infinite" />) to wait indefinitely.</param>
		/// <returns>
		///     <see langword="true" /> if the calling thread entered upgradeable mode, otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Threading.LockRecursionException">The <see cref="P:System.Threading.ReaderWriterLockSlim.RecursionPolicy" /> property is <see cref="F:System.Threading.LockRecursionPolicy.NoRecursion" /> and the current thread has already entered the lock. -or-The current thread initially entered the lock in read mode, and therefore trying to enter upgradeable mode would create the possibility of a deadlock. -or-The recursion number would exceed the capacity of the counter. The limit is so large that applications should never encounter it.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of <paramref name="millisecondsTimeout" /> is negative, but it is not equal to <see cref="F:System.Threading.Timeout.Infinite" /> (-1), which is the only negative value allowed. </exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.ReaderWriterLockSlim" /> object has been disposed. </exception>
		// Token: 0x06000052 RID: 82 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000052")]
		[Address(RVA = "0xFE19D0", Offset = "0xFE0DD0", VA = "0x10FE19D0")]
		public bool TryEnterUpgradeableReadLock(int millisecondsTimeout)
		{
			return default(bool);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000053")]
		[Address(RVA = "0xFE1A10", Offset = "0xFE0E10", VA = "0x10FE1A10")]
		private bool TryEnterUpgradeableReadLock(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			return default(bool);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000054")]
		[Address(RVA = "0xFE1610", Offset = "0xFE0A10", VA = "0x10FE1610")]
		private bool TryEnterUpgradeableReadLockCore(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			return default(bool);
		}

		/// <summary>Reduces the recursion count for write mode, and exits write mode if the resulting count is 0 (zero).</summary>
		/// <exception cref="T:System.Threading.SynchronizationLockException">The current thread has not entered the lock in write mode.</exception>
		// Token: 0x06000055 RID: 85 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xFE10F0", Offset = "0xFE04F0", VA = "0x10FE10F0")]
		public void ExitWriteLock()
		{
		}

		/// <summary>Reduces the recursion count for upgradeable mode, and exits upgradeable mode if the resulting count is 0 (zero).</summary>
		/// <exception cref="T:System.Threading.SynchronizationLockException">The current thread has not entered the lock in upgradeable mode.</exception>
		// Token: 0x06000056 RID: 86 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xFE0F50", Offset = "0xFE0350", VA = "0x10FE0F50")]
		public void ExitUpgradeableReadLock()
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000057")]
		[Address(RVA = "0xFE14C0", Offset = "0xFE08C0", VA = "0x10FE14C0")]
		private void LazyCreateEvent(ref EventWaitHandle waitEvent, bool makeAutoResetEvent)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xFE1E70", Offset = "0xFE1270", VA = "0x10FE1E70")]
		private bool WaitOnEvent(EventWaitHandle waitEvent, ref uint numWaiters, ReaderWriterLockSlim.TimeoutTracker timeout, bool isWriteWaiter)
		{
			return default(bool);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xFE0E90", Offset = "0xFE0290", VA = "0x10FE0E90")]
		private void ExitAndWakeUpAppropriateWaiters()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xFE0E00", Offset = "0xFE0200", VA = "0x10FE0E00")]
		private void ExitAndWakeUpAppropriateWaitersPreferringWriters()
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xFE0D70", Offset = "0xFE0170", VA = "0x10FE0D70")]
		private void ExitAndWakeUpAppropriateReadWaiters()
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xFE14A0", Offset = "0xFE08A0", VA = "0x10FE14A0")]
		private bool IsWriterAcquired()
		{
			return default(bool);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xFE1590", Offset = "0xFE0990", VA = "0x10FE1590")]
		private void SetWriterAcquired()
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xFE0990", Offset = "0xFDFD90", VA = "0x10FE0990")]
		private void ClearWriterAcquired()
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xFE15A0", Offset = "0xFE09A0", VA = "0x10FE15A0")]
		private void SetWritersWaiting()
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xFE09A0", Offset = "0xFDFDA0", VA = "0x10FE09A0")]
		private void ClearWritersWaiting()
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xFE1580", Offset = "0xFE0980", VA = "0x10FE1580")]
		private void SetUpgraderWaiting()
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xFE0980", Offset = "0xFDFD80", VA = "0x10FE0980")]
		private void ClearUpgraderWaiting()
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xFE1240", Offset = "0xFE0640", VA = "0x10FE1240")]
		private uint GetNumReaders()
		{
			return 0U;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000064")]
		[Address(RVA = "0xFE0CC0", Offset = "0xFE00C0", VA = "0x10FE0CC0")]
		private void EnterMyLock()
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000065")]
		[Address(RVA = "0xFE0C40", Offset = "0xFE0040", VA = "0x10FE0C40")]
		private void EnterMyLockSpin()
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xFE0F30", Offset = "0xFE0330", VA = "0x10FE0F30")]
		private void ExitMyLock()
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xFE15B0", Offset = "0xFE09B0", VA = "0x10FE15B0")]
		private static void SpinWait(int SpinCount)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.ReaderWriterLockSlim" /> class.</summary>
		/// <exception cref="T:System.Threading.SynchronizationLockException">
		///         <see cref="P:System.Threading.ReaderWriterLockSlim.WaitingReadCount" /> is greater than zero. -or-
		///         <see cref="P:System.Threading.ReaderWriterLockSlim.WaitingUpgradeCount" /> is greater than zero. -or-
		///         <see cref="P:System.Threading.ReaderWriterLockSlim.WaitingWriteCount" /> is greater than zero. </exception>
		// Token: 0x06000068 RID: 104 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000068")]
		[Address(RVA = "0xFE09B0", Offset = "0xFDFDB0", VA = "0x10FE09B0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xFE09D0", Offset = "0xFDFDD0", VA = "0x10FE09D0")]
		private void Dispose(bool disposing)
		{
		}

		/// <summary>Gets a value that indicates whether the current thread has entered the lock in read mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the current thread has entered read mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x17000001")]
		public bool IsReadLockHeld
		{
			[Token(Token = "0x600006A")]
			[Address(RVA = "0xFE20F0", Offset = "0xFE14F0", VA = "0x10FE20F0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the current thread has entered the lock in upgradeable mode. </summary>
		/// <returns>
		///     <see langword="true" /> if the current thread has entered upgradeable mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x17000002")]
		public bool IsUpgradeableReadLockHeld
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0xFE2150", Offset = "0xFE1550", VA = "0x10FE2150")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the current thread has entered the lock in write mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the current thread has entered write mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x17000003")]
		public bool IsWriteLockHeld
		{
			[Token(Token = "0x600006C")]
			[Address(RVA = "0xFE21E0", Offset = "0xFE15E0", VA = "0x10FE21E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the number of times the current thread has entered the lock in read mode, as an indication of recursion.</summary>
		/// <returns>0 (zero) if the current thread has not entered read mode, 1 if the thread has entered read mode but has not entered it recursively, or n if the thread has entered the lock recursively n - 1 times.</returns>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x17000004")]
		public int RecursiveReadCount
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0xFE2270", Offset = "0xFE1670", VA = "0x10FE2270")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the number of times the current thread has entered the lock in upgradeable mode, as an indication of recursion.</summary>
		/// <returns>0 if the current thread has not entered upgradeable mode, 1 if the thread has entered upgradeable mode but has not entered it recursively, or n if the thread has entered upgradeable mode recursively n - 1 times.</returns>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x17000005")]
		public int RecursiveUpgradeCount
		{
			[Token(Token = "0x600006E")]
			[Address(RVA = "0xFE22D0", Offset = "0xFE16D0", VA = "0x10FE22D0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the number of times the current thread has entered the lock in write mode, as an indication of recursion.</summary>
		/// <returns>0 if the current thread has not entered write mode, 1 if the thread has entered write mode but has not entered it recursively, or n if the thread has entered write mode recursively n - 1 times.</returns>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x17000006")]
		public int RecursiveWriteCount
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0xFE2370", Offset = "0xFE1770", VA = "0x10FE2370")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the total number of threads that are waiting to enter the lock in read mode.</summary>
		/// <returns>The total number of threads that are waiting to enter read mode.</returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x17000007")]
		public int WaitingReadCount
		{
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the total number of threads that are waiting to enter the lock in upgradeable mode.</summary>
		/// <returns>The total number of threads that are waiting to enter upgradeable mode.</returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x17000008")]
		public int WaitingUpgradeCount
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the total number of threads that are waiting to enter the lock in write mode.</summary>
		/// <returns>The total number of threads that are waiting to enter write mode.</returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x17000009")]
		public int WaitingWriteCount
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000009")]
		private bool fIsReentrant;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000A")]
		private int myLock;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000B")]
		private uint numWriteWaiters;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000C")]
		private uint numReadWaiters;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000D")]
		private uint numWriteUpgradeWaiters;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400000E")]
		private uint numUpgradeWaiters;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000F")]
		private bool fNoWaiters;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000010")]
		private int upgradeLockOwnerId;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000011")]
		private int writeLockOwnerId;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000012")]
		private EventWaitHandle writeEvent;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000013")]
		private EventWaitHandle readEvent;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000014")]
		private EventWaitHandle upgradeEvent;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000015")]
		private EventWaitHandle waitUpgradeEvent;

		// Token: 0x04000016 RID: 22
		[Token(Token = "0x4000016")]
		private static long s_nextLockID;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000017")]
		private long lockID;

		// Token: 0x04000018 RID: 24
		[Token(Token = "0x4000018")]
		[ThreadStatic]
		private static ReaderWriterCount t_rwc;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000019")]
		private bool fUpgradeThreadHoldingRead;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400001A")]
		private uint owners;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400001B")]
		private bool fDisposed;

		// Token: 0x02000016 RID: 22
		[Token(Token = "0x2000016")]
		private struct TimeoutTracker
		{
			// Token: 0x06000073 RID: 115 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000073")]
			[Address(RVA = "0xFE49A0", Offset = "0xFE3DA0", VA = "0x10FE49A0")]
			public TimeoutTracker(int millisecondsTimeout)
			{
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00002238 File Offset: 0x00000438
			[Token(Token = "0x1700000A")]
			public int RemainingMilliseconds
			{
				[Token(Token = "0x6000074")]
				[Address(RVA = "0xFE4A60", Offset = "0xFE3E60", VA = "0x10FE4A60")]
				get
				{
					return 0;
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000075 RID: 117 RVA: 0x00002250 File Offset: 0x00000450
			[Token(Token = "0x1700000B")]
			public bool IsExpired
			{
				[Token(Token = "0x6000075")]
				[Address(RVA = "0xFE4A20", Offset = "0xFE3E20", VA = "0x10FE4A20")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x0400001C RID: 28
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400001C")]
			private int m_total;

			// Token: 0x0400001D RID: 29
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400001D")]
			private int m_start;
		}
	}
}

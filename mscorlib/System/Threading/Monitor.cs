using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides a mechanism that synchronizes access to objects.</summary>
	// Token: 0x02000315 RID: 789
	[Token(Token = "0x2000315")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Monitor
	{
		/// <summary>Acquires an exclusive lock on the specified object.</summary>
		/// <param name="obj">The object on which to acquire the monitor lock.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001BE7 RID: 7143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE7")]
		[Address(RVA = "0x888290", Offset = "0x887690", VA = "0x10888290")]
		public static void Enter(object obj)
		{
		}

		/// <summary>Acquires an exclusive lock on the specified object, and atomically sets a value that indicates whether the lock was taken.</summary>
		/// <param name="obj">The object on which to wait.</param>
		/// <param name="lockTaken">The result of the attempt to acquire the lock, passed by reference. The input must be <see langword="false" />. The output is <see langword="true" /> if the lock is acquired; otherwise, the output is <see langword="false" />. The output is set even if an exception occurs during the attempt to acquire the lock.  
		///  Note   If no exception occurs, the output of this method is always <see langword="true" />.</param>
		/// <exception cref="T:System.ArgumentException">The input to <paramref name="lockTaken" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001BE8 RID: 7144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE8")]
		[Address(RVA = "0x8882A0", Offset = "0x8876A0", VA = "0x108882A0")]
		public static void Enter(object obj, ref bool lockTaken)
		{
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE9")]
		[Address(RVA = "0x8887A0", Offset = "0x887BA0", VA = "0x108887A0")]
		private static void ThrowLockTakenException()
		{
		}

		/// <summary>Releases an exclusive lock on the specified object.</summary>
		/// <param name="obj">The object on which to release the lock.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Threading.SynchronizationLockException">The current thread does not own the lock for the specified object.</exception>
		// Token: 0x06001BEA RID: 7146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BEA")]
		[Address(RVA = "0x888320", Offset = "0x887720", VA = "0x10888320")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void Exit(object obj)
		{
		}

		/// <summary>Attempts to acquire an exclusive lock on the specified object, and atomically sets a value that indicates whether the lock was taken.</summary>
		/// <param name="obj">The object on which to acquire the lock.</param>
		/// <param name="lockTaken">The result of the attempt to acquire the lock, passed by reference. The input must be <see langword="false" />. The output is <see langword="true" /> if the lock is acquired; otherwise, the output is <see langword="false" />. The output is set even if an exception occurs during the attempt to acquire the lock.</param>
		/// <exception cref="T:System.ArgumentException">The input to <paramref name="lockTaken" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001BEB RID: 7147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BEB")]
		[Address(RVA = "0x888800", Offset = "0x887C00", VA = "0x10888800")]
		public static void TryEnter(object obj, ref bool lockTaken)
		{
		}

		/// <summary>Releases the lock on an object and blocks the current thread until it reacquires the lock. If the specified time-out interval elapses, the thread enters the ready queue. This method also specifies whether the synchronization domain for the context (if in a synchronized context) is exited before the wait and reacquired afterward.</summary>
		/// <param name="obj">The object on which to wait.</param>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait before the thread enters the ready queue.</param>
		/// <param name="exitContext">
		///   <see langword="true" /> to exit and reacquire the synchronization domain for the context (if in a synchronized context) before the wait; otherwise, <see langword="false" />.</param>
		/// <returns>
		///   <see langword="true" /> if the lock was reacquired before the specified time elapsed; <see langword="false" /> if the lock was reacquired after the specified time elapsed. The method does not return until the lock is reacquired.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Threading.SynchronizationLockException">
		///   <see langword="Wait" /> is not invoked from within a synchronized block of code.</exception>
		/// <exception cref="T:System.Threading.ThreadInterruptedException">The thread that invokes <see langword="Wait" /> is later interrupted from the waiting state. This happens when another thread calls this thread's <see cref="M:System.Threading.Thread.Interrupt" /> method.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <paramref name="millisecondsTimeout" /> parameter is negative, and is not equal to <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x06001BEC RID: 7148 RVA: 0x00012690 File Offset: 0x00010890
		[Token(Token = "0x6001BEC")]
		[Address(RVA = "0x888880", Offset = "0x887C80", VA = "0x10888880")]
		public static bool Wait(object obj, int millisecondsTimeout, bool exitContext)
		{
			return default(bool);
		}

		/// <summary>Releases the lock on an object and blocks the current thread until it reacquires the lock. If the specified time-out interval elapses, the thread enters the ready queue.</summary>
		/// <param name="obj">The object on which to wait.</param>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait before the thread enters the ready queue.</param>
		/// <returns>
		///   <see langword="true" /> if the lock was reacquired before the specified time elapsed; <see langword="false" /> if the lock was reacquired after the specified time elapsed. The method does not return until the lock is reacquired.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Threading.SynchronizationLockException">The calling thread does not own the lock for the specified object.</exception>
		/// <exception cref="T:System.Threading.ThreadInterruptedException">The thread that invokes <see langword="Wait" /> is later interrupted from the waiting state. This happens when another thread calls this thread's <see cref="M:System.Threading.Thread.Interrupt" /> method.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <paramref name="millisecondsTimeout" /> parameter is negative, and is not equal to <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x06001BED RID: 7149 RVA: 0x000126A8 File Offset: 0x000108A8
		[Token(Token = "0x6001BED")]
		[Address(RVA = "0x888880", Offset = "0x887C80", VA = "0x10888880")]
		public static bool Wait(object obj, int millisecondsTimeout)
		{
			return default(bool);
		}

		/// <summary>Notifies a thread in the waiting queue of a change in the locked object's state.</summary>
		/// <param name="obj">The object a thread is waiting for.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Threading.SynchronizationLockException">The calling thread does not own the lock for the specified object.</exception>
		// Token: 0x06001BEE RID: 7150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BEE")]
		[Address(RVA = "0x8885D0", Offset = "0x8879D0", VA = "0x108885D0")]
		public static void Pulse(object obj)
		{
		}

		/// <summary>Notifies all waiting threads of a change in the object's state.</summary>
		/// <param name="obj">The object that sends the pulse.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Threading.SynchronizationLockException">The calling thread does not own the lock for the specified object.</exception>
		// Token: 0x06001BEF RID: 7151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BEF")]
		[Address(RVA = "0x888510", Offset = "0x887910", VA = "0x10888510")]
		public static void PulseAll(object obj)
		{
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000126C0 File Offset: 0x000108C0
		[Token(Token = "0x6001BF0")]
		[Address(RVA = "0x888350", Offset = "0x887750", VA = "0x10888350")]
		private static bool Monitor_test_synchronised(object obj)
		{
			return default(bool);
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF1")]
		[Address(RVA = "0x888340", Offset = "0x887740", VA = "0x10888340")]
		private static void Monitor_pulse(object obj)
		{
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF2")]
		[Address(RVA = "0x8883F0", Offset = "0x8877F0", VA = "0x108883F0")]
		private static void ObjPulse(object obj)
		{
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF3")]
		[Address(RVA = "0x888330", Offset = "0x887730", VA = "0x10888330")]
		private static void Monitor_pulse_all(object obj)
		{
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF4")]
		[Address(RVA = "0x888380", Offset = "0x887780", VA = "0x10888380")]
		private static void ObjPulseAll(object obj)
		{
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000126D8 File Offset: 0x000108D8
		[Token(Token = "0x6001BF5")]
		[Address(RVA = "0x888360", Offset = "0x887760", VA = "0x10888360")]
		private static bool Monitor_wait(object obj, int ms)
		{
			return default(bool);
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x000126F0 File Offset: 0x000108F0
		[Token(Token = "0x6001BF6")]
		[Address(RVA = "0x888460", Offset = "0x887860", VA = "0x10888460")]
		private static bool ObjWait(bool exitContext, int millisecondsTimeout, object obj)
		{
			return default(bool);
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF7")]
		[Address(RVA = "0x888970", Offset = "0x887D70", VA = "0x10888970")]
		private static void try_enter_with_atomic_var(object obj, int millisecondsTimeout, ref bool lockTaken)
		{
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF8")]
		[Address(RVA = "0x888690", Offset = "0x887A90", VA = "0x10888690")]
		private static void ReliableEnterTimeout(object obj, int timeout, ref bool lockTaken)
		{
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BF9")]
		[Address(RVA = "0x888730", Offset = "0x887B30", VA = "0x10888730")]
		private static void ReliableEnter(object obj, ref bool lockTaken)
		{
		}
	}
}

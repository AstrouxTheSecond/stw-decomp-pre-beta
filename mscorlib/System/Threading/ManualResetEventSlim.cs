using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides a slimmed down version of <see cref="T:System.Threading.ManualResetEvent" />.</summary>
	// Token: 0x020002FD RID: 765
	[Token(Token = "0x20002FD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x19BE0", Offset = "0x18FE0")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x19BE0", Offset = "0x18FE0")]
	public class ManualResetEventSlim : IDisposable
	{
		/// <summary>Gets the underlying <see cref="T:System.Threading.WaitHandle" /> object for this <see cref="T:System.Threading.ManualResetEventSlim" />.</summary>
		/// <returns>The underlying <see cref="T:System.Threading.WaitHandle" /> event object fore this <see cref="T:System.Threading.ManualResetEventSlim" />.</returns>
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003BC")]
		public WaitHandle WaitHandle
		{
			[Token(Token = "0x6001B5A")]
			[Address(RVA = "0x888000", Offset = "0x887400", VA = "0x10888000")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets whether the event is set.</summary>
		/// <returns>true if the event has is set; otherwise, false.</returns>
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x00012378 File Offset: 0x00010578
		// (set) Token: 0x06001B5C RID: 7004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003BD")]
		public bool IsSet
		{
			[Token(Token = "0x6001B5B")]
			[Address(RVA = "0x887F40", Offset = "0x887340", VA = "0x10887F40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001B5C")]
			[Address(RVA = "0x8880A0", Offset = "0x8874A0", VA = "0x108880A0")]
			private set
			{
			}
		}

		/// <summary>Gets the number of spin waits that will occur before falling back to a kernel-based wait operation.</summary>
		/// <returns>Returns the number of spin waits that will occur before falling back to a kernel-based wait operation.</returns>
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001B5D RID: 7005 RVA: 0x00012390 File Offset: 0x00010590
		// (set) Token: 0x06001B5E RID: 7006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003BE")]
		public int SpinCount
		{
			[Token(Token = "0x6001B5D")]
			[Address(RVA = "0x887FA0", Offset = "0x8873A0", VA = "0x10887FA0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001B5E")]
			[Address(RVA = "0x8880D0", Offset = "0x8874D0", VA = "0x108880D0")]
			private set
			{
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x000123A8 File Offset: 0x000105A8
		// (set) Token: 0x06001B60 RID: 7008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003BF")]
		private int Waiters
		{
			[Token(Token = "0x6001B5F")]
			[Address(RVA = "0x888040", Offset = "0x887440", VA = "0x10888040")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001B60")]
			[Address(RVA = "0x888100", Offset = "0x887500", VA = "0x10888100")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ManualResetEventSlim" /> class with a Boolean value indicating whether to set the intial state to signaled.</summary>
		/// <param name="initialState">true to set the initial state signaled; false to set the initial state to nonsignaled.</param>
		// Token: 0x06001B61 RID: 7009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B61")]
		[Address(RVA = "0x887DB0", Offset = "0x8871B0", VA = "0x10887DB0")]
		public ManualResetEventSlim(bool initialState)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ManualResetEventSlim" /> class with a Boolean value indicating whether to set the intial state to signaled and a specified spin count.</summary>
		/// <param name="initialState">true to set the initial state to signaled; false to set the initial state to nonsignaled.</param>
		/// <param name="spinCount">The number of spin waits that will occur before falling back to a kernel-based wait operation.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="spinCount" /> is less than 0 or greater than the maximum allowed value.</exception>
		// Token: 0x06001B62 RID: 7010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B62")]
		[Address(RVA = "0x887E20", Offset = "0x887220", VA = "0x10887E20")]
		public ManualResetEventSlim(bool initialState, int spinCount)
		{
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B63")]
		[Address(RVA = "0x886F90", Offset = "0x886390", VA = "0x10886F90")]
		private void Initialize(bool initialState, int spinCount)
		{
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B64")]
		[Address(RVA = "0x886F00", Offset = "0x886300", VA = "0x10886F00")]
		private void EnsureLockObjectCreated()
		{
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x000123C0 File Offset: 0x000105C0
		[Token(Token = "0x6001B65")]
		[Address(RVA = "0x886FF0", Offset = "0x8863F0", VA = "0x10886FF0")]
		private bool LazyInitializeEvent()
		{
			return default(bool);
		}

		/// <summary>Sets the state of the event to signaled, which allows one or more threads waiting on the event to proceed.</summary>
		// Token: 0x06001B66 RID: 7014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B66")]
		[Address(RVA = "0x887260", Offset = "0x886660", VA = "0x10887260")]
		public void Set()
		{
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B67")]
		[Address(RVA = "0x887280", Offset = "0x886680", VA = "0x10887280")]
		private void Set(bool duringCancellation)
		{
		}

		/// <summary>Sets the state of the event to nonsignaled, which causes threads to block.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001B68 RID: 7016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B68")]
		[Address(RVA = "0x887200", Offset = "0x886600", VA = "0x10887200")]
		public void Reset()
		{
		}

		/// <summary>Blocks the current thread until the current <see cref="T:System.Threading.ManualResetEventSlim" /> is set.</summary>
		/// <exception cref="T:System.InvalidOperationException">The maximum number of waiters has been exceeded.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001B69 RID: 7017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B69")]
		[Address(RVA = "0x887D40", Offset = "0x887140", VA = "0x10887D40")]
		public void Wait()
		{
		}

		/// <summary>Blocks the current thread until the current <see cref="T:System.Threading.ManualResetEventSlim" /> is set, using a 32-bit signed integer to measure the time interval, while observing a <see cref="T:System.Threading.CancellationToken" />.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="F:System.Threading.Timeout.Infinite" />(-1) to wait indefinitely.</param>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> to observe.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Threading.ManualResetEventSlim" /> was set; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.OperationCanceledException">
		///   <paramref name="cancellationToken" /> was canceled.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite time-out.</exception>
		/// <exception cref="T:System.InvalidOperationException">The maximum number of waiters has been exceeded.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed or the <see cref="T:System.Threading.CancellationTokenSource" /> that created <paramref name="cancellationToken" /> has been disposed.</exception>
		// Token: 0x06001B6A RID: 7018 RVA: 0x000123D8 File Offset: 0x000105D8
		[Token(Token = "0x6001B6A")]
		[Address(RVA = "0x887690", Offset = "0x886A90", VA = "0x10887690")]
		public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return default(bool);
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.ManualResetEventSlim" /> class.</summary>
		// Token: 0x06001B6B RID: 7019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B6B")]
		[Address(RVA = "0x886E90", Offset = "0x886290", VA = "0x10886E90", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Threading.ManualResetEventSlim" />, and optionally releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x06001B6C RID: 7020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B6C")]
		[Address(RVA = "0x886D50", Offset = "0x886150", VA = "0x10886D50", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B6D")]
		[Address(RVA = "0x887520", Offset = "0x886920", VA = "0x10887520")]
		private void ThrowIfDisposed()
		{
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B6E")]
		[Address(RVA = "0x886BD0", Offset = "0x885FD0", VA = "0x10886BD0")]
		private static void CancellationTokenCallback(object obj)
		{
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B6F")]
		[Address(RVA = "0x887590", Offset = "0x886990", VA = "0x10887590")]
		private void UpdateStateAtomically(int newBits, int updateBitsMask)
		{
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000123F0 File Offset: 0x000105F0
		[Token(Token = "0x6001B70")]
		[Address(RVA = "0x886F60", Offset = "0x886360", VA = "0x10886F60")]
		private static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount)
		{
			return 0;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00012408 File Offset: 0x00010608
		[Token(Token = "0x6001B71")]
		[Address(RVA = "0x886F80", Offset = "0x886380", VA = "0x10886F80")]
		private static int ExtractStatePortion(int state, int mask)
		{
			return 0;
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001B72")]
		[Address(RVA = "0x887D60", Offset = "0x887160", VA = "0x10887D60")]
		static ManualResetEventSlim()
		{
		}

		// Token: 0x04000F58 RID: 3928
		[Token(Token = "0x4000F58")]
		private const int DEFAULT_SPIN_SP = 1;

		// Token: 0x04000F59 RID: 3929
		[Token(Token = "0x4000F59")]
		private const int DEFAULT_SPIN_MP = 10;

		// Token: 0x04000F5A RID: 3930
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F5A")]
		private object m_lock;

		// Token: 0x04000F5B RID: 3931
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F5B")]
		private ManualResetEvent m_eventObj;

		// Token: 0x04000F5C RID: 3932
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F5C")]
		private int m_combinedState;

		// Token: 0x04000F5D RID: 3933
		[Token(Token = "0x4000F5D")]
		private const int SignalledState_BitMask = -2147483648;

		// Token: 0x04000F5E RID: 3934
		[Token(Token = "0x4000F5E")]
		private const int SignalledState_ShiftCount = 31;

		// Token: 0x04000F5F RID: 3935
		[Token(Token = "0x4000F5F")]
		private const int Dispose_BitMask = 1073741824;

		// Token: 0x04000F60 RID: 3936
		[Token(Token = "0x4000F60")]
		private const int SpinCountState_BitMask = 1073217536;

		// Token: 0x04000F61 RID: 3937
		[Token(Token = "0x4000F61")]
		private const int SpinCountState_ShiftCount = 19;

		// Token: 0x04000F62 RID: 3938
		[Token(Token = "0x4000F62")]
		private const int SpinCountState_MaxValue = 2047;

		// Token: 0x04000F63 RID: 3939
		[Token(Token = "0x4000F63")]
		private const int NumWaitersState_BitMask = 524287;

		// Token: 0x04000F64 RID: 3940
		[Token(Token = "0x4000F64")]
		private const int NumWaitersState_ShiftCount = 0;

		// Token: 0x04000F65 RID: 3941
		[Token(Token = "0x4000F65")]
		private const int NumWaitersState_MaxValue = 524287;

		// Token: 0x04000F66 RID: 3942
		[Token(Token = "0x4000F66")]
		private static Action<object> s_cancellationTokenCallback;
	}
}

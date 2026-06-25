using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Signals to a <see cref="T:System.Threading.CancellationToken" /> that it should be canceled.</summary>
	// Token: 0x020002F6 RID: 758
	[Token(Token = "0x20002F6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
	public class CancellationTokenSource : IDisposable
	{
		// Token: 0x06001B2D RID: 6957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B2D")]
		[Address(RVA = "0x882F90", Offset = "0x882390", VA = "0x10882F90")]
		private static void LinkedTokenCancelDelegate(object source)
		{
		}

		/// <summary>Gets whether cancellation has been requested for this <see cref="T:System.Threading.CancellationTokenSource" />.</summary>
		/// <returns>
		///   <see langword="true" /> if cancellation has been requested for this <see cref="T:System.Threading.CancellationTokenSource" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x00012288 File Offset: 0x00010488
		[Token(Token = "0x170003AF")]
		public bool IsCancellationRequested
		{
			[Token(Token = "0x6001B2E")]
			[Address(RVA = "0x883610", Offset = "0x882A10", VA = "0x10883610")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x000122A0 File Offset: 0x000104A0
		[Token(Token = "0x170003B0")]
		internal bool IsCancellationCompleted
		{
			[Token(Token = "0x6001B2F")]
			[Address(RVA = "0x8835F0", Offset = "0x8829F0", VA = "0x108835F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x000122B8 File Offset: 0x000104B8
		[Token(Token = "0x170003B1")]
		internal bool IsDisposed
		{
			[Token(Token = "0x6001B30")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x000122D0 File Offset: 0x000104D0
		// (set) Token: 0x06001B31 RID: 6961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003B2")]
		internal int ThreadIDExecutingCallbacks
		{
			[Token(Token = "0x6001B32")]
			[Address(RVA = "0x883630", Offset = "0x882A30", VA = "0x10883630")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001B31")]
			[Address(RVA = "0x883650", Offset = "0x882A50", VA = "0x10883650")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Threading.CancellationToken" /> associated with this <see cref="T:System.Threading.CancellationTokenSource" />.</summary>
		/// <returns>The <see cref="T:System.Threading.CancellationToken" /> associated with this <see cref="T:System.Threading.CancellationTokenSource" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The token source has been disposed.</exception>
		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x000122E8 File Offset: 0x000104E8
		[Token(Token = "0x170003B3")]
		public CancellationToken Token
		{
			[Token(Token = "0x6001B33")]
			[Address(RVA = "0x883170", Offset = "0x882570", VA = "0x10883170")]
			get
			{
				return default(CancellationToken);
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x00012300 File Offset: 0x00010500
		[Token(Token = "0x170003B4")]
		internal bool CanBeCanceled
		{
			[Token(Token = "0x6001B34")]
			[Address(RVA = "0x8835B0", Offset = "0x8829B0", VA = "0x108835B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003B5")]
		internal CancellationCallbackInfo ExecutingCallback
		{
			[Token(Token = "0x6001B35")]
			[Address(RVA = "0x8835D0", Offset = "0x8829D0", VA = "0x108835D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.CancellationTokenSource" /> class.</summary>
		// Token: 0x06001B36 RID: 6966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B36")]
		[Address(RVA = "0x883540", Offset = "0x882940", VA = "0x10883540")]
		public CancellationTokenSource()
		{
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B37")]
		[Address(RVA = "0x883570", Offset = "0x882970", VA = "0x10883570")]
		private CancellationTokenSource(bool set)
		{
		}

		/// <summary>Communicates a request for cancellation.</summary>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Threading.CancellationTokenSource" /> has been disposed.</exception>
		/// <exception cref="T:System.AggregateException">An aggregate exception containing all the exceptions thrown by the registered callbacks on the associated <see cref="T:System.Threading.CancellationToken" />.</exception>
		// Token: 0x06001B38 RID: 6968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B38")]
		[Address(RVA = "0x882400", Offset = "0x881800", VA = "0x10882400")]
		public void Cancel()
		{
		}

		/// <summary>Communicates a request for cancellation, and specifies whether remaining callbacks and cancelable operations should be processed if an exception occurs.</summary>
		/// <param name="throwOnFirstException">
		///   <see langword="true" /> if exceptions should immediately propagate; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ObjectDisposedException">This <see cref="T:System.Threading.CancellationTokenSource" /> has been disposed.</exception>
		/// <exception cref="T:System.AggregateException">An aggregate exception containing all the exceptions thrown by the registered callbacks on the associated <see cref="T:System.Threading.CancellationToken" />.</exception>
		// Token: 0x06001B39 RID: 6969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B39")]
		[Address(RVA = "0x882460", Offset = "0x881860", VA = "0x10882460")]
		public void Cancel(bool throwOnFirstException)
		{
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B3A")]
		[Address(RVA = "0x883230", Offset = "0x882630", VA = "0x10883230")]
		private static void TimerCallbackLogic(object obj)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.CancellationTokenSource" /> class.</summary>
		// Token: 0x06001B3B RID: 6971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B3B")]
		[Address(RVA = "0x882780", Offset = "0x881B80", VA = "0x10882780", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Threading.CancellationTokenSource" /> class and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001B3C RID: 6972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B3C")]
		[Address(RVA = "0x8827F0", Offset = "0x881BF0", VA = "0x108827F0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B3D")]
		[Address(RVA = "0x883170", Offset = "0x882570", VA = "0x10883170")]
		internal void ThrowIfDisposed()
		{
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B3E")]
		[Address(RVA = "0x8831D0", Offset = "0x8825D0", VA = "0x108831D0")]
		private static void ThrowObjectDisposedException()
		{
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B3F")]
		[Address(RVA = "0x882C90", Offset = "0x882090", VA = "0x10882C90")]
		internal static CancellationTokenSource InternalGetStaticSource(bool set)
		{
			return null;
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x00012318 File Offset: 0x00010518
		[Token(Token = "0x6001B40")]
		[Address(RVA = "0x882D10", Offset = "0x882110", VA = "0x10882D10")]
		internal CancellationTokenRegistration InternalRegister(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext executionContext)
		{
			return default(CancellationTokenRegistration);
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B41")]
		[Address(RVA = "0x883000", Offset = "0x882400", VA = "0x10883000")]
		private void NotifyCancellation(bool throwOnFirstException)
		{
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B42")]
		[Address(RVA = "0x8828D0", Offset = "0x881CD0", VA = "0x108828D0")]
		private void ExecuteCallbackHandlers(bool throwOnFirstException)
		{
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B43")]
		[Address(RVA = "0x8824C0", Offset = "0x8818C0", VA = "0x108824C0")]
		private void CancellationCallbackCoreWork_OnSyncContext(object obj)
		{
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B44")]
		[Address(RVA = "0x882520", Offset = "0x881920", VA = "0x10882520")]
		private void CancellationCallbackCoreWork(CancellationCallbackCoreWorkArguments args)
		{
		}

		/// <summary>Creates a <see cref="T:System.Threading.CancellationTokenSource" /> that will be in the canceled state when any of the source tokens are in the canceled state.</summary>
		/// <param name="token1">The first cancellation token to observe.</param>
		/// <param name="token2">The second cancellation token to observe.</param>
		/// <returns>A <see cref="T:System.Threading.CancellationTokenSource" /> that is linked to the source tokens.</returns>
		/// <exception cref="T:System.ObjectDisposedException">A <see cref="T:System.Threading.CancellationTokenSource" /> associated with one of the source tokens has been disposed.</exception>
		// Token: 0x06001B45 RID: 6981 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B45")]
		[Address(RVA = "0x8825D0", Offset = "0x8819D0", VA = "0x108825D0")]
		public static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token1, CancellationToken token2)
		{
			return null;
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B46")]
		[Address(RVA = "0x883350", Offset = "0x882750", VA = "0x10883350")]
		internal void WaitForCallbackToComplete(CancellationCallbackInfo callbackInfo)
		{
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001B47")]
		[Address(RVA = "0x883420", Offset = "0x882820", VA = "0x10883420")]
		static CancellationTokenSource()
		{
		}

		// Token: 0x04000F38 RID: 3896
		[Token(Token = "0x4000F38")]
		private static readonly CancellationTokenSource _staticSource_Set;

		// Token: 0x04000F39 RID: 3897
		[Token(Token = "0x4000F39")]
		private static readonly CancellationTokenSource _staticSource_NotCancelable;

		// Token: 0x04000F3A RID: 3898
		[Token(Token = "0x4000F3A")]
		private static readonly int s_nLists;

		// Token: 0x04000F3B RID: 3899
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F3B")]
		private ManualResetEvent m_kernelEvent;

		// Token: 0x04000F3C RID: 3900
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F3C")]
		private SparselyPopulatedArray<CancellationCallbackInfo>[] m_registeredCallbacksLists;

		// Token: 0x04000F3D RID: 3901
		[Token(Token = "0x4000F3D")]
		private const int CANNOT_BE_CANCELED = 0;

		// Token: 0x04000F3E RID: 3902
		[Token(Token = "0x4000F3E")]
		private const int NOT_CANCELED = 1;

		// Token: 0x04000F3F RID: 3903
		[Token(Token = "0x4000F3F")]
		private const int NOTIFYING = 2;

		// Token: 0x04000F40 RID: 3904
		[Token(Token = "0x4000F40")]
		private const int NOTIFYINGCOMPLETE = 3;

		// Token: 0x04000F41 RID: 3905
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F41")]
		private int m_state;

		// Token: 0x04000F42 RID: 3906
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000F42")]
		private int m_threadIDExecutingCallbacks;

		// Token: 0x04000F43 RID: 3907
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F43")]
		private bool m_disposed;

		// Token: 0x04000F44 RID: 3908
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000F44")]
		private CancellationTokenRegistration[] m_linkingRegistrations;

		// Token: 0x04000F45 RID: 3909
		[Token(Token = "0x4000F45")]
		private static readonly Action<object> s_LinkedTokenCancelDelegate;

		// Token: 0x04000F46 RID: 3910
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000F46")]
		private CancellationCallbackInfo m_executingCallback;

		// Token: 0x04000F47 RID: 3911
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000F47")]
		private Timer m_timer;

		// Token: 0x04000F48 RID: 3912
		[Token(Token = "0x4000F48")]
		private static readonly TimerCallback s_timerCallback;
	}
}

using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Propagates notification that operations should be canceled.</summary>
	// Token: 0x020002F4 RID: 756
	[Token(Token = "0x20002F4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x19B10", Offset = "0x18F10")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x19B10", Offset = "0x18F10")]
	public struct CancellationToken
	{
		/// <summary>Returns an empty <see cref="T:System.Threading.CancellationToken" /> value.</summary>
		/// <returns>An empty cancellation token.</returns>
		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x00012138 File Offset: 0x00010338
		[Token(Token = "0x170003AC")]
		public static CancellationToken None
		{
			[Token(Token = "0x6001B16")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return default(CancellationToken);
			}
		}

		/// <summary>Gets whether cancellation has been requested for this token.</summary>
		/// <returns>
		///   <see langword="true" /> if cancellation has been requested for this token; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x00012150 File Offset: 0x00010350
		[Token(Token = "0x170003AD")]
		public bool IsCancellationRequested
		{
			[Token(Token = "0x6001B17")]
			[Address(RVA = "0x883C10", Offset = "0x883010", VA = "0x10883C10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets whether this token is capable of being in the canceled state.</summary>
		/// <returns>
		///   <see langword="true" /> if this token is capable of being in the canceled state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x00012168 File Offset: 0x00010368
		[Token(Token = "0x170003AE")]
		public bool CanBeCanceled
		{
			[Token(Token = "0x6001B18")]
			[Address(RVA = "0x883BE0", Offset = "0x882FE0", VA = "0x10883BE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B19")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal CancellationToken(CancellationTokenSource source)
		{
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B1A")]
		[Address(RVA = "0x883670", Offset = "0x882A70", VA = "0x10883670")]
		private static void ActionToActionObjShunt(object obj)
		{
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00012180 File Offset: 0x00010380
		[Token(Token = "0x6001B1B")]
		[Address(RVA = "0x8838A0", Offset = "0x882CA0", VA = "0x108838A0")]
		internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<object> callback, object state)
		{
			return default(CancellationTokenRegistration);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x00012198 File Offset: 0x00010398
		[Token(Token = "0x6001B1C")]
		[Address(RVA = "0x8838E0", Offset = "0x882CE0", VA = "0x108838E0")]
		private CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext, bool useExecutionContext)
		{
			return default(CancellationTokenRegistration);
		}

		/// <summary>Determines whether the current <see cref="T:System.Threading.CancellationToken" /> instance is equal to the specified token.</summary>
		/// <param name="other">The other <see cref="T:System.Threading.CancellationToken" /> to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the instances are equal; otherwise, <see langword="false" />. See the Remarks section for more information.</returns>
		// Token: 0x06001B1D RID: 6941 RVA: 0x000121B0 File Offset: 0x000103B0
		[Token(Token = "0x6001B1D")]
		[Address(RVA = "0x883730", Offset = "0x882B30", VA = "0x10883730")]
		public bool Equals(CancellationToken other)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.Threading.CancellationToken" /> instance is equal to the specified <see cref="T:System.Object" />.</summary>
		/// <param name="other">The other object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="other" /> is a <see cref="T:System.Threading.CancellationToken" /> and if the two instances are equal; otherwise, <see langword="false" />. See the Remarks section for more information.</returns>
		/// <exception cref="T:System.ObjectDisposedException">An associated <see cref="T:System.Threading.CancellationTokenSource" /> has been disposed.</exception>
		// Token: 0x06001B1E RID: 6942 RVA: 0x000121C8 File Offset: 0x000103C8
		[Token(Token = "0x6001B1E")]
		[Address(RVA = "0x8836C0", Offset = "0x882AC0", VA = "0x108836C0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for a <see cref="T:System.Threading.CancellationToken" />.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Threading.CancellationToken" /> instance.</returns>
		// Token: 0x06001B1F RID: 6943 RVA: 0x000121E0 File Offset: 0x000103E0
		[Token(Token = "0x6001B1F")]
		[Address(RVA = "0x8837F0", Offset = "0x882BF0", VA = "0x108837F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines whether two <see cref="T:System.Threading.CancellationToken" /> instances are equal.</summary>
		/// <param name="left">The first instance.</param>
		/// <param name="right">The second instance.</param>
		/// <returns>
		///   <see langword="true" /> if the instances are equal; otherwise, <see langword="false" /> See the Remarks section for more information.</returns>
		/// <exception cref="T:System.ObjectDisposedException">An associated <see cref="T:System.Threading.CancellationTokenSource" /> has been disposed.</exception>
		// Token: 0x06001B20 RID: 6944 RVA: 0x000121F8 File Offset: 0x000103F8
		[Token(Token = "0x6001B20")]
		[Address(RVA = "0x883C40", Offset = "0x883040", VA = "0x10883C40")]
		public static bool operator ==(CancellationToken left, CancellationToken right)
		{
			return default(bool);
		}

		/// <summary>Determines whether two <see cref="T:System.Threading.CancellationToken" /> instances are not equal.</summary>
		/// <param name="left">The first instance.</param>
		/// <param name="right">The second instance.</param>
		/// <returns>
		///   <see langword="true" /> if the instances are not equal; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">An associated <see cref="T:System.Threading.CancellationTokenSource" /> has been disposed.</exception>
		// Token: 0x06001B21 RID: 6945 RVA: 0x00012210 File Offset: 0x00010410
		[Token(Token = "0x6001B21")]
		[Address(RVA = "0x883C60", Offset = "0x883060", VA = "0x10883C60")]
		public static bool operator !=(CancellationToken left, CancellationToken right)
		{
			return default(bool);
		}

		/// <summary>Throws a <see cref="T:System.OperationCanceledException" /> if this token has had cancellation requested.</summary>
		/// <exception cref="T:System.OperationCanceledException">The token has had cancellation requested.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The associated <see cref="T:System.Threading.CancellationTokenSource" /> has been disposed.</exception>
		// Token: 0x06001B22 RID: 6946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B22")]
		[Address(RVA = "0x883A40", Offset = "0x882E40", VA = "0x10883A40")]
		public void ThrowIfCancellationRequested()
		{
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B23")]
		[Address(RVA = "0x883A70", Offset = "0x882E70", VA = "0x10883A70")]
		internal void ThrowIfSourceDisposed()
		{
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B24")]
		[Address(RVA = "0x883B30", Offset = "0x882F30", VA = "0x10883B30")]
		private void ThrowOperationCanceledException()
		{
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B25")]
		[Address(RVA = "0x883AD0", Offset = "0x882ED0", VA = "0x10883AD0")]
		private static void ThrowObjectDisposedException()
		{
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001B26")]
		[Address(RVA = "0x883B90", Offset = "0x882F90", VA = "0x10883B90")]
		static CancellationToken()
		{
		}

		// Token: 0x04000F34 RID: 3892
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F34")]
		private CancellationTokenSource m_source;

		// Token: 0x04000F35 RID: 3893
		[Token(Token = "0x4000F35")]
		private static readonly Action<object> s_ActionToActionObjShunt;
	}
}

using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides the basic functionality for propagating a synchronization context in various synchronization models.</summary>
	// Token: 0x0200031A RID: 794
	[Token(Token = "0x200031A")]
	public class SynchronizationContext
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Threading.SynchronizationContext" /> class.</summary>
		// Token: 0x06001C04 RID: 7172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C04")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public SynchronizationContext()
		{
		}

		/// <summary>When overridden in a derived class, dispatches a synchronous message to a synchronization context.</summary>
		/// <param name="d">The <see cref="T:System.Threading.SendOrPostCallback" /> delegate to call.</param>
		/// <param name="state">The object passed to the delegate.</param>
		/// <exception cref="T:System.NotSupportedException">The method was called in a Windows Store app. The implementation of <see cref="T:System.Threading.SynchronizationContext" /> for Windows Store apps does not support the <see cref="M:System.Threading.SynchronizationContext.Send(System.Threading.SendOrPostCallback,System.Object)" /> method.</exception>
		// Token: 0x06001C05 RID: 7173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C05")]
		[Address(RVA = "0x88C860", Offset = "0x88BC60", VA = "0x1088C860", Slot = "4")]
		public virtual void Send(SendOrPostCallback d, object state)
		{
		}

		/// <summary>When overridden in a derived class, dispatches an asynchronous message to a synchronization context.</summary>
		/// <param name="d">The <see cref="T:System.Threading.SendOrPostCallback" /> delegate to call.</param>
		/// <param name="state">The object passed to the delegate.</param>
		// Token: 0x06001C06 RID: 7174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C06")]
		[Address(RVA = "0x88C800", Offset = "0x88BC00", VA = "0x1088C800", Slot = "5")]
		public virtual void Post(SendOrPostCallback d, object state)
		{
		}

		/// <summary>Sets the current synchronization context.</summary>
		/// <param name="syncContext">The <see cref="T:System.Threading.SynchronizationContext" /> object to be set.</param>
		// Token: 0x06001C07 RID: 7175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C07")]
		[Address(RVA = "0x88C880", Offset = "0x88BC80", VA = "0x1088C880")]
		public static void SetSynchronizationContext(SynchronizationContext syncContext)
		{
		}

		/// <summary>Gets the synchronization context for the current thread.</summary>
		/// <returns>A <see cref="T:System.Threading.SynchronizationContext" /> object representing the current synchronization context.</returns>
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003D6")]
		public static SynchronizationContext Current
		{
			[Token(Token = "0x6001C08")]
			[Address(RVA = "0x88C8F0", Offset = "0x88BCF0", VA = "0x1088C8F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003D7")]
		internal static SynchronizationContext CurrentNoFlow
		{
			[Token(Token = "0x6001C09")]
			[Address(RVA = "0x88C8B0", Offset = "0x88BCB0", VA = "0x1088C8B0")]
			[FriendAccessAllowed]
			get
			{
				return null;
			}
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C0A")]
		[Address(RVA = "0x88C690", Offset = "0x88BA90", VA = "0x1088C690")]
		private static SynchronizationContext GetThreadLocalContext()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, creates a copy of the synchronization context.</summary>
		/// <returns>A new <see cref="T:System.Threading.SynchronizationContext" /> object.</returns>
		// Token: 0x06001C0B RID: 7179 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C0B")]
		[Address(RVA = "0x88C650", Offset = "0x88BA50", VA = "0x1088C650", Slot = "6")]
		public virtual SynchronizationContext CreateCopy()
		{
			return null;
		}

		// Token: 0x04000FA4 RID: 4004
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FA4")]
		private SynchronizationContextProperties _props;

		// Token: 0x04000FA5 RID: 4005
		[Token(Token = "0x4000FA5")]
		private static Type s_cachedPreparedType1;

		// Token: 0x04000FA6 RID: 4006
		[Token(Token = "0x4000FA6")]
		private static Type s_cachedPreparedType2;

		// Token: 0x04000FA7 RID: 4007
		[Token(Token = "0x4000FA7")]
		private static Type s_cachedPreparedType3;

		// Token: 0x04000FA8 RID: 4008
		[Token(Token = "0x4000FA8")]
		private static Type s_cachedPreparedType4;

		// Token: 0x04000FA9 RID: 4009
		[Token(Token = "0x4000FA9")]
		private static Type s_cachedPreparedType5;
	}
}

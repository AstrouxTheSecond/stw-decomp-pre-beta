using System;
using System.Collections;
using System.Runtime.ConstrainedExecution;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Defines a lock that supports single writers and multiple readers.</summary>
	// Token: 0x0200033E RID: 830
	[Token(Token = "0x200033E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class ReaderWriterLock : CriticalFinalizerObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ReaderWriterLock" /> class.</summary>
		// Token: 0x06001CDE RID: 7390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CDE")]
		[Address(RVA = "0x8897E0", Offset = "0x888BE0", VA = "0x108897E0")]
		public ReaderWriterLock()
		{
		}

		/// <summary>Ensures that resources are freed and other cleanup operations are performed when the garbage collector reclaims the <see cref="T:System.Threading.ReaderWriterLock" /> object.</summary>
		// Token: 0x06001CDF RID: 7391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CDF")]
		[Address(RVA = "0x889560", Offset = "0x888960", VA = "0x10889560", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Acquires the writer lock, using an <see cref="T:System.Int32" /> value for the time-out.</summary>
		/// <param name="millisecondsTimeout">The time-out in milliseconds.</param>
		/// <exception cref="T:System.ApplicationException">
		///   <paramref name="timeout" /> expires before the lock request is granted.</exception>
		// Token: 0x06001CE0 RID: 7392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE0")]
		[Address(RVA = "0x889540", Offset = "0x888940", VA = "0x10889540")]
		public void AcquireWriterLock(int millisecondsTimeout)
		{
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE1")]
		[Address(RVA = "0x889350", Offset = "0x888750", VA = "0x10889350")]
		private void AcquireWriterLock(int millisecondsTimeout, int initialLockCount)
		{
		}

		/// <summary>Decrements the lock count on the writer lock.</summary>
		/// <exception cref="T:System.ApplicationException">The thread does not have the writer lock.</exception>
		// Token: 0x06001CE2 RID: 7394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE2")]
		[Address(RVA = "0x8895C0", Offset = "0x8889C0", VA = "0x108895C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void ReleaseWriterLock()
		{
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE3")]
		[Address(RVA = "0x889780", Offset = "0x888B80", VA = "0x10889780")]
		private void ReleaseWriterLock(int releaseCount)
		{
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00012D98 File Offset: 0x00010F98
		[Token(Token = "0x6001CE4")]
		[Address(RVA = "0x889590", Offset = "0x888990", VA = "0x10889590")]
		private bool HasWriterLock()
		{
			return default(bool);
		}

		// Token: 0x04001007 RID: 4103
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001007")]
		private int seq_num;

		// Token: 0x04001008 RID: 4104
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001008")]
		private int state;

		// Token: 0x04001009 RID: 4105
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001009")]
		private int readers;

		// Token: 0x0400100A RID: 4106
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400100A")]
		private int writer_lock_owner;

		// Token: 0x0400100B RID: 4107
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400100B")]
		private LockQueue writer_queue;

		// Token: 0x0400100C RID: 4108
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400100C")]
		private Hashtable reader_locks;
	}
}

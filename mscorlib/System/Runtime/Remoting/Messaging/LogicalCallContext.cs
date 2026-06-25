using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Provides a set of properties that are carried with the execution code path during remote method calls.</summary>
	// Token: 0x020004AD RID: 1197
	[Token(Token = "0x20004AD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class LogicalCallContext : ISerializable, ICloneable
	{
		// Token: 0x06002517 RID: 9495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002517")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal LogicalCallContext()
		{
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002518")]
		[Address(RVA = "0x5F2C60", Offset = "0x5F2060", VA = "0x105F2C60")]
		internal LogicalCallContext(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the current <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="context">The contextual information about the source or destination of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have SerializationFormatter permission.</exception>
		// Token: 0x06002519 RID: 9497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002519")]
		[Address(RVA = "0x5F2700", Offset = "0x5F1B00", VA = "0x105F2700", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Creates a new object that is a copy of the current instance.</summary>
		/// <returns>A new object that is a copy of this instance.</returns>
		// Token: 0x0600251A RID: 9498 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600251A")]
		[Address(RVA = "0x5F21A0", Offset = "0x5F15A0", VA = "0x105F21A0", Slot = "5")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600251B")]
		[Address(RVA = "0x5F29A0", Offset = "0x5F1DA0", VA = "0x105F29A0")]
		internal void Merge(LogicalCallContext lc)
		{
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> contains information.</summary>
		/// <returns>A Boolean value indicating whether the current <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> contains information.</returns>
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x00014EF8 File Offset: 0x000130F8
		[Token(Token = "0x17000527")]
		public bool HasInfo
		{
			[Token(Token = "0x600251C")]
			[Address(RVA = "0x5F2F00", Offset = "0x5F2300", VA = "0x105F2F00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x00014F10 File Offset: 0x00013110
		[Token(Token = "0x17000528")]
		private bool HasUserData
		{
			[Token(Token = "0x600251D")]
			[Address(RVA = "0x5F0490", Offset = "0x5EF890", VA = "0x105F0490")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000529")]
		private Hashtable Datastore
		{
			[Token(Token = "0x600251E")]
			[Address(RVA = "0x5F2EB0", Offset = "0x5F22B0", VA = "0x105F2EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600251F")]
		[Address(RVA = "0x5F2C00", Offset = "0x5F2000", VA = "0x105F2C00")]
		static LogicalCallContext()
		{
		}

		// Token: 0x040015BC RID: 5564
		[Token(Token = "0x40015BC")]
		private static Type s_callContextType;

		// Token: 0x040015BD RID: 5565
		[Token(Token = "0x40015BD")]
		private const string s_CorrelationMgrSlotName = "System.Diagnostics.Trace.CorrelationManagerSlot";

		// Token: 0x040015BE RID: 5566
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015BE")]
		private Hashtable m_Datastore;

		// Token: 0x040015BF RID: 5567
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015BF")]
		private CallContextRemotingData m_RemotingData;

		// Token: 0x040015C0 RID: 5568
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015C0")]
		private CallContextSecurityData m_SecurityData;

		// Token: 0x040015C1 RID: 5569
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015C1")]
		private object m_HostContext;

		// Token: 0x040015C2 RID: 5570
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015C2")]
		private bool m_IsCorrelationMgr;

		// Token: 0x040015C3 RID: 5571
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40015C3")]
		private Header[] _sendHeaders;

		// Token: 0x040015C4 RID: 5572
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40015C4")]
		private Header[] _recvHeaders;

		// Token: 0x020004AE RID: 1198
		[Token(Token = "0x20004AE")]
		internal struct Reader
		{
			// Token: 0x06002520 RID: 9504 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002520")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			public Reader(LogicalCallContext ctx)
			{
			}

			// Token: 0x1700052A RID: 1322
			// (get) Token: 0x06002521 RID: 9505 RVA: 0x00014F28 File Offset: 0x00013128
			[Token(Token = "0x1700052A")]
			public bool IsNull
			{
				[Token(Token = "0x6002521")]
				[Address(RVA = "0x246D30", Offset = "0x246130", VA = "0x10246D30")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700052B RID: 1323
			// (get) Token: 0x06002522 RID: 9506 RVA: 0x00014F40 File Offset: 0x00013140
			[Token(Token = "0x1700052B")]
			public bool HasInfo
			{
				[Token(Token = "0x6002522")]
				[Address(RVA = "0x5F8890", Offset = "0x5F7C90", VA = "0x105F8890")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06002523 RID: 9507 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002523")]
			[Address(RVA = "0x5F8830", Offset = "0x5F7C30", VA = "0x105F8830")]
			public LogicalCallContext Clone()
			{
				return null;
			}

			// Token: 0x040015C5 RID: 5573
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40015C5")]
			private LogicalCallContext m_ctx;
		}
	}
}

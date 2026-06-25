using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004AC RID: 1196
	[Token(Token = "0x20004AC")]
	internal class IllogicalCallContext
	{
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000524")]
		private Hashtable Datastore
		{
			[Token(Token = "0x6002511")]
			[Address(RVA = "0x5F0440", Offset = "0x5EF840", VA = "0x105F0440")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002513 RID: 9491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000525")]
		internal object HostContext
		{
			[Token(Token = "0x6002512")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002513")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06002514 RID: 9492 RVA: 0x00014EE0 File Offset: 0x000130E0
		[Token(Token = "0x17000526")]
		internal bool HasUserData
		{
			[Token(Token = "0x6002514")]
			[Address(RVA = "0x5F0490", Offset = "0x5EF890", VA = "0x105F0490")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002515")]
		[Address(RVA = "0x5F01D0", Offset = "0x5EF5D0", VA = "0x105F01D0")]
		public IllogicalCallContext CreateCopy()
		{
			return null;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002516")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public IllogicalCallContext()
		{
		}

		// Token: 0x040015BA RID: 5562
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015BA")]
		private Hashtable m_Datastore;

		// Token: 0x040015BB RID: 5563
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015BB")]
		private object m_HostContext;
	}
}

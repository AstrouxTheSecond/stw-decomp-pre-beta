using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000480 RID: 1152
	[Token(Token = "0x2000480")]
	internal class DynamicPropertyCollection
	{
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600248D RID: 9357 RVA: 0x00014D78 File Offset: 0x00012F78
		[Token(Token = "0x170004FC")]
		public bool HasProperties
		{
			[Token(Token = "0x600248D")]
			[Address(RVA = "0x5EFAF0", Offset = "0x5EEEF0", VA = "0x105EFAF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00014D90 File Offset: 0x00012F90
		[Token(Token = "0x600248E")]
		[Address(RVA = "0x5EF770", Offset = "0x5EEB70", VA = "0x105EF770")]
		public bool RegisterDynamicProperty(IDynamicProperty prop)
		{
			return default(bool);
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00014DA8 File Offset: 0x00012FA8
		[Token(Token = "0x600248F")]
		[Address(RVA = "0x5EF940", Offset = "0x5EED40", VA = "0x105EF940")]
		public bool UnregisterDynamicProperty(string name)
		{
			return default(bool);
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002490")]
		[Address(RVA = "0x5EF3A0", Offset = "0x5EE7A0", VA = "0x105EF3A0")]
		public void NotifyMessage(bool start, IMessage msg, bool client_site, bool async)
		{
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x00014DC0 File Offset: 0x00012FC0
		[Token(Token = "0x6002491")]
		[Address(RVA = "0x5EF2A0", Offset = "0x5EE6A0", VA = "0x105EF2A0")]
		private int FindProperty(string name)
		{
			return 0;
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002492")]
		[Address(RVA = "0x5EFA90", Offset = "0x5EEE90", VA = "0x105EFA90")]
		public DynamicPropertyCollection()
		{
		}

		// Token: 0x0400158B RID: 5515
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400158B")]
		private ArrayList _properties;

		// Token: 0x02000481 RID: 1153
		[Token(Token = "0x2000481")]
		private class DynamicPropertyReg
		{
			// Token: 0x06002493 RID: 9363 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002493")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DynamicPropertyReg()
			{
			}

			// Token: 0x0400158C RID: 5516
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400158C")]
			public IDynamicProperty Property;

			// Token: 0x0400158D RID: 5517
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400158D")]
			public IDynamicMessageSink Sink;
		}
	}
}

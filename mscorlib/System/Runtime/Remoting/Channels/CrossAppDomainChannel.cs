using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000491 RID: 1169
	[Token(Token = "0x2000491")]
	[Serializable]
	internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver
	{
		// Token: 0x060024BD RID: 9405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024BD")]
		[Address(RVA = "0x690890", Offset = "0x68FC90", VA = "0x10690890")]
		internal static void RegisterCrossAppDomainChannel()
		{
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000502")]
		public virtual string ChannelName
		{
			[Token(Token = "0x60024BE")]
			[Address(RVA = "0x690B20", Offset = "0x68FF20", VA = "0x10690B20", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x00014E08 File Offset: 0x00013008
		[Token(Token = "0x17000503")]
		public virtual int ChannelPriority
		{
			[Token(Token = "0x60024BF")]
			[Address(RVA = "0x690B50", Offset = "0x68FF50", VA = "0x10690B50", Slot = "10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000504")]
		public virtual object ChannelData
		{
			[Token(Token = "0x60024C0")]
			[Address(RVA = "0x690A60", Offset = "0x68FE60", VA = "0x10690A60", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024C1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "12")]
		public virtual void StartListening(object data)
		{
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024C2")]
		[Address(RVA = "0x690780", Offset = "0x68FB80", VA = "0x10690780", Slot = "13")]
		public virtual IMessageSink CreateMessageSink(string url, object data, out string uri)
		{
			return null;
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024C3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CrossAppDomainChannel()
		{
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60024C4")]
		[Address(RVA = "0x690A10", Offset = "0x68FE10", VA = "0x10690A10")]
		static CrossAppDomainChannel()
		{
		}

		// Token: 0x04001599 RID: 5529
		[Token(Token = "0x4001599")]
		private static object s_lock;
	}
}

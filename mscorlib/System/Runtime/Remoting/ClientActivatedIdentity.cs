using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000466 RID: 1126
	[Token(Token = "0x2000466")]
	internal class ClientActivatedIdentity : ServerIdentity
	{
		// Token: 0x060023E5 RID: 9189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023E5")]
		[Address(RVA = "0x5E7AA0", Offset = "0x5E6EA0", VA = "0x105E7AA0")]
		public ClientActivatedIdentity(string objectUri, Type objectType)
		{
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023E6")]
		[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
		public MarshalByRefObject GetServerObject()
		{
			return null;
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023E7")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		public void SetClientProxy(MarshalByRefObject obj)
		{
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023E8")]
		[Address(RVA = "0x5E79C0", Offset = "0x5E6DC0", VA = "0x105E79C0", Slot = "5")]
		public override void OnLifetimeExpired()
		{
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023E9")]
		[Address(RVA = "0x5E7A20", Offset = "0x5E6E20", VA = "0x105E7A20", Slot = "6")]
		public override IMessage SyncObjectProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023EA")]
		[Address(RVA = "0x5E7940", Offset = "0x5E6D40", VA = "0x105E7940", Slot = "7")]
		public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x0400153D RID: 5437
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400153D")]
		private MarshalByRefObject _targetThis;
	}
}

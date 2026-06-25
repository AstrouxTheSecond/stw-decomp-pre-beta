using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000467 RID: 1127
	[Token(Token = "0x2000467")]
	internal class SingletonIdentity : ServerIdentity
	{
		// Token: 0x060023EB RID: 9195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023EB")]
		[Address(RVA = "0x672CE0", Offset = "0x6720E0", VA = "0x10672CE0")]
		public SingletonIdentity(string objectUri, Context context, Type objectType)
		{
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023EC")]
		[Address(RVA = "0x672FD0", Offset = "0x6723D0", VA = "0x10672FD0")]
		public MarshalByRefObject GetServerObject()
		{
			return null;
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023ED")]
		[Address(RVA = "0x673100", Offset = "0x672500", VA = "0x10673100", Slot = "6")]
		public override IMessage SyncObjectProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023EE")]
		[Address(RVA = "0x672F50", Offset = "0x672350", VA = "0x10672F50", Slot = "7")]
		public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}
	}
}

using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000468 RID: 1128
	[Token(Token = "0x2000468")]
	internal class SingleCallIdentity : ServerIdentity
	{
		// Token: 0x060023EF RID: 9199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023EF")]
		[Address(RVA = "0x672CE0", Offset = "0x6720E0", VA = "0x10672CE0")]
		public SingleCallIdentity(string objectUri, Context context, Type objectType)
		{
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023F0")]
		[Address(RVA = "0x672E30", Offset = "0x672230", VA = "0x10672E30", Slot = "6")]
		public override IMessage SyncObjectProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023F1")]
		[Address(RVA = "0x672D10", Offset = "0x672110", VA = "0x10672D10", Slot = "7")]
		public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}
	}
}

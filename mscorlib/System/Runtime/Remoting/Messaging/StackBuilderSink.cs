using System;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Proxies;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004DA RID: 1242
	[Token(Token = "0x20004DA")]
	internal class StackBuilderSink : IMessageSink
	{
		// Token: 0x0600263F RID: 9791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600263F")]
		[Address(RVA = "0x5FE7C0", Offset = "0x5FDBC0", VA = "0x105FE7C0")]
		public StackBuilderSink(MarshalByRefObject obj, bool forceInternalExecute)
		{
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002640")]
		[Address(RVA = "0x5FE630", Offset = "0x5FDA30", VA = "0x105FE630", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002641")]
		[Address(RVA = "0x5FDE30", Offset = "0x5FD230", VA = "0x105FDE30", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002642")]
		[Address(RVA = "0x5FE1F0", Offset = "0x5FD5F0", VA = "0x105FE1F0")]
		private void ExecuteAsyncMessage(object ob)
		{
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002643")]
		[Address(RVA = "0x5FDF20", Offset = "0x5FD320", VA = "0x105FDF20")]
		private void CheckParameters(IMessage msg)
		{
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002644")]
		[Address(RVA = "0x5FE6F0", Offset = "0x5FDAF0", VA = "0x105FE6F0")]
		[CompilerGenerated]
		private void <AsyncProcessMessage>b__4_0(object data)
		{
		}

		// Token: 0x0400164E RID: 5710
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400164E")]
		private MarshalByRefObject _target;

		// Token: 0x0400164F RID: 5711
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400164F")]
		private RealProxy _rp;
	}
}

using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000492 RID: 1170
	[Token(Token = "0x2000492")]
	[MonoTODO]
	internal class CrossAppDomainSink : IMessageSink
	{
		// Token: 0x060024C5 RID: 9413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024C5")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal CrossAppDomainSink(int domainID)
		{
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024C6")]
		[Address(RVA = "0x690C60", Offset = "0x690060", VA = "0x10690C60")]
		internal static CrossAppDomainSink GetSink(int domainID)
		{
			return null;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x00014E20 File Offset: 0x00013020
		[Token(Token = "0x17000505")]
		internal int TargetDomainId
		{
			[Token(Token = "0x60024C7")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x00014E38 File Offset: 0x00013038
		[Token(Token = "0x60024C8")]
		[Address(RVA = "0x690F10", Offset = "0x690310", VA = "0x10690F10")]
		private static CrossAppDomainSink.ProcessMessageRes ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg)
		{
			return default(CrossAppDomainSink.ProcessMessageRes);
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024C9")]
		[Address(RVA = "0x6910E0", Offset = "0x6904E0", VA = "0x106910E0", Slot = "6")]
		public virtual IMessage SyncProcessMessage(IMessage msgRequest)
		{
			return null;
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024CA")]
		[Address(RVA = "0x690BE0", Offset = "0x68FFE0", VA = "0x10690BE0", Slot = "7")]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024CB")]
		[Address(RVA = "0x691050", Offset = "0x690450", VA = "0x10691050")]
		public void SendAsyncMessage(object data)
		{
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60024CC")]
		[Address(RVA = "0x6915A0", Offset = "0x6909A0", VA = "0x106915A0")]
		static CrossAppDomainSink()
		{
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024CD")]
		[Address(RVA = "0x691450", Offset = "0x690850", VA = "0x10691450")]
		[CompilerGenerated]
		private void <AsyncProcessMessage>b__10_0(object data)
		{
		}

		// Token: 0x0400159A RID: 5530
		[Token(Token = "0x400159A")]
		private static Hashtable s_sinks;

		// Token: 0x0400159B RID: 5531
		[Token(Token = "0x400159B")]
		private static MethodInfo processMessageMethod;

		// Token: 0x0400159C RID: 5532
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400159C")]
		private int _domainID;

		// Token: 0x02000493 RID: 1171
		[Token(Token = "0x2000493")]
		private struct ProcessMessageRes
		{
			// Token: 0x0400159D RID: 5533
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400159D")]
			public byte[] arrResponse;

			// Token: 0x0400159E RID: 5534
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400159E")]
			public CADMethodReturnMessage cadMrm;
		}
	}
}

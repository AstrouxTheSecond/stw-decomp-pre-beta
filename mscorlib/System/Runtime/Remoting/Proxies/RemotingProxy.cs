using System;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Proxies
{
	// Token: 0x02000476 RID: 1142
	[Token(Token = "0x2000476")]
	internal class RemotingProxy : RealProxy, IRemotingTypeInfo
	{
		// Token: 0x06002439 RID: 9273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002439")]
		[Address(RVA = "0x5FC740", Offset = "0x5FBB40", VA = "0x105FC740")]
		internal RemotingProxy(Type type, ClientIdentity identity)
		{
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600243A")]
		[Address(RVA = "0x5FC7C0", Offset = "0x5FBBC0", VA = "0x105FC7C0")]
		internal RemotingProxy(Type type, string activationUrl, object[] activationAttributes)
		{
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600243B")]
		[Address(RVA = "0x5FC170", Offset = "0x5FB570", VA = "0x105FC170", Slot = "5")]
		public override IMessage Invoke(IMessage request)
		{
			return null;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600243C")]
		[Address(RVA = "0x5FBBE0", Offset = "0x5FAFE0", VA = "0x105FBBE0")]
		internal void AttachIdentity(Identity identity)
		{
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600243D")]
		[Address(RVA = "0x5FBA10", Offset = "0x5FAE10", VA = "0x105FBA10")]
		internal IMessage ActivateRemoteObject(IMethodMessage request)
		{
			return null;
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600243E RID: 9278 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004E8")]
		public string TypeName
		{
			[Token(Token = "0x600243E")]
			[Address(RVA = "0x5FC820", Offset = "0x5FBC20", VA = "0x105FC820", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x00014BE0 File Offset: 0x00012DE0
		[Token(Token = "0x600243F")]
		[Address(RVA = "0x5FBE40", Offset = "0x5FB240", VA = "0x105FBE40", Slot = "9")]
		public bool CanCastTo(Type fromType, object o)
		{
			return default(bool);
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002440")]
		[Address(RVA = "0x5FC060", Offset = "0x5FB460", VA = "0x105FC060", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002441")]
		[Address(RVA = "0x5FC690", Offset = "0x5FBA90", VA = "0x105FC690")]
		static RemotingProxy()
		{
		}

		// Token: 0x04001561 RID: 5473
		[Token(Token = "0x4001561")]
		private static MethodInfo _cache_GetTypeMethod;

		// Token: 0x04001562 RID: 5474
		[Token(Token = "0x4001562")]
		private static MethodInfo _cache_GetHashCodeMethod;

		// Token: 0x04001563 RID: 5475
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001563")]
		private IMessageSink _sink;

		// Token: 0x04001564 RID: 5476
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001564")]
		private bool _hasEnvoySink;

		// Token: 0x04001565 RID: 5477
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001565")]
		private ConstructionCall _ctorCall;
	}
}

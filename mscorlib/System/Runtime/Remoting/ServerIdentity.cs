using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000465 RID: 1125
	[Token(Token = "0x2000465")]
	internal abstract class ServerIdentity : Identity
	{
		// Token: 0x060023D9 RID: 9177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023D9")]
		[Address(RVA = "0x672CE0", Offset = "0x6720E0", VA = "0x10672CE0")]
		public ServerIdentity(string objectUri, Context context, Type objectType)
		{
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060023DA RID: 9178 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D6")]
		public Type ObjectType
		{
			[Token(Token = "0x60023DA")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023DB")]
		[Address(RVA = "0x672BB0", Offset = "0x671FB0", VA = "0x10672BB0")]
		public void StartTrackingLifetime(ILease lease)
		{
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023DC")]
		[Address(RVA = "0x672BA0", Offset = "0x671FA0", VA = "0x10672BA0", Slot = "5")]
		public virtual void OnLifetimeExpired()
		{
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023DD")]
		[Address(RVA = "0x6729C0", Offset = "0x671DC0", VA = "0x106729C0", Slot = "4")]
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return null;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023DE")]
		[Address(RVA = "0x672950", Offset = "0x671D50", VA = "0x10672950")]
		public void AttachServerObject(MarshalByRefObject serverObject, Context context)
		{
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D7")]
		public Lease Lease
		{
			[Token(Token = "0x60023DF")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060023E1 RID: 9185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004D8")]
		public Context Context
		{
			[Token(Token = "0x60023E0")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x60023E1")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x060023E2 RID: 9186
		[Token(Token = "0x60023E2")]
		[Address(Slot = "6")]
		public abstract IMessage SyncObjectProcessMessage(IMessage msg);

		// Token: 0x060023E3 RID: 9187
		[Token(Token = "0x60023E3")]
		[Address(Slot = "7")]
		public abstract IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink);

		// Token: 0x060023E4 RID: 9188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023E4")]
		[Address(RVA = "0x672B20", Offset = "0x671F20", VA = "0x10672B20")]
		protected void DisposeServerObject()
		{
		}

		// Token: 0x04001538 RID: 5432
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001538")]
		protected Type _objectType;

		// Token: 0x04001539 RID: 5433
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001539")]
		protected MarshalByRefObject _serverObject;

		// Token: 0x0400153A RID: 5434
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400153A")]
		protected IMessageSink _serverSink;

		// Token: 0x0400153B RID: 5435
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400153B")]
		protected Context _context;

		// Token: 0x0400153C RID: 5436
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400153C")]
		protected Lease _lease;
	}
}

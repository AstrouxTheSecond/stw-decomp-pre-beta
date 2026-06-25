using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x0200045A RID: 1114
	[Token(Token = "0x200045A")]
	internal class ClientIdentity : Identity
	{
		// Token: 0x0600235E RID: 9054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600235E")]
		[Address(RVA = "0x5E8070", Offset = "0x5E7470", VA = "0x105E8070")]
		public ClientIdentity(string objectUri, ObjRef objRef)
		{
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002360 RID: 9056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004C9")]
		public MarshalByRefObject ClientProxy
		{
			[Token(Token = "0x600235F")]
			[Address(RVA = "0x5E8110", Offset = "0x5E7510", VA = "0x105E8110")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002360")]
			[Address(RVA = "0x5E81C0", Offset = "0x5E75C0", VA = "0x105E81C0")]
			set
			{
			}
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002361")]
		[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "4")]
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return null;
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06002362 RID: 9058 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004CA")]
		public string TargetUri
		{
			[Token(Token = "0x6002362")]
			[Address(RVA = "0x5E8190", Offset = "0x5E7590", VA = "0x105E8190")]
			get
			{
				return null;
			}
		}

		// Token: 0x04001503 RID: 5379
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001503")]
		private WeakReference _proxyReference;
	}
}

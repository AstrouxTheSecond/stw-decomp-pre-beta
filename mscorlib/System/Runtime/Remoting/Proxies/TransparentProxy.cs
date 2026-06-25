using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using Cpp2IlInjected;
using Mono;

namespace System.Runtime.Remoting.Proxies
{
	// Token: 0x02000474 RID: 1140
	[Token(Token = "0x2000474")]
	[StructLayout(0)]
	internal class TransparentProxy
	{
		// Token: 0x06002421 RID: 9249 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002421")]
		[Address(RVA = "0x5FE860", Offset = "0x5FDC60", VA = "0x105FE860")]
		internal RuntimeType GetProxyType()
		{
			return null;
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x00014BB0 File Offset: 0x00012DB0
		[Token(Token = "0x170004E5")]
		private bool IsContextBoundObject
		{
			[Token(Token = "0x6002422")]
			[Address(RVA = "0x5FEF30", Offset = "0x5FE330", VA = "0x105FEF30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004E6")]
		private Context TargetContext
		{
			[Token(Token = "0x6002423")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x00014BC8 File Offset: 0x00012DC8
		[Token(Token = "0x6002424")]
		[Address(RVA = "0x5FE910", Offset = "0x5FDD10", VA = "0x105FE910")]
		private bool InCurrentContext()
		{
			return default(bool);
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002425")]
		[Address(RVA = "0x5FE9F0", Offset = "0x5FDDF0", VA = "0x105FE9F0")]
		internal object LoadRemoteFieldNew(IntPtr classPtr, IntPtr fieldPtr)
		{
			return null;
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002426")]
		[Address(RVA = "0x5FEC90", Offset = "0x5FE090", VA = "0x105FEC90")]
		internal void StoreRemoteField(IntPtr classPtr, IntPtr fieldPtr, object arg)
		{
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002427")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TransparentProxy()
		{
		}

		// Token: 0x04001556 RID: 5462
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001556")]
		public RealProxy _rp;

		// Token: 0x04001557 RID: 5463
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001557")]
		private RuntimeRemoteClassHandle _class;

		// Token: 0x04001558 RID: 5464
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001558")]
		private bool _custom_type_info;
	}
}

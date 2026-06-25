using System;
using System.Security.Principal;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004AF RID: 1199
	[Token(Token = "0x20004AF")]
	[Serializable]
	internal class CallContextSecurityData : ICloneable
	{
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x00014F58 File Offset: 0x00013158
		[Token(Token = "0x1700052C")]
		internal bool HasInfo
		{
			[Token(Token = "0x6002524")]
			[Address(RVA = "0x5E7890", Offset = "0x5E6C90", VA = "0x105E7890")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002525")]
		[Address(RVA = "0x5E78A0", Offset = "0x5E6CA0", VA = "0x105E78A0", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002526")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CallContextSecurityData()
		{
		}

		// Token: 0x040015C6 RID: 5574
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015C6")]
		private IPrincipal _principal;
	}
}

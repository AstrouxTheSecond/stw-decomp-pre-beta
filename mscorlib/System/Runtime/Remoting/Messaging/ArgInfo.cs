using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B2 RID: 1202
	[Token(Token = "0x20004B2")]
	internal class ArgInfo
	{
		// Token: 0x0600252C RID: 9516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600252C")]
		[Address(RVA = "0x5E4A40", Offset = "0x5E3E40", VA = "0x105E4A40")]
		public ArgInfo(MethodBase method, ArgInfoType type)
		{
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600252D")]
		[Address(RVA = "0x5E4970", Offset = "0x5E3D70", VA = "0x105E4970")]
		public object[] GetInOutArgs(object[] args)
		{
			return null;
		}

		// Token: 0x040015CB RID: 5579
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015CB")]
		private int[] _paramMap;

		// Token: 0x040015CC RID: 5580
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015CC")]
		private int _inoutArgCount;

		// Token: 0x040015CD RID: 5581
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015CD")]
		private MethodBase _method;
	}
}

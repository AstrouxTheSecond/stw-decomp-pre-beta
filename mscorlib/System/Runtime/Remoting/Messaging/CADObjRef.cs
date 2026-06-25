using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B5 RID: 1205
	[Token(Token = "0x20004B5")]
	internal class CADObjRef
	{
		// Token: 0x06002547 RID: 9543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002547")]
		[Address(RVA = "0x5E7780", Offset = "0x5E6B80", VA = "0x105E7780")]
		public CADObjRef(ObjRef o, int sourceDomain)
		{
		}

		// Token: 0x040015E0 RID: 5600
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015E0")]
		internal ObjRef objref;

		// Token: 0x040015E1 RID: 5601
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015E1")]
		internal int SourceDomain;

		// Token: 0x040015E2 RID: 5602
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015E2")]
		internal byte[] TypeInfo;
	}
}

using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003FB RID: 1019
	[Token(Token = "0x20003FB")]
	[Serializable]
	internal class FixupHolder
	{
		// Token: 0x0600213B RID: 8507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600213B")]
		[Address(RVA = "0x662F00", Offset = "0x662300", VA = "0x10662F00")]
		internal FixupHolder(long id, object fixupInfo, int fixupType)
		{
		}

		// Token: 0x040012A7 RID: 4775
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012A7")]
		internal long m_id;

		// Token: 0x040012A8 RID: 4776
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012A8")]
		internal object m_fixupInfo;

		// Token: 0x040012A9 RID: 4777
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012A9")]
		internal int m_fixupType;
	}
}

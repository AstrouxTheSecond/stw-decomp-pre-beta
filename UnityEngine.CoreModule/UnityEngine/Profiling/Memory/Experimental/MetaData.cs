using System;
using Cpp2IlInjected;

namespace UnityEngine.Profiling.Memory.Experimental
{
	// Token: 0x020000FA RID: 250
	[Token(Token = "0x20000FA")]
	public class MetaData
	{
		// Token: 0x060006E4 RID: 1764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MetaData()
		{
		}

		// Token: 0x040003F0 RID: 1008
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003F0")]
		[NonSerialized]
		public string content;

		// Token: 0x040003F1 RID: 1009
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003F1")]
		[NonSerialized]
		public string platform;
	}
}

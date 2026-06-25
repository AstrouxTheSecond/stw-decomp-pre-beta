using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	public class SyncVarAttribute : PropertyAttribute
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x3A5700", Offset = "0x3A4B00", VA = "0x103A5700")]
		public SyncVarAttribute()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		public string hook;
	}
}

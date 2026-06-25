using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000D2 RID: 210
	[Token(Token = "0x20000D2")]
	[RequiredByNativeCode]
	[StructLayout(0)]
	public sealed class WaitForSeconds : YieldInstruction
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C2")]
		[Address(RVA = "0xCAF7E0", Offset = "0xCAEBE0", VA = "0x10CAF7E0")]
		public WaitForSeconds(float seconds)
		{
		}

		// Token: 0x04000395 RID: 917
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000395")]
		internal float m_Seconds;
	}
}

using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000060 RID: 96
	[Token(Token = "0x2000060")]
	[Flags]
	public enum ComputeBufferType
	{
		// Token: 0x040000D4 RID: 212
		[Token(Token = "0x40000D4")]
		Default = 0,
		// Token: 0x040000D5 RID: 213
		[Token(Token = "0x40000D5")]
		Raw = 1,
		// Token: 0x040000D6 RID: 214
		[Token(Token = "0x40000D6")]
		Append = 2,
		// Token: 0x040000D7 RID: 215
		[Token(Token = "0x40000D7")]
		Counter = 4,
		// Token: 0x040000D8 RID: 216
		[Token(Token = "0x40000D8")]
		Constant = 8,
		// Token: 0x040000D9 RID: 217
		[Token(Token = "0x40000D9")]
		Structured = 16,
		// Token: 0x040000DA RID: 218
		[Token(Token = "0x40000DA")]
		[Obsolete]
		DrawIndirect = 256,
		// Token: 0x040000DB RID: 219
		[Token(Token = "0x40000DB")]
		IndirectArguments = 256,
		// Token: 0x040000DC RID: 220
		[Token(Token = "0x40000DC")]
		[Obsolete]
		GPUMemory = 512
	}
}

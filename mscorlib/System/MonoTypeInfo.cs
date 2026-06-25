using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200015C RID: 348
	[Token(Token = "0x200015C")]
	[StructLayout(0)]
	internal class MonoTypeInfo
	{
		// Token: 0x06000DF7 RID: 3575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DF7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MonoTypeInfo()
		{
		}

		// Token: 0x040005C2 RID: 1474
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005C2")]
		public string full_name;

		// Token: 0x040005C3 RID: 1475
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005C3")]
		public MonoCMethod default_ctor;
	}
}

using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200012B RID: 299
	[Token(Token = "0x200012B")]
	[Serializable]
	internal class ReflectionOnlyType : RuntimeType
	{
		// Token: 0x06000AB5 RID: 2741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AB5")]
		[Address(RVA = "0x6960B0", Offset = "0x6954B0", VA = "0x106960B0")]
		private ReflectionOnlyType()
		{
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00009768 File Offset: 0x00007968
		[Token(Token = "0x170000E2")]
		public override RuntimeTypeHandle TypeHandle
		{
			[Token(Token = "0x6000AB6")]
			[Address(RVA = "0x696100", Offset = "0x695500", VA = "0x10696100", Slot = "25")]
			get
			{
				return default(RuntimeTypeHandle);
			}
		}
	}
}

using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000356 RID: 854
	[Token(Token = "0x2000356")]
	internal class Shared<T>
	{
		// Token: 0x06001D4A RID: 7498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D4A")]
		[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
		internal Shared(T value)
		{
		}

		// Token: 0x04001075 RID: 4213
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001075")]
		internal T Value;
	}
}

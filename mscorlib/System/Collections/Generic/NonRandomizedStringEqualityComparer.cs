using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x0200059C RID: 1436
	[Token(Token = "0x200059C")]
	[Serializable]
	internal sealed class NonRandomizedStringEqualityComparer : EqualityComparer<string>
	{
		// Token: 0x06002A65 RID: 10853 RVA: 0x00016920 File Offset: 0x00014B20
		[Token(Token = "0x6002A65")]
		[Address(RVA = "0x6921D0", Offset = "0x6915D0", VA = "0x106921D0", Slot = "8")]
		public sealed override bool Equals(string x, string y)
		{
			return default(bool);
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x00016938 File Offset: 0x00014B38
		[Token(Token = "0x6002A66")]
		[Address(RVA = "0x736760", Offset = "0x735B60", VA = "0x10736760", Slot = "9")]
		public sealed override int GetHashCode(string obj)
		{
			return 0;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A67")]
		[Address(RVA = "0x736780", Offset = "0x735B80", VA = "0x10736780")]
		public NonRandomizedStringEqualityComparer()
		{
		}
	}
}

using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x0200059F RID: 1439
	[Token(Token = "0x200059F")]
	[Serializable]
	internal class GenericComparer<T> : Comparer<T> where T : IComparable<T>
	{
		// Token: 0x06002A71 RID: 10865 RVA: 0x00016998 File Offset: 0x00014B98
		[Token(Token = "0x6002A71")]
		[Address(RVA = "0xC676C0", Offset = "0xC66AC0", VA = "0x10C676C0", Slot = "6")]
		public override int Compare(T x, T y)
		{
			return 0;
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x000169B0 File Offset: 0x00014BB0
		[Token(Token = "0x6002A72")]
		[Address(RVA = "0xC67760", Offset = "0xC66B60", VA = "0x10C67760", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x000169C8 File Offset: 0x00014BC8
		[Token(Token = "0x6002A73")]
		[Address(RVA = "0xBD8910", Offset = "0xBD7D10", VA = "0x10BD8910", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A74")]
		[Address(RVA = "0x873840", Offset = "0x872C40", VA = "0x10873840")]
		public GenericComparer()
		{
		}
	}
}

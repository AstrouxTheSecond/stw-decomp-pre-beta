using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005A0 RID: 1440
	[Token(Token = "0x20005A0")]
	[Serializable]
	internal class NullableComparer<T> : Comparer<T?> where T : struct, IComparable<T>
	{
		// Token: 0x06002A75 RID: 10869 RVA: 0x000169E0 File Offset: 0x00014BE0
		[Token(Token = "0x6002A75")]
		[Address(Slot = "6")]
		public override int Compare(T? x, T? y)
		{
			return 0;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x000169F8 File Offset: 0x00014BF8
		[Token(Token = "0x6002A76")]
		[Address(Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x00016A10 File Offset: 0x00014C10
		[Token(Token = "0x6002A77")]
		[Address(Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A78")]
		public NullableComparer()
		{
		}
	}
}

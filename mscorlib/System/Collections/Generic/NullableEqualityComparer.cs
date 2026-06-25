using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005A7 RID: 1447
	[Token(Token = "0x20005A7")]
	[Serializable]
	internal class NullableEqualityComparer<T> : EqualityComparer<T?> where T : struct, IEquatable<T>
	{
		// Token: 0x06002A8D RID: 10893 RVA: 0x00016B60 File Offset: 0x00014D60
		[Token(Token = "0x6002A8D")]
		[Address(Slot = "8")]
		public override bool Equals(T? x, T? y)
		{
			return default(bool);
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x00016B78 File Offset: 0x00014D78
		[Token(Token = "0x6002A8E")]
		[Address(Slot = "9")]
		public override int GetHashCode(T? obj)
		{
			return 0;
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x00016B90 File Offset: 0x00014D90
		[Token(Token = "0x6002A8F")]
		[Address(Slot = "10")]
		internal override int IndexOf(T?[] array, T? value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x00016BA8 File Offset: 0x00014DA8
		[Token(Token = "0x6002A90")]
		[Address(Slot = "11")]
		internal override int LastIndexOf(T?[] array, T? value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x00016BC0 File Offset: 0x00014DC0
		[Token(Token = "0x6002A91")]
		[Address(Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x00016BD8 File Offset: 0x00014DD8
		[Token(Token = "0x6002A92")]
		[Address(Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A93")]
		public NullableEqualityComparer()
		{
		}
	}
}

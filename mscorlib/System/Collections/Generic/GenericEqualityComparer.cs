using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005A6 RID: 1446
	[Token(Token = "0x20005A6")]
	[Serializable]
	internal class GenericEqualityComparer<T> : EqualityComparer<T> where T : IEquatable<T>
	{
		// Token: 0x06002A86 RID: 10886 RVA: 0x00016AD0 File Offset: 0x00014CD0
		[Token(Token = "0x6002A86")]
		[Address(RVA = "0xC679D0", Offset = "0xC66DD0", VA = "0x10C679D0", Slot = "8")]
		public override bool Equals(T x, T y)
		{
			return default(bool);
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x00016AE8 File Offset: 0x00014CE8
		[Token(Token = "0x6002A87")]
		[Address(RVA = "0xBD9870", Offset = "0xBD8C70", VA = "0x10BD9870", Slot = "9")]
		public override int GetHashCode(T obj)
		{
			return 0;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x00016B00 File Offset: 0x00014D00
		[Token(Token = "0x6002A88")]
		[Address(RVA = "0xC68180", Offset = "0xC67580", VA = "0x10C68180", Slot = "10")]
		internal override int IndexOf(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x00016B18 File Offset: 0x00014D18
		[Token(Token = "0x6002A89")]
		[Address(RVA = "0xC68B90", Offset = "0xC67F90", VA = "0x10C68B90", Slot = "11")]
		internal override int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x00016B30 File Offset: 0x00014D30
		[Token(Token = "0x6002A8A")]
		[Address(RVA = "0xC67760", Offset = "0xC66B60", VA = "0x10C67760", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x00016B48 File Offset: 0x00014D48
		[Token(Token = "0x6002A8B")]
		[Address(RVA = "0xBD8910", Offset = "0xBD7D10", VA = "0x10BD8910", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A8C")]
		[Address(RVA = "0x873840", Offset = "0x872C40", VA = "0x10873840")]
		public GenericEqualityComparer()
		{
		}
	}
}

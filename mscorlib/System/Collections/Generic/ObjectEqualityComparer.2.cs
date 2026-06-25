using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005A8 RID: 1448
	[Token(Token = "0x20005A8")]
	[Serializable]
	internal class ObjectEqualityComparer<T> : EqualityComparer<T>
	{
		// Token: 0x06002A94 RID: 10900 RVA: 0x00016BF0 File Offset: 0x00014DF0
		[Token(Token = "0x6002A94")]
		[Address(RVA = "0xBD8D90", Offset = "0xBD8190", VA = "0x10BD8D90", Slot = "8")]
		public override bool Equals(T x, T y)
		{
			return default(bool);
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x00016C08 File Offset: 0x00014E08
		[Token(Token = "0x6002A95")]
		[Address(RVA = "0xBD9950", Offset = "0xBD8D50", VA = "0x10BD9950", Slot = "9")]
		public override int GetHashCode(T obj)
		{
			return 0;
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x00016C20 File Offset: 0x00014E20
		[Token(Token = "0x6002A96")]
		[Address(RVA = "0xBDAF80", Offset = "0xBDA380", VA = "0x10BDAF80", Slot = "10")]
		internal override int IndexOf(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x00016C38 File Offset: 0x00014E38
		[Token(Token = "0x6002A97")]
		[Address(RVA = "0xBDC3A0", Offset = "0xBDB7A0", VA = "0x10BDC3A0", Slot = "11")]
		internal override int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x00016C50 File Offset: 0x00014E50
		[Token(Token = "0x6002A98")]
		[Address(RVA = "0xBD88D0", Offset = "0xBD7CD0", VA = "0x10BD88D0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x00016C68 File Offset: 0x00014E68
		[Token(Token = "0x6002A99")]
		[Address(RVA = "0xBD8910", Offset = "0xBD7D10", VA = "0x10BD8910", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A9A")]
		[Address(RVA = "0xAF6030", Offset = "0xAF5430", VA = "0x10AF6030")]
		public ObjectEqualityComparer()
		{
		}
	}
}

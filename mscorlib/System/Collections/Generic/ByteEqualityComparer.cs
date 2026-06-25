using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005A9 RID: 1449
	[Token(Token = "0x20005A9")]
	[Serializable]
	internal class ByteEqualityComparer : EqualityComparer<byte>
	{
		// Token: 0x06002A9B RID: 10907 RVA: 0x00016C80 File Offset: 0x00014E80
		[Token(Token = "0x6002A9B")]
		[Address(RVA = "0x723A00", Offset = "0x722E00", VA = "0x10723A00", Slot = "8")]
		public override bool Equals(byte x, byte y)
		{
			return default(bool);
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x00016C98 File Offset: 0x00014E98
		[Token(Token = "0x6002A9C")]
		[Address(RVA = "0x723A90", Offset = "0x722E90", VA = "0x10723A90", Slot = "9")]
		public override int GetHashCode(byte b)
		{
			return 0;
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x00016CB0 File Offset: 0x00014EB0
		[Token(Token = "0x6002A9D")]
		[Address(RVA = "0x723B00", Offset = "0x722F00", VA = "0x10723B00", Slot = "10")]
		internal override int IndexOf(byte[] array, byte value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x00016CC8 File Offset: 0x00014EC8
		[Token(Token = "0x6002A9E")]
		[Address(RVA = "0x723C50", Offset = "0x723050", VA = "0x10723C50", Slot = "11")]
		internal override int LastIndexOf(byte[] array, byte value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x00016CE0 File Offset: 0x00014EE0
		[Token(Token = "0x6002A9F")]
		[Address(RVA = "0x723A10", Offset = "0x722E10", VA = "0x10723A10", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x00016CF8 File Offset: 0x00014EF8
		[Token(Token = "0x6002AA0")]
		[Address(RVA = "0x723AB0", Offset = "0x722EB0", VA = "0x10723AB0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AA1")]
		[Address(RVA = "0x723CA0", Offset = "0x7230A0", VA = "0x10723CA0")]
		public ByteEqualityComparer()
		{
		}
	}
}

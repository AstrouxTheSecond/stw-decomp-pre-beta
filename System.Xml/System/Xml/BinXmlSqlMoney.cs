using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000026")]
	internal struct BinXmlSqlMoney
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x649B80", Offset = "0x648F80", VA = "0x10649B80")]
		public BinXmlSqlMoney(int v)
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x649B60", Offset = "0x648F60", VA = "0x10649B60")]
		public BinXmlSqlMoney(long v)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x649A60", Offset = "0x648E60", VA = "0x10649A60")]
		public decimal ToDecimal()
		{
			return 0m;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x649AB0", Offset = "0x648EB0", VA = "0x10649AB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011A")]
		private long data;
	}
}

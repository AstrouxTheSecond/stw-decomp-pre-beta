using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x2000061")]
	internal sealed class NameNode : ExpressionNode
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005B0")]
		[Address(RVA = "0x4D3300", Offset = "0x4D2700", VA = "0x104D3300")]
		internal NameNode(DataTable table, char[] text, int start, int pos)
		{
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005B1")]
		[Address(RVA = "0x4D32E0", Offset = "0x4D26E0", VA = "0x104D32E0")]
		internal NameNode(DataTable table, string name)
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0000392C File Offset: 0x00001B2C
		[Token(Token = "0x170000DC")]
		internal override bool IsSqlColumn
		{
			[Token(Token = "0x60005B2")]
			[Address(RVA = "0x4D3330", Offset = "0x4D2730", VA = "0x104D3330", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0x4D2CD0", Offset = "0x4D20D0", VA = "0x104D2CD0", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B4")]
		[Address(RVA = "0x4D2F30", Offset = "0x4D2330", VA = "0x104D2F30", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B5")]
		[Address(RVA = "0x4D2F70", Offset = "0x4D2370", VA = "0x104D2F70", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B6")]
		[Address(RVA = "0x4D2EE0", Offset = "0x4D22E0", VA = "0x104D2EE0", Slot = "8")]
		internal override object Eval(int[] records)
		{
			return null;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00003944 File Offset: 0x00001B44
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000395C File Offset: 0x00001B5C
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x4D30C0", Offset = "0x4D24C0", VA = "0x104D30C0", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00003974 File Offset: 0x00001B74
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0x4D3020", Offset = "0x4D2420", VA = "0x104D3020", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0000398C File Offset: 0x00001B8C
		[Token(Token = "0x60005BA")]
		[Address(RVA = "0x4D3070", Offset = "0x4D2470", VA = "0x104D3070", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000039A4 File Offset: 0x00001BA4
		[Token(Token = "0x60005BB")]
		[Address(RVA = "0x4D2E90", Offset = "0x4D2290", VA = "0x104D2E90", Slot = "14")]
		internal override bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x4D3110", Offset = "0x4D2510", VA = "0x104D3110")]
		internal static string ParseName(char[] text, int start, int pos)
		{
			return null;
		}

		// Token: 0x04000218 RID: 536
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000218")]
		internal string _name;

		// Token: 0x04000219 RID: 537
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000219")]
		internal bool _found;

		// Token: 0x0400021A RID: 538
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400021A")]
		internal DataColumn _column;
	}
}

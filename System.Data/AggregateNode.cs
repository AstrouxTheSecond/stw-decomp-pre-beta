using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200004B")]
	internal sealed class AggregateNode : ExpressionNode
	{
		// Token: 0x060004DB RID: 1243 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x7B65A0", Offset = "0x7B59A0", VA = "0x107B65A0")]
		internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName)
		{
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x7B6490", Offset = "0x7B5890", VA = "0x107B6490")]
		internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName, bool local, string relationName)
		{
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0x7B5E60", Offset = "0x7B5260", VA = "0x107B5E60", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x7B5D40", Offset = "0x7B5140", VA = "0x107B5D40")]
		internal static void Bind(DataRelation relation, List<DataColumn> list)
		{
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x251AE0", Offset = "0x250EE0", VA = "0x10251AE0", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0x7B61A0", Offset = "0x7B55A0", VA = "0x107B61A0", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x7B63F0", Offset = "0x7B57F0", VA = "0x107B63F0", Slot = "8")]
		internal override object Eval(int[] records)
		{
			return null;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0000338C File Offset: 0x0000158C
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000033A4 File Offset: 0x000015A4
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000033BC File Offset: 0x000015BC
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000033D4 File Offset: 0x000015D4
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x7B6480", Offset = "0x7B5880", VA = "0x107B6480", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000033EC File Offset: 0x000015EC
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x7B6150", Offset = "0x7B5550", VA = "0x107B6150", Slot = "14")]
		internal override bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x04000163 RID: 355
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000163")]
		private readonly AggregateType _type;

		// Token: 0x04000164 RID: 356
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000164")]
		private readonly Aggregate _aggregate;

		// Token: 0x04000165 RID: 357
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000165")]
		private readonly bool _local;

		// Token: 0x04000166 RID: 358
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000166")]
		private readonly string _relationName;

		// Token: 0x04000167 RID: 359
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000167")]
		private readonly string _columnName;

		// Token: 0x04000168 RID: 360
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000168")]
		private DataTable _childTable;

		// Token: 0x04000169 RID: 361
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000169")]
		private DataColumn _column;

		// Token: 0x0400016A RID: 362
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400016A")]
		private DataRelation _relation;
	}
}

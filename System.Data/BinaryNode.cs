using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200004C")]
	internal class BinaryNode : ExpressionNode
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x7BF520", Offset = "0x7BE920", VA = "0x107BF520")]
		internal BinaryNode(DataTable table, int op, ExpressionNode left, ExpressionNode right)
		{
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004E9")]
		[Address(RVA = "0x7B9980", Offset = "0x7B8D80", VA = "0x107B9980", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x251AE0", Offset = "0x250EE0", VA = "0x10251AE0", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x7BE540", Offset = "0x7BD940", VA = "0x107BE540", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x7BE4C0", Offset = "0x7BD8C0", VA = "0x107BE4C0", Slot = "8")]
		internal override object Eval(int[] recordNos)
		{
			return null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00003404 File Offset: 0x00001604
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x7BE930", Offset = "0x7BDD30", VA = "0x107BE930", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000341C File Offset: 0x0000161C
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x7BEA20", Offset = "0x7BDE20", VA = "0x107BEA20", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00003434 File Offset: 0x00001634
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x7BE890", Offset = "0x7BDC90", VA = "0x107BE890", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000344C File Offset: 0x0000164C
		[Token(Token = "0x60004F0")]
		[Address(RVA = "0x7BE8E0", Offset = "0x7BDCE0", VA = "0x107BE8E0", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00003464 File Offset: 0x00001664
		[Token(Token = "0x60004F1")]
		[Address(RVA = "0x7B99E0", Offset = "0x7B8DE0", VA = "0x107B99E0", Slot = "14")]
		internal override bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x7BEA70", Offset = "0x7BDE70", VA = "0x107BEA70", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x7BF3F0", Offset = "0x7BE7F0", VA = "0x107BF3F0")]
		internal void SetTypeMismatchError(int op, Type left, Type right)
		{
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x7BE4F0", Offset = "0x7BD8F0", VA = "0x107BE4F0")]
		private static object Eval(ExpressionNode expr, DataRow row, DataRowVersion version, int[] recordNos)
		{
			return null;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000347C File Offset: 0x0000167C
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x7B8B60", Offset = "0x7B7F60", VA = "0x107B8B60")]
		internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op)
		{
			return 0;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00003494 File Offset: 0x00001694
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x7B8B80", Offset = "0x7B7F80", VA = "0x107B8B80")]
		internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op, CompareInfo comparer)
		{
			return 0;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F7")]
		[Address(RVA = "0x7B9A50", Offset = "0x7B8E50", VA = "0x107B9A50")]
		private object EvalBinaryOp(int op, ExpressionNode left, ExpressionNode right, DataRow row, DataRowVersion version, int[] recordNos)
		{
			return null;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000034AC File Offset: 0x000016AC
		[Token(Token = "0x60004F8")]
		[Address(RVA = "0x7BE6F0", Offset = "0x7BDAF0", VA = "0x107BE6F0")]
		private BinaryNode.DataTypePrecedence GetPrecedence(StorageType storageType)
		{
			return BinaryNode.DataTypePrecedence.Error;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000034C4 File Offset: 0x000016C4
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0x7BE570", Offset = "0x7BD970", VA = "0x107BE570")]
		private static StorageType GetPrecedenceType(BinaryNode.DataTypePrecedence code)
		{
			return StorageType.Empty;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000034DC File Offset: 0x000016DC
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x7BE9D0", Offset = "0x7BDDD0", VA = "0x107BE9D0")]
		private bool IsMixed(StorageType left, StorageType right)
		{
			return default(bool);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000034F4 File Offset: 0x000016F4
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0x7BE980", Offset = "0x7BDD80", VA = "0x107BE980")]
		private bool IsMixedSql(StorageType left, StorageType right)
		{
			return default(bool);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000350C File Offset: 0x0000170C
		[Token(Token = "0x60004FC")]
		[Address(RVA = "0x7BF0B0", Offset = "0x7BE4B0", VA = "0x107BF0B0")]
		internal StorageType ResultType(StorageType left, StorageType right, bool lc, bool rc, int op)
		{
			return StorageType.Empty;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00003524 File Offset: 0x00001724
		[Token(Token = "0x60004FD")]
		[Address(RVA = "0x7BECB0", Offset = "0x7BE0B0", VA = "0x107BECB0")]
		internal StorageType ResultSqlType(StorageType left, StorageType right, bool lc, bool rc, int op)
		{
			return StorageType.Empty;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000353C File Offset: 0x0000173C
		[Token(Token = "0x60004FE")]
		[Address(RVA = "0x7BF440", Offset = "0x7BE840", VA = "0x107BF440")]
		private int SqlResultType(int typeCode)
		{
			return 0;
		}

		// Token: 0x0400016B RID: 363
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400016B")]
		internal int _op;

		// Token: 0x0400016C RID: 364
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400016C")]
		internal ExpressionNode _left;

		// Token: 0x0400016D RID: 365
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400016D")]
		internal ExpressionNode _right;

		// Token: 0x0200004D RID: 77
		[Token(Token = "0x200004D")]
		private enum DataTypePrecedence
		{
			// Token: 0x0400016F RID: 367
			[Token(Token = "0x400016F")]
			SqlDateTime = 25,
			// Token: 0x04000170 RID: 368
			[Token(Token = "0x4000170")]
			DateTimeOffset = 24,
			// Token: 0x04000171 RID: 369
			[Token(Token = "0x4000171")]
			DateTime = 23,
			// Token: 0x04000172 RID: 370
			[Token(Token = "0x4000172")]
			TimeSpan = 20,
			// Token: 0x04000173 RID: 371
			[Token(Token = "0x4000173")]
			SqlDouble = 19,
			// Token: 0x04000174 RID: 372
			[Token(Token = "0x4000174")]
			Double = 18,
			// Token: 0x04000175 RID: 373
			[Token(Token = "0x4000175")]
			SqlSingle = 17,
			// Token: 0x04000176 RID: 374
			[Token(Token = "0x4000176")]
			Single = 16,
			// Token: 0x04000177 RID: 375
			[Token(Token = "0x4000177")]
			SqlDecimal = 15,
			// Token: 0x04000178 RID: 376
			[Token(Token = "0x4000178")]
			Decimal = 14,
			// Token: 0x04000179 RID: 377
			[Token(Token = "0x4000179")]
			SqlMoney = 13,
			// Token: 0x0400017A RID: 378
			[Token(Token = "0x400017A")]
			UInt64 = 12,
			// Token: 0x0400017B RID: 379
			[Token(Token = "0x400017B")]
			SqlInt64 = 11,
			// Token: 0x0400017C RID: 380
			[Token(Token = "0x400017C")]
			Int64 = 10,
			// Token: 0x0400017D RID: 381
			[Token(Token = "0x400017D")]
			UInt32 = 9,
			// Token: 0x0400017E RID: 382
			[Token(Token = "0x400017E")]
			SqlInt32 = 8,
			// Token: 0x0400017F RID: 383
			[Token(Token = "0x400017F")]
			Int32 = 7,
			// Token: 0x04000180 RID: 384
			[Token(Token = "0x4000180")]
			UInt16 = 6,
			// Token: 0x04000181 RID: 385
			[Token(Token = "0x4000181")]
			SqlInt16 = 5,
			// Token: 0x04000182 RID: 386
			[Token(Token = "0x4000182")]
			Int16 = 4,
			// Token: 0x04000183 RID: 387
			[Token(Token = "0x4000183")]
			Byte = 3,
			// Token: 0x04000184 RID: 388
			[Token(Token = "0x4000184")]
			SqlByte = 2,
			// Token: 0x04000185 RID: 389
			[Token(Token = "0x4000185")]
			SByte = 1,
			// Token: 0x04000186 RID: 390
			[Token(Token = "0x4000186")]
			Error = 0,
			// Token: 0x04000187 RID: 391
			[Token(Token = "0x4000187")]
			SqlBoolean = -1,
			// Token: 0x04000188 RID: 392
			[Token(Token = "0x4000188")]
			Boolean = -2,
			// Token: 0x04000189 RID: 393
			[Token(Token = "0x4000189")]
			SqlGuid = -3,
			// Token: 0x0400018A RID: 394
			[Token(Token = "0x400018A")]
			SqlString = -4,
			// Token: 0x0400018B RID: 395
			[Token(Token = "0x400018B")]
			String = -5,
			// Token: 0x0400018C RID: 396
			[Token(Token = "0x400018C")]
			SqlXml = -6,
			// Token: 0x0400018D RID: 397
			[Token(Token = "0x400018D")]
			SqlChars = -7,
			// Token: 0x0400018E RID: 398
			[Token(Token = "0x400018E")]
			Char = -8,
			// Token: 0x0400018F RID: 399
			[Token(Token = "0x400018F")]
			SqlBytes = -9,
			// Token: 0x04000190 RID: 400
			[Token(Token = "0x4000190")]
			SqlBinary = -10
		}
	}
}

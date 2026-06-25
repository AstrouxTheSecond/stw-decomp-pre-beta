using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000054 RID: 84
	[Token(Token = "0x2000054")]
	internal sealed class ExpressionParser
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000537")]
		[Address(RVA = "0x77F920", Offset = "0x77ED20", VA = "0x1077F920")]
		internal ExpressionParser(DataTable table)
		{
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000538")]
		[Address(RVA = "0x77D5E0", Offset = "0x77C9E0", VA = "0x1077D5E0")]
		internal void LoadExpression(string data)
		{
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000539")]
		[Address(RVA = "0x77F580", Offset = "0x77E980", VA = "0x1077F580")]
		internal void StartScan()
		{
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053A")]
		[Address(RVA = "0x77D9E0", Offset = "0x77CDE0", VA = "0x1077D9E0")]
		internal ExpressionNode Parse()
		{
			return null;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053B")]
		[Address(RVA = "0x77D7A0", Offset = "0x77CBA0", VA = "0x1077D7A0")]
		private ExpressionNode ParseAggregateArgument(FunctionId aggregate)
		{
			return null;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053C")]
		[Address(RVA = "0x77D6C0", Offset = "0x77CAC0", VA = "0x1077D6C0")]
		private ExpressionNode NodePop()
		{
			return null;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x77D680", Offset = "0x77CA80", VA = "0x1077D680")]
		private ExpressionNode NodePeek()
		{
			return null;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x77D700", Offset = "0x77CB00", VA = "0x1077D700")]
		private void NodePush(ExpressionNode node)
		{
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x77D170", Offset = "0x77C570", VA = "0x1077D170")]
		private void BuildExpression(int pri)
		{
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x77D420", Offset = "0x77C820", VA = "0x1077D420")]
		internal void CheckToken(Tokens token)
		{
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00003794 File Offset: 0x00001994
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x77EFA0", Offset = "0x77E3A0", VA = "0x1077EFA0")]
		internal Tokens Scan()
		{
			return Tokens.None;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x77EA00", Offset = "0x77DE00", VA = "0x1077EA00")]
		private void ScanNumeric()
		{
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x77E8B0", Offset = "0x77DCB0", VA = "0x1077E8B0")]
		private void ScanName()
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x77E900", Offset = "0x77DD00", VA = "0x1077E900")]
		private void ScanName(char chEnd, char esc, string charsToEscape)
		{
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000545")]
		[Address(RVA = "0x77E790", Offset = "0x77DB90", VA = "0x1077E790")]
		private void ScanDate()
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void ScanBinaryConstant()
		{
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x77EB80", Offset = "0x77DF80", VA = "0x1077EB80")]
		private void ScanReserved()
		{
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000548")]
		[Address(RVA = "0x77EDE0", Offset = "0x77E1E0", VA = "0x1077EDE0")]
		private void ScanString(char escape)
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000549")]
		[Address(RVA = "0x77EED0", Offset = "0x77E2D0", VA = "0x1077EED0")]
		internal void ScanToken(Tokens token)
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600054A")]
		[Address(RVA = "0x77EF40", Offset = "0x77E340", VA = "0x1077EF40")]
		private void ScanWhite()
		{
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000037AC File Offset: 0x000019AC
		[Token(Token = "0x600054B")]
		[Address(RVA = "0x77D5C0", Offset = "0x77C9C0", VA = "0x1077D5C0")]
		private bool IsWhiteSpace(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000037C4 File Offset: 0x000019C4
		[Token(Token = "0x600054C")]
		[Address(RVA = "0x77D480", Offset = "0x77C880", VA = "0x1077D480")]
		private bool IsAlphaNumeric(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x000037DC File Offset: 0x000019DC
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x77D580", Offset = "0x77C980", VA = "0x1077D580")]
		private bool IsDigit(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000037F4 File Offset: 0x000019F4
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x77D510", Offset = "0x77C910", VA = "0x1077D510")]
		private bool IsAlpha(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x77F630", Offset = "0x77EA30", VA = "0x1077F630")]
		static ExpressionParser()
		{
		}

		// Token: 0x040001B3 RID: 435
		[Token(Token = "0x40001B3")]
		private static readonly ExpressionParser.ReservedWords[] s_reservedwords;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001B4")]
		private char _escape;

		// Token: 0x040001B5 RID: 437
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40001B5")]
		private char _decimalSeparator;

		// Token: 0x040001B6 RID: 438
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001B6")]
		private char _listSeparator;

		// Token: 0x040001B7 RID: 439
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x40001B7")]
		private char _exponentL;

		// Token: 0x040001B8 RID: 440
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001B8")]
		private char _exponentU;

		// Token: 0x040001B9 RID: 441
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001B9")]
		internal char[] _text;

		// Token: 0x040001BA RID: 442
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001BA")]
		internal int _pos;

		// Token: 0x040001BB RID: 443
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001BB")]
		internal int _start;

		// Token: 0x040001BC RID: 444
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001BC")]
		internal Tokens _token;

		// Token: 0x040001BD RID: 445
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001BD")]
		internal int _op;

		// Token: 0x040001BE RID: 446
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001BE")]
		internal OperatorInfo[] _ops;

		// Token: 0x040001BF RID: 447
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40001BF")]
		internal int _topOperator;

		// Token: 0x040001C0 RID: 448
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001C0")]
		internal int _topNode;

		// Token: 0x040001C1 RID: 449
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40001C1")]
		private readonly DataTable _table;

		// Token: 0x040001C2 RID: 450
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001C2")]
		internal ExpressionNode[] _nodeStack;

		// Token: 0x040001C3 RID: 451
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40001C3")]
		internal int _prevOperand;

		// Token: 0x040001C4 RID: 452
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40001C4")]
		internal ExpressionNode _expression;

		// Token: 0x02000055 RID: 85
		[Token(Token = "0x2000055")]
		private struct ReservedWords
		{
			// Token: 0x06000550 RID: 1360 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000550")]
			[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
			internal ReservedWords(string word, Tokens token, int op)
			{
			}

			// Token: 0x040001C5 RID: 453
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001C5")]
			internal readonly string _word;

			// Token: 0x040001C6 RID: 454
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40001C6")]
			internal readonly Tokens _token;

			// Token: 0x040001C7 RID: 455
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001C7")]
			internal readonly int _op;
		}
	}
}

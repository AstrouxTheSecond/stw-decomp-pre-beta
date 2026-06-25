using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000078 RID: 120
	[Token(Token = "0x2000078")]
	internal sealed class ExpressionStringBuilder : ExpressionVisitor
	{
		// Token: 0x0600038A RID: 906 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x9BD660", Offset = "0x9BCA60", VA = "0x109BD660")]
		private ExpressionStringBuilder()
		{
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x9BBA30", Offset = "0x9BAE30", VA = "0x109BBA30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x9BB810", Offset = "0x9BAC10", VA = "0x109BB810")]
		private int GetLabelId(LabelTarget label)
		{
			return 0;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x9BB810", Offset = "0x9BAC10", VA = "0x109BB810")]
		private int GetParamId(ParameterExpression p)
		{
			return 0;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x9BB750", Offset = "0x9BAB50", VA = "0x109BB750")]
		private int GetId(object o)
		{
			return 0;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x9BB9D0", Offset = "0x9BADD0", VA = "0x109BB9D0")]
		private void Out(string s)
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x9BBA00", Offset = "0x9BAE00", VA = "0x109BBA00")]
		private void Out(char c)
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000391")]
		[Address(RVA = "0x9BB6B0", Offset = "0x9BAAB0", VA = "0x109BB6B0")]
		internal static string ExpressionToString(Expression node)
		{
			return null;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x9BB570", Offset = "0x9BA970", VA = "0x109BB570")]
		internal static string CatchBlockToString(CatchBlock node)
		{
			return null;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x5D08D0", Offset = "0x5CFCD0", VA = "0x105D08D0")]
		private void VisitExpressions<T>(char open, ReadOnlyCollection<T> expressions, char close) where T : Expression
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x5D0920", Offset = "0x5CFD20", VA = "0x105D0920")]
		private void VisitExpressions<T>(char open, ReadOnlyCollection<T> expressions, char close, string seperator) where T : Expression
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x9BBA60", Offset = "0x9BAE60", VA = "0x109BBA60", Slot = "5")]
		protected internal override Expression VisitBinary(BinaryExpression node)
		{
			return null;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x9BD0A0", Offset = "0x9BC4A0", VA = "0x109BD0A0", Slot = "22")]
		protected internal override Expression VisitParameter(ParameterExpression node)
		{
			return null;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x5A19C0", Offset = "0x5A0DC0", VA = "0x105A19C0", Slot = "15")]
		protected internal override Expression VisitLambda<T>(Expression<T> node)
		{
			return null;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x9BC210", Offset = "0x9BB610", VA = "0x109BC210", Slot = "7")]
		protected internal override Expression VisitConditional(ConditionalExpression node)
		{
			return null;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x9BC300", Offset = "0x9BB700", VA = "0x109BC300", Slot = "8")]
		protected internal override Expression VisitConstant(ConstantExpression node)
		{
			return null;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x9BB910", Offset = "0x9BAD10", VA = "0x109BB910")]
		private void OutMember(Expression instance, MemberInfo member)
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x9BCBC0", Offset = "0x9BBFC0", VA = "0x109BCBC0", Slot = "17")]
		protected internal override Expression VisitMember(MemberExpression node)
		{
			return null;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x9BCA00", Offset = "0x9BBE00", VA = "0x109BCA00", Slot = "12")]
		protected internal override Expression VisitInvocation(InvocationExpression node)
		{
			return null;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x9BCCA0", Offset = "0x9BC0A0", VA = "0x109BCCA0", Slot = "19")]
		protected internal override Expression VisitMethodCall(MethodCallExpression node)
		{
			return null;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x9BCE40", Offset = "0x9BC240", VA = "0x109BCE40", Slot = "20")]
		protected internal override Expression VisitNewArray(NewArrayExpression node)
		{
			return null;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039F")]
		[Address(RVA = "0x9BCF40", Offset = "0x9BC340", VA = "0x109BCF40", Slot = "21")]
		protected internal override Expression VisitNew(NewExpression node)
		{
			return null;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0x9BD1D0", Offset = "0x9BC5D0", VA = "0x109BD1D0", Slot = "25")]
		protected internal override Expression VisitTypeBinary(TypeBinaryExpression node)
		{
			return null;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A1")]
		[Address(RVA = "0x9BD2D0", Offset = "0x9BC6D0", VA = "0x109BD2D0", Slot = "26")]
		protected internal override Expression VisitUnary(UnaryExpression node)
		{
			return null;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A2")]
		[Address(RVA = "0x9BBE70", Offset = "0x9BB270", VA = "0x109BBE70", Slot = "6")]
		protected internal override Expression VisitBlock(BlockExpression node)
		{
			return null;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0x9BC480", Offset = "0x9BB880", VA = "0x109BC480", Slot = "9")]
		protected internal override Expression VisitDefault(DefaultExpression node)
		{
			return null;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A4")]
		[Address(RVA = "0x9BCAF0", Offset = "0x9BBEF0", VA = "0x109BCAF0", Slot = "14")]
		protected internal override Expression VisitLabel(LabelExpression node)
		{
			return null;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A5")]
		[Address(RVA = "0x9BC720", Offset = "0x9BBB20", VA = "0x109BC720", Slot = "11")]
		protected internal override Expression VisitGoto(GotoExpression node)
		{
			return null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A6")]
		[Address(RVA = "0x9BCB70", Offset = "0x9BBF70", VA = "0x109BCB70", Slot = "16")]
		protected internal override Expression VisitLoop(LoopExpression node)
		{
			return null;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x9BC110", Offset = "0x9BB510", VA = "0x109BC110", Slot = "23")]
		protected override CatchBlock VisitCatchBlock(CatchBlock node)
		{
			return null;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A8")]
		[Address(RVA = "0x9BD180", Offset = "0x9BC580", VA = "0x109BD180", Slot = "24")]
		protected internal override Expression VisitTry(TryExpression node)
		{
			return null;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A9")]
		[Address(RVA = "0x9BC840", Offset = "0x9BBC40", VA = "0x109BC840", Slot = "18")]
		protected internal override Expression VisitIndex(IndexExpression node)
		{
			return null;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0x9BC530", Offset = "0x9BB930", VA = "0x109BC530", Slot = "10")]
		protected internal override Expression VisitExtension(Expression node)
		{
			return null;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x9BB610", Offset = "0x9BAA10", VA = "0x109BB610")]
		private void DumpLabel(LabelTarget target)
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0x9BB820", Offset = "0x9BAC20", VA = "0x109BB820")]
		private static bool IsBool(Expression node)
		{
			return default(bool);
		}

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E5")]
		private readonly StringBuilder _out;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000E6")]
		private Dictionary<object, int> _ids;
	}
}

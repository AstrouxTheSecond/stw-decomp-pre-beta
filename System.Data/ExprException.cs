using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200005B RID: 91
	[Token(Token = "0x200005B")]
	internal sealed class ExprException
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055B")]
		[Address(RVA = "0x77CDF0", Offset = "0x77C1F0", VA = "0x1077CDF0")]
		private static OverflowException _Overflow(string error)
		{
			return null;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055C")]
		[Address(RVA = "0x77CDA0", Offset = "0x77C1A0", VA = "0x1077CDA0")]
		private static InvalidExpressionException _Expr(string error)
		{
			return null;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055D")]
		[Address(RVA = "0x77CE40", Offset = "0x77C240", VA = "0x1077CE40")]
		private static SyntaxErrorException _Syntax(string error)
		{
			return null;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055E")]
		[Address(RVA = "0x77CD50", Offset = "0x77C150", VA = "0x1077CD50")]
		private static EvaluateException _Eval(string error)
		{
			return null;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055F")]
		[Address(RVA = "0x77CD00", Offset = "0x77C100", VA = "0x1077CD00")]
		private static EvaluateException _Eval(string error, Exception innerException)
		{
			return null;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000560")]
		[Address(RVA = "0x77C0F0", Offset = "0x77B4F0", VA = "0x1077C0F0")]
		public static Exception InvokeArgument()
		{
			return null;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000561")]
		[Address(RVA = "0x77C470", Offset = "0x77B870", VA = "0x1077C470")]
		public static Exception NYI(string moreinfo)
		{
			return null;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x77C2C0", Offset = "0x77B6C0", VA = "0x1077C2C0")]
		public static Exception MissingOperand(OperatorInfo before)
		{
			return null;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x77C380", Offset = "0x77B780", VA = "0x1077C380")]
		public static Exception MissingOperator(string token)
		{
			return null;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x77C7D0", Offset = "0x77BBD0", VA = "0x1077C7D0")]
		public static Exception TypeMismatch(string expr)
		{
			return null;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x77BAD0", Offset = "0x77AED0", VA = "0x1077BAD0")]
		public static Exception FunctionArgumentOutOfRange(string arg, string func)
		{
			return null;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000566")]
		[Address(RVA = "0x77B8E0", Offset = "0x77ACE0", VA = "0x1077B8E0")]
		public static Exception ExpressionTooComplex()
		{
			return null;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000567")]
		[Address(RVA = "0x77C850", Offset = "0x77BC50", VA = "0x1077C850")]
		public static Exception UnboundName(string name)
		{
			return null;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000568")]
		[Address(RVA = "0x77BF80", Offset = "0x77B380", VA = "0x1077BF80")]
		public static Exception InvalidString(string str)
		{
			return null;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000569")]
		[Address(RVA = "0x77C8D0", Offset = "0x77BCD0", VA = "0x1077C8D0")]
		public static Exception UndefinedFunction(string name)
		{
			return null;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x77C600", Offset = "0x77BA00", VA = "0x1077C600")]
		public static Exception SyntaxError()
		{
			return null;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056B")]
		[Address(RVA = "0x77BA50", Offset = "0x77AE50", VA = "0x1077BA50")]
		public static Exception FunctionArgumentCount(string name)
		{
			return null;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056C")]
		[Address(RVA = "0x77C400", Offset = "0x77B800", VA = "0x1077C400")]
		public static Exception MissingRightParen()
		{
			return null;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056D")]
		[Address(RVA = "0x77C950", Offset = "0x77BD50", VA = "0x1077C950")]
		public static Exception UnknownToken(string token, int position)
		{
			return null;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056E")]
		[Address(RVA = "0x77CA00", Offset = "0x77BE00", VA = "0x1077CA00")]
		public static Exception UnknownToken(Tokens tokExpected, Tokens tokCurr, int position)
		{
			return null;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x77B6F0", Offset = "0x77AAF0", VA = "0x1077B6F0")]
		public static Exception DatatypeConvertion(Type type1, Type type2)
		{
			return null;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000570")]
		[Address(RVA = "0x77B7B0", Offset = "0x77ABB0", VA = "0x1077B7B0")]
		public static Exception DatavalueConvertion(object value, Type type, Exception innerException)
		{
			return null;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x77BE80", Offset = "0x77B280", VA = "0x1077BE80")]
		public static Exception InvalidName(string name)
		{
			return null;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x77BC30", Offset = "0x77B030", VA = "0x1077BC30")]
		public static Exception InvalidDate(string date)
		{
			return null;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000573")]
		[Address(RVA = "0x77C4F0", Offset = "0x77B8F0", VA = "0x1077C4F0")]
		public static Exception NonConstantArgument()
		{
			return null;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000574")]
		[Address(RVA = "0x77BF00", Offset = "0x77B300", VA = "0x1077BF00")]
		public static Exception InvalidPattern(string pat)
		{
			return null;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000575")]
		[Address(RVA = "0x77BBC0", Offset = "0x77AFC0", VA = "0x1077BBC0")]
		public static Exception InWithoutParentheses()
		{
			return null;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000576")]
		[Address(RVA = "0x77BB50", Offset = "0x77AF50", VA = "0x1077BB50")]
		public static Exception InWithoutList()
		{
			return null;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000577")]
		[Address(RVA = "0x77BD20", Offset = "0x77B120", VA = "0x1077BD20")]
		public static Exception InvalidIsSyntax()
		{
			return null;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000578")]
		[Address(RVA = "0x77C560", Offset = "0x77B960", VA = "0x1077C560")]
		public static Exception Overflow(Type type)
		{
			return null;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x77B510", Offset = "0x77A910", VA = "0x1077B510")]
		public static Exception ArgumentType(string function, int arg, Type type)
		{
			return null;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057A")]
		[Address(RVA = "0x77B460", Offset = "0x77A860", VA = "0x1077B460")]
		public static Exception ArgumentTypeInteger(string function, int arg)
		{
			return null;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057B")]
		[Address(RVA = "0x77C6E0", Offset = "0x77BAE0", VA = "0x1077C6E0")]
		public static Exception TypeMismatchInBinop(int op, Type type1, Type type2)
		{
			return null;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x77B370", Offset = "0x77A770", VA = "0x1077B370")]
		public static Exception AmbiguousBinop(int op, Type type1, Type type2)
		{
			return null;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x77CC50", Offset = "0x77C050", VA = "0x1077CC50")]
		public static Exception UnsupportedOperator(int op)
		{
			return null;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057E")]
		[Address(RVA = "0x77BE00", Offset = "0x77B200", VA = "0x1077BE00")]
		public static Exception InvalidNameBracketing(string name)
		{
			return null;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x77C240", Offset = "0x77B640", VA = "0x1077C240")]
		public static Exception MissingOperandBefore(string op)
		{
			return null;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000580")]
		[Address(RVA = "0x77C670", Offset = "0x77BA70", VA = "0x1077C670")]
		public static Exception TooManyRightParentheses()
		{
			return null;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000581")]
		[Address(RVA = "0x77CB30", Offset = "0x77BF30", VA = "0x1077CB30")]
		public static Exception UnresolvedRelation(string name, string expr)
		{
			return null;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000582")]
		[Address(RVA = "0x77B5F0", Offset = "0x77A9F0", VA = "0x1077B5F0")]
		internal static EvaluateException BindFailure(string relationName)
		{
			return null;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000583")]
		[Address(RVA = "0x77B280", Offset = "0x77A680", VA = "0x1077B280")]
		public static Exception AggregateArgument()
		{
			return null;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000584")]
		[Address(RVA = "0x77B2F0", Offset = "0x77A6F0", VA = "0x1077B2F0")]
		public static Exception AggregateUnbound(string expr)
		{
			return null;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x77B870", Offset = "0x77AC70", VA = "0x1077B870")]
		public static Exception EvalNoContext()
		{
			return null;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x77B950", Offset = "0x77AD50", VA = "0x1077B950")]
		public static Exception ExpressionUnbound(string expr)
		{
			return null;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000587")]
		[Address(RVA = "0x77B670", Offset = "0x77AA70", VA = "0x1077B670")]
		public static Exception ComputeNotAggregate(string expr)
		{
			return null;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000588")]
		[Address(RVA = "0x77B9D0", Offset = "0x77ADD0", VA = "0x1077B9D0")]
		public static Exception FilterConvertion(string expr)
		{
			return null;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000589")]
		[Address(RVA = "0x77C160", Offset = "0x77B560", VA = "0x1077C160")]
		public static Exception LookupArgument()
		{
			return null;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058A")]
		[Address(RVA = "0x77C070", Offset = "0x77B470", VA = "0x1077C070")]
		public static Exception InvalidType(string typeName)
		{
			return null;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058B")]
		[Address(RVA = "0x77BCB0", Offset = "0x77B0B0", VA = "0x1077BCB0")]
		public static Exception InvalidHoursArgument()
		{
			return null;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058C")]
		[Address(RVA = "0x77BD90", Offset = "0x77B190", VA = "0x1077BD90")]
		public static Exception InvalidMinutesArgument()
		{
			return null;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058D")]
		[Address(RVA = "0x77C000", Offset = "0x77B400", VA = "0x1077C000")]
		public static Exception InvalidTimeZoneRange()
		{
			return null;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058E")]
		[Address(RVA = "0x77C1D0", Offset = "0x77B5D0", VA = "0x1077C1D0")]
		public static Exception MismatchKindandTimeSpan()
		{
			return null;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x77CBB0", Offset = "0x77BFB0", VA = "0x1077CBB0")]
		public static Exception UnsupportedDataType(Type type)
		{
			return null;
		}
	}
}

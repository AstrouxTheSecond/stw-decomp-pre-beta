using System;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	internal static class ADP
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x7B58A0", Offset = "0x7B4CA0", VA = "0x107B58A0")]
		private static void TraceException(string trace, Exception e)
		{
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x7B5740", Offset = "0x7B4B40", VA = "0x107B5740")]
		internal static void TraceExceptionAsReturnValue(Exception e)
		{
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A31")]
		[Address(RVA = "0x7B57F0", Offset = "0x7B4BF0", VA = "0x107B57F0")]
		internal static void TraceExceptionWithoutRethrow(Exception e)
		{
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A32")]
		[Address(RVA = "0x7B4E80", Offset = "0x7B4280", VA = "0x107B4E80")]
		internal static ArgumentException Argument(string error)
		{
			return null;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A33")]
		[Address(RVA = "0x7B4E10", Offset = "0x7B4210", VA = "0x107B4E10")]
		internal static ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName)
		{
			return null;
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x7B4DA0", Offset = "0x7B41A0", VA = "0x107B4DA0")]
		internal static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string parameterName)
		{
			return null;
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x7B5130", Offset = "0x7B4530", VA = "0x107B5130")]
		internal static InvalidOperationException InvalidOperation(string error)
		{
			return null;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A36")]
		[Address(RVA = "0x7B56D0", Offset = "0x7B4AD0", VA = "0x107B56D0")]
		internal static NotSupportedException NotSupported(string error)
		{
			return null;
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x000067DC File Offset: 0x000049DC
		[Token(Token = "0x6000A37")]
		[Address(RVA = "0x7B5290", Offset = "0x7B4690", VA = "0x107B5290")]
		internal static bool IsCatchableExceptionType(Exception e)
		{
			return default(bool);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000067F4 File Offset: 0x000049F4
		[Token(Token = "0x6000A38")]
		[Address(RVA = "0x7B54D0", Offset = "0x7B48D0", VA = "0x107B54D0")]
		internal static bool IsCatchableOrSecurityExceptionType(Exception e)
		{
			return default(bool);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A39")]
		[Address(RVA = "0x7B4F80", Offset = "0x7B4380", VA = "0x107B4F80")]
		internal static ArgumentOutOfRangeException InvalidEnumerationValue(Type type, int value)
		{
			return null;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3A")]
		[Address(RVA = "0x7B5230", Offset = "0x7B4630", VA = "0x107B5230")]
		internal static Exception InvalidSeekOrigin(string parameterName)
		{
			return null;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3B")]
		[Address(RVA = "0x7B4EF0", Offset = "0x7B42F0", VA = "0x107B4EF0")]
		internal static ArgumentOutOfRangeException InvalidAcceptRejectRule(AcceptRejectRule value)
		{
			return null;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3C")]
		[Address(RVA = "0x7B50A0", Offset = "0x7B44A0", VA = "0x107B50A0")]
		internal static ArgumentOutOfRangeException InvalidMissingSchemaAction(MissingSchemaAction value)
		{
			return null;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3D")]
		[Address(RVA = "0x7B51A0", Offset = "0x7B45A0", VA = "0x107B51A0")]
		internal static ArgumentOutOfRangeException InvalidRule(Rule value)
		{
			return null;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3E")]
		[Address(RVA = "0x7B5910", Offset = "0x7B4D10", VA = "0x107B5910")]
		internal static Exception WrongType(Type got, Type expected)
		{
			return null;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A3F")]
		[Address(RVA = "0x7B5A60", Offset = "0x7B4E60", VA = "0x107B5A60")]
		static ADP()
		{
		}

		// Token: 0x040003FC RID: 1020
		[Token(Token = "0x40003FC")]
		private static readonly Type s_stackOverflowType;

		// Token: 0x040003FD RID: 1021
		[Token(Token = "0x40003FD")]
		private static readonly Type s_outOfMemoryType;

		// Token: 0x040003FE RID: 1022
		[Token(Token = "0x40003FE")]
		private static readonly Type s_threadAbortType;

		// Token: 0x040003FF RID: 1023
		[Token(Token = "0x40003FF")]
		private static readonly Type s_nullReferenceType;

		// Token: 0x04000400 RID: 1024
		[Token(Token = "0x4000400")]
		private static readonly Type s_accessViolationType;

		// Token: 0x04000401 RID: 1025
		[Token(Token = "0x4000401")]
		private static readonly Type s_securityType;

		// Token: 0x04000402 RID: 1026
		[Token(Token = "0x4000402")]
		internal static readonly bool IsWindowsNT;

		// Token: 0x04000403 RID: 1027
		[Token(Token = "0x4000403")]
		internal static readonly bool IsPlatformNT5;

		// Token: 0x04000404 RID: 1028
		[Token(Token = "0x4000404")]
		internal static readonly string StrEmpty;

		// Token: 0x04000405 RID: 1029
		[Token(Token = "0x4000405")]
		internal static readonly string[] AzureSqlServerEndpoints;

		// Token: 0x04000406 RID: 1030
		[Token(Token = "0x4000406")]
		internal static readonly IntPtr PtrZero;

		// Token: 0x04000407 RID: 1031
		[Token(Token = "0x4000407")]
		internal static readonly int PtrSize;
	}
}

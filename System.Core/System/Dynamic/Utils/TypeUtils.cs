using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x02000264 RID: 612
	[Token(Token = "0x2000264")]
	internal static class TypeUtils
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA8")]
		[Address(RVA = "0x472BE0", Offset = "0x471FE0", VA = "0x10472BE0")]
		public static Type GetNonNullableType(this Type type)
		{
			return null;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA9")]
		[Address(RVA = "0x472C80", Offset = "0x472080", VA = "0x10472C80")]
		public static Type GetNullableType(this Type type)
		{
			return null;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x000062B8 File Offset: 0x000044B8
		[Token(Token = "0x6000BAA")]
		[Address(RVA = "0x4747E0", Offset = "0x473BE0", VA = "0x104747E0")]
		public static bool IsNullableType(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000062D0 File Offset: 0x000044D0
		[Token(Token = "0x6000BAB")]
		[Address(RVA = "0x4747A0", Offset = "0x473BA0", VA = "0x104747A0")]
		public static bool IsNullableOrReferenceType(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000062E8 File Offset: 0x000044E8
		[Token(Token = "0x6000BAC")]
		[Address(RVA = "0x4737A0", Offset = "0x472BA0", VA = "0x104737A0")]
		public static bool IsBool(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00006300 File Offset: 0x00004500
		[Token(Token = "0x6000BAD")]
		[Address(RVA = "0x4748B0", Offset = "0x473CB0", VA = "0x104748B0")]
		public static bool IsNumeric(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00006318 File Offset: 0x00004518
		[Token(Token = "0x6000BAE")]
		[Address(RVA = "0x4742F0", Offset = "0x4736F0", VA = "0x104742F0")]
		public static bool IsInteger(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00006330 File Offset: 0x00004530
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0x473690", Offset = "0x472A90", VA = "0x10473690")]
		public static bool IsArithmetic(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00006348 File Offset: 0x00004548
		[Token(Token = "0x6000BB0")]
		[Address(RVA = "0x474A60", Offset = "0x473E60", VA = "0x10474A60")]
		public static bool IsUnsignedInt(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00006360 File Offset: 0x00004560
		[Token(Token = "0x6000BB1")]
		[Address(RVA = "0x4741D0", Offset = "0x4735D0", VA = "0x104741D0")]
		public static bool IsIntegerOrBool(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00006378 File Offset: 0x00004578
		[Token(Token = "0x6000BB2")]
		[Address(RVA = "0x474880", Offset = "0x473C80", VA = "0x10474880")]
		public static bool IsNumericOrBool(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00006390 File Offset: 0x00004590
		[Token(Token = "0x6000BB3")]
		[Address(RVA = "0x474B90", Offset = "0x473F90", VA = "0x10474B90")]
		public static bool IsValidInstanceType(MemberInfo member, Type instanceType)
		{
			return default(bool);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000063A8 File Offset: 0x000045A8
		[Token(Token = "0x6000BB4")]
		[Address(RVA = "0x473130", Offset = "0x472530", VA = "0x10473130")]
		public static bool HasIdentityPrimitiveOrNullableConversionTo(this Type source, Type dest)
		{
			return default(bool);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000063C0 File Offset: 0x000045C0
		[Token(Token = "0x6000BB5")]
		[Address(RVA = "0x473390", Offset = "0x472790", VA = "0x10473390")]
		public static bool HasReferenceConversionTo(this Type source, Type dest)
		{
			return default(bool);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000063D8 File Offset: 0x000045D8
		[Token(Token = "0x6000BB6")]
		[Address(RVA = "0x473990", Offset = "0x472D90", VA = "0x10473990")]
		private static bool IsCovariant(Type t)
		{
			return default(bool);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000063F0 File Offset: 0x000045F0
		[Token(Token = "0x6000BB7")]
		[Address(RVA = "0x473850", Offset = "0x472C50", VA = "0x10473850")]
		private static bool IsContravariant(Type t)
		{
			return default(bool);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00006408 File Offset: 0x00004608
		[Token(Token = "0x6000BB8")]
		[Address(RVA = "0x474400", Offset = "0x473800", VA = "0x10474400")]
		private static bool IsInvariant(Type t)
		{
			return default(bool);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00006420 File Offset: 0x00004620
		[Token(Token = "0x6000BB9")]
		[Address(RVA = "0x4739C0", Offset = "0x472DC0", VA = "0x104739C0")]
		private static bool IsDelegate(Type t)
		{
			return default(bool);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00006438 File Offset: 0x00004638
		[Token(Token = "0x6000BBA")]
		[Address(RVA = "0x474430", Offset = "0x473830", VA = "0x10474430")]
		public static bool IsLegalExplicitVariantDelegateConversion(Type source, Type dest)
		{
			return default(bool);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00006450 File Offset: 0x00004650
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0x473880", Offset = "0x472C80", VA = "0x10473880")]
		public static bool IsConvertible(this Type type)
		{
			return default(bool);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00006468 File Offset: 0x00004668
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0x473600", Offset = "0x472A00", VA = "0x10473600")]
		public static bool HasReferenceEquality(Type left, Type right)
		{
			return default(bool);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00006480 File Offset: 0x00004680
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0x472F40", Offset = "0x472340", VA = "0x10472F40")]
		public static bool HasBuiltInEqualityOperator(Type left, Type right)
		{
			return default(bool);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00006498 File Offset: 0x00004698
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0x473DF0", Offset = "0x4731F0", VA = "0x10473DF0")]
		public static bool IsImplicitlyConvertibleTo(this Type source, Type destination)
		{
			return default(bool);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x472D80", Offset = "0x472180", VA = "0x10472D80")]
		public static MethodInfo GetUserDefinedCoercionMethod(Type convertFrom, Type convertToType)
		{
			return null;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC0")]
		[Address(RVA = "0x4725F0", Offset = "0x4719F0", VA = "0x104725F0")]
		private static MethodInfo FindConversionOperator(MethodInfo[] methods, Type typeFrom, Type typeTo)
		{
			return null;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x000064B0 File Offset: 0x000046B0
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0x473C20", Offset = "0x473020", VA = "0x10473C20")]
		private static bool IsImplicitNumericConversion(Type source, Type destination)
		{
			return default(bool);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000064C8 File Offset: 0x000046C8
		[Token(Token = "0x6000BC2")]
		[Address(RVA = "0x473DC0", Offset = "0x4731C0", VA = "0x10473DC0")]
		private static bool IsImplicitReferenceConversion(Type source, Type destination)
		{
			return default(bool);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000064E0 File Offset: 0x000046E0
		[Token(Token = "0x6000BC3")]
		[Address(RVA = "0x473A40", Offset = "0x472E40", VA = "0x10473A40")]
		private static bool IsImplicitBoxingConversion(Type source, Type destination)
		{
			return default(bool);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x000064F8 File Offset: 0x000046F8
		[Token(Token = "0x6000BC4")]
		[Address(RVA = "0x473B60", Offset = "0x472F60", VA = "0x10473B60")]
		private static bool IsImplicitNullableConversion(Type source, Type destination)
		{
			return default(bool);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0x472740", Offset = "0x471B40", VA = "0x10472740")]
		public static Type FindGenericType(Type definition, Type type)
		{
			return null;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0x4729E0", Offset = "0x471DE0", VA = "0x104729E0")]
		public static MethodInfo GetBooleanOperator(Type type, string name)
		{
			return null;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0x472C40", Offset = "0x472040", VA = "0x10472C40")]
		public static Type GetNonRefType(this Type type)
		{
			return null;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00006510 File Offset: 0x00004710
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0x472360", Offset = "0x471760", VA = "0x10472360")]
		public static bool AreEquivalent(Type t1, Type t2)
		{
			return default(bool);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00006528 File Offset: 0x00004728
		[Token(Token = "0x6000BC9")]
		[Address(RVA = "0x4723E0", Offset = "0x4717E0", VA = "0x104723E0")]
		public static bool AreReferenceAssignable(Type dest, Type src)
		{
			return default(bool);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00006540 File Offset: 0x00004740
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0x4749C0", Offset = "0x473DC0", VA = "0x104749C0")]
		public static bool IsSameOrSubclass(Type type, Type subType)
		{
			return default(bool);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCB")]
		[Address(RVA = "0x475000", Offset = "0x474400", VA = "0x10475000")]
		public static void ValidateType(Type type, string paramName)
		{
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCC")]
		[Address(RVA = "0x475170", Offset = "0x474570", VA = "0x10475170")]
		public static void ValidateType(Type type, string paramName, bool allowByRef, bool allowPointer)
		{
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00006558 File Offset: 0x00004758
		[Token(Token = "0x6000BCD")]
		[Address(RVA = "0x4750A0", Offset = "0x4744A0", VA = "0x104750A0")]
		public static bool ValidateType(Type type, string paramName, int index)
		{
			return default(bool);
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000268")]
		private static Assembly MsCorLib
		{
			[Token(Token = "0x6000BCE")]
			[Address(RVA = "0x475220", Offset = "0x474620", VA = "0x10475220")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00006570 File Offset: 0x00004770
		[Token(Token = "0x6000BCF")]
		[Address(RVA = "0x4724B0", Offset = "0x4718B0", VA = "0x104724B0")]
		public static bool CanCache(this Type t)
		{
			return default(bool);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0x472B90", Offset = "0x471F90", VA = "0x10472B90")]
		public static MethodInfo GetInvokeMethod(this Type delegateType)
		{
			return null;
		}

		// Token: 0x0400042B RID: 1067
		[Token(Token = "0x400042B")]
		private static Assembly s_mscorlib;
	}
}

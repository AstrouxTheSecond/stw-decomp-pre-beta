using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	internal class AndroidReflection
	{
		// Token: 0x0600002B RID: 43 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x10049F0", Offset = "0x1003DF0", VA = "0x110049F0")]
		public static bool IsPrimitive(Type t)
		{
			return default(bool);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1039B50", Offset = "0x1038F50", VA = "0x11039B50")]
		public static bool IsAssignableFrom(Type t, Type from)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x1039A50", Offset = "0x1038E50", VA = "0x11039A50")]
		private static IntPtr GetStaticMethodID(string clazz, string methodName, string signature)
		{
			return 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x10396D0", Offset = "0x1038AD0", VA = "0x110396D0")]
		private static IntPtr GetMethodID(string clazz, string methodName, string signature)
		{
			return 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x1039510", Offset = "0x1038910", VA = "0x11039510")]
		public static IntPtr GetConstructorMember(IntPtr jclass, string signature)
		{
			return 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x10397D0", Offset = "0x1038BD0", VA = "0x110397D0")]
		public static IntPtr GetMethodMember(IntPtr jclass, string methodName, string signature, bool isStatic)
		{
			return 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1039B80", Offset = "0x1038F80", VA = "0x11039B80")]
		public static IntPtr NewProxyInstance(IntPtr delegateHandle, IntPtr interfaze)
		{
			return 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x1039C40", Offset = "0x1039040", VA = "0x11039C40")]
		public static void SetNativeExceptionOnProxy(IntPtr proxy, Exception e, bool methodNotFound)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1039D40", Offset = "0x1039140", VA = "0x11039D40")]
		static AndroidReflection()
		{
		}

		// Token: 0x0400000C RID: 12
		[Token(Token = "0x400000C")]
		private static readonly GlobalJavaObjectRef s_ReflectionHelperClass;

		// Token: 0x0400000D RID: 13
		[Token(Token = "0x400000D")]
		private static readonly IntPtr s_ReflectionHelperGetConstructorID;

		// Token: 0x0400000E RID: 14
		[Token(Token = "0x400000E")]
		private static readonly IntPtr s_ReflectionHelperGetMethodID;

		// Token: 0x0400000F RID: 15
		[Token(Token = "0x400000F")]
		private static readonly IntPtr s_ReflectionHelperGetFieldID;

		// Token: 0x04000010 RID: 16
		[Token(Token = "0x4000010")]
		private static readonly IntPtr s_ReflectionHelperGetFieldSignature;

		// Token: 0x04000011 RID: 17
		[Token(Token = "0x4000011")]
		private static readonly IntPtr s_ReflectionHelperNewProxyInstance;

		// Token: 0x04000012 RID: 18
		[Token(Token = "0x4000012")]
		private static readonly IntPtr s_ReflectionHelperSetNativeExceptionOnProxy;

		// Token: 0x04000013 RID: 19
		[Token(Token = "0x4000013")]
		private static readonly IntPtr s_FieldGetDeclaringClass;
	}
}

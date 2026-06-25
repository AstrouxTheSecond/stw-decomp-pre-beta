using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000072 RID: 114
	[Token(Token = "0x2000072")]
	internal static class SecurityUtils
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private static void DemandReflectionAccess(Type type)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private static void DemandGrantSet(Assembly assembly)
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x94B780", Offset = "0x94AB80", VA = "0x1094B780")]
		private static bool HasReflectionPermission(Type type)
		{
			return default(bool);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x94BB20", Offset = "0x94AF20", VA = "0x1094BB20")]
		internal static object SecureCreateInstance(Type type)
		{
			return null;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x94BB60", Offset = "0x94AF60", VA = "0x1094BB60")]
		internal static object SecureCreateInstance(Type type, object[] args, bool allowNonPublic)
		{
			return null;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x94BB40", Offset = "0x94AF40", VA = "0x1094BB40")]
		internal static object SecureCreateInstance(Type type, object[] args)
		{
			return null;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x94B8D0", Offset = "0x94ACD0", VA = "0x1094B8D0")]
		internal static object SecureConstructorInvoke(Type type, Type[] argTypes, object[] args, bool allowNonPublic)
		{
			return null;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x94B9F0", Offset = "0x94ADF0", VA = "0x1094B9F0")]
		internal static object SecureConstructorInvoke(Type type, Type[] argTypes, object[] args, bool allowNonPublic, BindingFlags extraFlags)
		{
			return null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000027F0 File Offset: 0x000009F0
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x94B6F0", Offset = "0x94AAF0", VA = "0x1094B6F0")]
		private static bool GenericArgumentsAreVisible(MethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x94B7C0", Offset = "0x94ABC0", VA = "0x1094B7C0")]
		internal static object MethodInfoInvoke(MethodInfo method, object target, object[] args)
		{
			return null;
		}
	}
}

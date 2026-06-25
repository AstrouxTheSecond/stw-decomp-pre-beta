using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000248 RID: 584
	[Token(Token = "0x2000248")]
	internal struct MonoMethodInfo
	{
		// Token: 0x0600143D RID: 5181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600143D")]
		[Address(RVA = "0xB04C50", Offset = "0xB04050", VA = "0x10B04C50")]
		private static void get_method_info(IntPtr handle, out MonoMethodInfo info)
		{
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x0000ED90 File Offset: 0x0000CF90
		[Token(Token = "0x600143E")]
		[Address(RVA = "0xB04B30", Offset = "0xB03F30", VA = "0x10B04B30")]
		private static int get_method_attributes(IntPtr handle)
		{
			return 0;
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0000EDA8 File Offset: 0x0000CFA8
		[Token(Token = "0x600143F")]
		[Address(RVA = "0xB04BD0", Offset = "0xB03FD0", VA = "0x10B04BD0")]
		internal static MonoMethodInfo GetMethodInfo(IntPtr handle)
		{
			return default(MonoMethodInfo);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001440")]
		[Address(RVA = "0xB04B70", Offset = "0xB03F70", VA = "0x10B04B70")]
		internal static Type GetDeclaringType(IntPtr handle)
		{
			return null;
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001441")]
		[Address(RVA = "0xB04C20", Offset = "0xB04020", VA = "0x10B04C20")]
		internal static Type GetReturnType(IntPtr handle)
		{
			return null;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0000EDC0 File Offset: 0x0000CFC0
		[Token(Token = "0x6001442")]
		[Address(RVA = "0xB04B30", Offset = "0xB03F30", VA = "0x10B04B30")]
		internal static MethodAttributes GetAttributes(IntPtr handle)
		{
			return MethodAttributes.PrivateScope;
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
		[Token(Token = "0x6001443")]
		[Address(RVA = "0xB04B40", Offset = "0xB03F40", VA = "0x10B04B40")]
		internal static CallingConventions GetCallingConvention(IntPtr handle)
		{
			return (CallingConventions)0;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0000EDF0 File Offset: 0x0000CFF0
		[Token(Token = "0x6001444")]
		[Address(RVA = "0xB04BA0", Offset = "0xB03FA0", VA = "0x10B04BA0")]
		internal static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle)
		{
			return MethodImplAttributes.IL;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001445")]
		[Address(RVA = "0xB04C00", Offset = "0xB04000", VA = "0x10B04C00")]
		private static ParameterInfo[] get_parameter_info(IntPtr handle, MemberInfo member)
		{
			return null;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001446")]
		[Address(RVA = "0xB04C00", Offset = "0xB04000", VA = "0x10B04C00")]
		internal static ParameterInfo[] GetParametersInfo(IntPtr handle, MemberInfo member)
		{
			return null;
		}

		// Token: 0x04000B2C RID: 2860
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B2C")]
		private Type parent;

		// Token: 0x04000B2D RID: 2861
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000B2D")]
		private Type ret;

		// Token: 0x04000B2E RID: 2862
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B2E")]
		internal MethodAttributes attrs;

		// Token: 0x04000B2F RID: 2863
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B2F")]
		internal MethodImplAttributes iattrs;

		// Token: 0x04000B30 RID: 2864
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B30")]
		private CallingConventions callconv;
	}
}

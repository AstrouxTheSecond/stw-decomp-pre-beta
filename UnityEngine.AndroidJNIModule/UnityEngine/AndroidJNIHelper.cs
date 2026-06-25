using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x6990", Offset = "0x5D90")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x6990", Offset = "0x5D90")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x6990", Offset = "0x5D90")]
	public static class AndroidJNIHelper
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x1034600", Offset = "0x1033A00", VA = "0x11034600")]
		public static IntPtr GetConstructorID(IntPtr javaClass, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")] string signature)
		{
			return 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x1034610", Offset = "0x1033A10", VA = "0x11034610")]
		public static IntPtr GetMethodID(IntPtr javaClass, string methodName, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")] string signature, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool isStatic)
		{
			return 0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x1034360", Offset = "0x1033760", VA = "0x11034360")]
		public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable)
		{
			return 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x1034160", Offset = "0x1033560", VA = "0x11034160")]
		public static IntPtr CreateJavaProxy(AndroidJavaProxy proxy)
		{
			return 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x1034150", Offset = "0x1033550", VA = "0x11034150")]
		public static jvalue[] CreateJNIArgArray(object[] args)
		{
			return null;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x1034460", Offset = "0x1033860", VA = "0x11034460")]
		public static void DeleteJNIArgArray(object[] args, jvalue[] jniArgs)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x1034530", Offset = "0x1033930", VA = "0x11034530")]
		public static IntPtr GetConstructorID(IntPtr jclass, object[] args)
		{
			return 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x5A1E30", Offset = "0x5A1230", VA = "0x105A1E30")]
		public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array)
		{
			return null;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x5973E0", Offset = "0x5967E0", VA = "0x105973E0")]
		public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic)
		{
			return 0;
		}
	}
}

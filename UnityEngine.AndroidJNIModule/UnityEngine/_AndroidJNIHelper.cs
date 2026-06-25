using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[UsedByNativeCode]
	internal sealed class _AndroidJNIHelper
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x103B820", Offset = "0x103AC20", VA = "0x1103B820")]
		public static IntPtr CreateJavaProxy(IntPtr delegateHandle, AndroidJavaProxy proxy)
		{
			return 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1034360", Offset = "0x1033760", VA = "0x11034360")]
		public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable)
		{
			return 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x103C870", Offset = "0x103BC70", VA = "0x1103C870")]
		[RequiredByNativeCode]
		public static IntPtr InvokeJavaProxyMethod(AndroidJavaProxy proxy, IntPtr jmethodName, IntPtr jargs)
		{
			return 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x103B260", Offset = "0x103A660", VA = "0x1103B260")]
		public static jvalue[] CreateJNIArgArray(object[] args)
		{
			return null;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x103CB50", Offset = "0x103BF50", VA = "0x1103CB50")]
		public static object UnboxArray(AndroidJavaObject obj)
		{
			return null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x103CFB0", Offset = "0x103C3B0", VA = "0x1103CFB0")]
		public static object Unbox(AndroidJavaObject obj)
		{
			return null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x103A080", Offset = "0x1039480", VA = "0x1103A080")]
		public static AndroidJavaObject Box(object obj)
		{
			return null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1034460", Offset = "0x1033860", VA = "0x11034460")]
		public static void DeleteJNIArgArray(object[] args, jvalue[] jniArgs)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x103AA80", Offset = "0x1039E80", VA = "0x1103AA80")]
		public static IntPtr ConvertToJNIArray(Array array)
		{
			return 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600003D")]
		[Address(RVA = "0xB83340", Offset = "0xB82740", VA = "0x10B83340")]
		public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array)
		{
			return null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1034530", Offset = "0x1033930", VA = "0x11034530")]
		public static IntPtr GetConstructorID(IntPtr jclass, object[] args)
		{
			return 0;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x5AB910", Offset = "0x5AAD10", VA = "0x105AB910")]
		public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic)
		{
			return 0;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x103B950", Offset = "0x103AD50", VA = "0x1103B950")]
		public static IntPtr GetConstructorID(IntPtr jclass, string signature)
		{
			return 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x103BC10", Offset = "0x103B010", VA = "0x1103BC10")]
		public static IntPtr GetMethodID(IntPtr jclass, string methodName, string signature, bool isStatic)
		{
			return 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x103BB20", Offset = "0x103AF20", VA = "0x1103BB20")]
		private static IntPtr GetMethodIDFallback(IntPtr jclass, string methodName, string signature, bool isStatic)
		{
			return 0;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x103BDE0", Offset = "0x103B1E0", VA = "0x1103BDE0")]
		public static string GetSignature(object obj)
		{
			return null;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x103C7A0", Offset = "0x103BBA0", VA = "0x1103C7A0")]
		public static string GetSignature(object[] args)
		{
			return null;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x5AB940", Offset = "0x5AAD40", VA = "0x105AB940")]
		public static string GetSignature<ReturnType>(object[] args)
		{
			return null;
		}
	}
}

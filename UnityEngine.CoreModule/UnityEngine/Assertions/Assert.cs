using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;

namespace UnityEngine.Assertions
{
	// Token: 0x02000226 RID: 550
	[Token(Token = "0x2000226")]
	[DebuggerStepThrough]
	public static class Assert
	{
		// Token: 0x0600094F RID: 2383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094F")]
		[Address(RVA = "0xA8B1F0", Offset = "0xA8A5F0", VA = "0x10A8B1F0")]
		private static void Fail(string message, string userMessage)
		{
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000950")]
		[Address(RVA = "0x268E50", Offset = "0x268250", VA = "0x10268E50")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void AreEqual<T>(T expected, T actual, string message)
		{
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000951")]
		[Address(RVA = "0x268BE0", Offset = "0x267FE0", VA = "0x10268BE0")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void AreEqual<T>(T expected, T actual, string message, IEqualityComparer<T> comparer)
		{
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000952")]
		[Address(RVA = "0xA8B000", Offset = "0xA8A400", VA = "0x10A8B000")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void AreEqual(Object expected, Object actual, string message)
		{
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000953")]
		[Address(RVA = "0xA8AFA0", Offset = "0xA8A3A0", VA = "0x10A8AFA0")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void AreEqual(int expected, int actual)
		{
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000954")]
		[Address(RVA = "0xA8B360", Offset = "0xA8A760", VA = "0x10A8B360")]
		static Assert()
		{
		}

		// Token: 0x04000706 RID: 1798
		[Token(Token = "0x4000706")]
		[Obsolete]
		public static bool raiseExceptions;
	}
}

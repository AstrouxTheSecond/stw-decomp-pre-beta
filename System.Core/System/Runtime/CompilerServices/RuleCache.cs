using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents a cache of runtime binding rules.</summary>
	/// <typeparam name="T">The delegate type.</typeparam>
	// Token: 0x0200024D RID: 589
	[Token(Token = "0x200024D")]
	[DebuggerStepThrough]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26AB0", Offset = "0x25EB0")]
	public class RuleCache<T> where T : class
	{
		// Token: 0x06000B33 RID: 2867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0xB43D60", Offset = "0xB43160", VA = "0x10B43D60")]
		internal RuleCache()
		{
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		internal T[] GetRules()
		{
			return null;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B35")]
		[Address(RVA = "0xB43B30", Offset = "0xB42F30", VA = "0x10B43B30")]
		internal void MoveRule(T rule, int i)
		{
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B36")]
		[Address(RVA = "0xB43A60", Offset = "0xB42E60", VA = "0x10B43A60")]
		internal void AddRule(T newRule)
		{
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B37")]
		[Address(RVA = "0xB43940", Offset = "0xB42D40", VA = "0x10B43940")]
		private static T[] AddOrInsert(T[] rules, T item)
		{
			return null;
		}

		// Token: 0x04000404 RID: 1028
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000404")]
		private T[] _rules;

		// Token: 0x04000405 RID: 1029
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000405")]
		private readonly object _cacheLock;
	}
}

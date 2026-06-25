using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200005E RID: 94
	[Token(Token = "0x200005E")]
	internal sealed class Function
	{
		// Token: 0x060005A2 RID: 1442 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x787140", Offset = "0x786540", VA = "0x10787140")]
		internal Function(string name, FunctionId id, Type result, bool IsValidateArguments, bool IsVariantArgumentList, int argumentCount, Type a1, Type a2, Type a3)
		{
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005A3")]
		[Address(RVA = "0x786510", Offset = "0x785910", VA = "0x10786510")]
		static Function()
		{
		}

		// Token: 0x0400020C RID: 524
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400020C")]
		internal readonly string _name;

		// Token: 0x0400020D RID: 525
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400020D")]
		internal readonly FunctionId _id;

		// Token: 0x0400020E RID: 526
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400020E")]
		internal readonly Type _result;

		// Token: 0x0400020F RID: 527
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400020F")]
		internal readonly bool _isValidateArguments;

		// Token: 0x04000210 RID: 528
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x4000210")]
		internal readonly bool _isVariantArgumentList;

		// Token: 0x04000211 RID: 529
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000211")]
		internal readonly int _argumentCount;

		// Token: 0x04000212 RID: 530
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000212")]
		internal readonly Type[] _parameters;

		// Token: 0x04000213 RID: 531
		[Token(Token = "0x4000213")]
		internal static string[] s_functionName;
	}
}

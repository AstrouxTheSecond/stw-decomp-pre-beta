using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200009B RID: 155
	[Token(Token = "0x200009B")]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class TextAreaAttribute : PropertyAttribute
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BB")]
		[Address(RVA = "0xA121E0", Offset = "0xA115E0", VA = "0x10A121E0")]
		public TextAreaAttribute(int minLines, int maxLines)
		{
		}

		// Token: 0x04000354 RID: 852
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000354")]
		public readonly int minLines;

		// Token: 0x04000355 RID: 853
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000355")]
		public readonly int maxLines;
	}
}

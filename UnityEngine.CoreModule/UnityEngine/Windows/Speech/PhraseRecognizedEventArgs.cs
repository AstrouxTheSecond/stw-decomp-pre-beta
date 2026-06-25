using System;
using Cpp2IlInjected;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x0200010B RID: 267
	[Token(Token = "0x200010B")]
	public struct PhraseRecognizedEventArgs
	{
		// Token: 0x0600070E RID: 1806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600070E")]
		[Address(RVA = "0xCA1C10", Offset = "0xCA1010", VA = "0x10CA1C10")]
		internal PhraseRecognizedEventArgs(string text, ConfidenceLevel confidence, SemanticMeaning[] semanticMeanings, DateTime phraseStartTime, TimeSpan phraseDuration)
		{
		}

		// Token: 0x0400041D RID: 1053
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400041D")]
		public readonly ConfidenceLevel confidence;

		// Token: 0x0400041E RID: 1054
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400041E")]
		public readonly SemanticMeaning[] semanticMeanings;

		// Token: 0x0400041F RID: 1055
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400041F")]
		public readonly string text;

		// Token: 0x04000420 RID: 1056
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000420")]
		public readonly DateTime phraseStartTime;

		// Token: 0x04000421 RID: 1057
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000421")]
		public readonly TimeSpan phraseDuration;
	}
}

using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020000FF RID: 255
	[Token(Token = "0x20000FF")]
	public abstract class PhraseRecognizer
	{
		// Token: 0x060006F4 RID: 1780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F4")]
		[Address(RVA = "0xCA1C50", Offset = "0xCA1050", VA = "0x10CA1C50")]
		[RequiredByNativeCode]
		private void InvokePhraseRecognizedEvent(string text, ConfidenceLevel confidence, SemanticMeaning[] semanticMeanings, long phraseStartFileTime, long phraseDurationTicks)
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006F5")]
		[Address(RVA = "0xCA1D30", Offset = "0xCA1130", VA = "0x10CA1D30")]
		[RequiredByNativeCode]
		private static SemanticMeaning[] MarshalSemanticMeaning(IntPtr keys, IntPtr values, IntPtr valueSizes, int valueCount)
		{
			return null;
		}

		// Token: 0x040003F7 RID: 1015
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003F7")]
		protected IntPtr m_Recognizer;

		// Token: 0x040003F8 RID: 1016
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003F8")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private PhraseRecognizer.PhraseRecognizedDelegate OnPhraseRecognized;

		// Token: 0x02000100 RID: 256
		// (Invoke) Token: 0x060006F7 RID: 1783
		[Token(Token = "0x2000100")]
		public delegate void PhraseRecognizedDelegate(PhraseRecognizedEventArgs args);
	}
}

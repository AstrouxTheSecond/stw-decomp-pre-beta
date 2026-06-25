using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000101 RID: 257
	[Token(Token = "0x2000101")]
	public sealed class DictationRecognizer
	{
		// Token: 0x060006FA RID: 1786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006FA")]
		[Address(RVA = "0xCA0730", Offset = "0xC9FB30", VA = "0x10CA0730")]
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeHypothesisGeneratedEvent(string keyword)
		{
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006FB")]
		[Address(RVA = "0xCA0750", Offset = "0xC9FB50", VA = "0x10CA0750")]
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeResultGeneratedEvent(string keyword, ConfidenceLevel minimumConfidence)
		{
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006FC")]
		[Address(RVA = "0xCA06F0", Offset = "0xC9FAF0", VA = "0x10CA06F0")]
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeCompletedEvent(DictationCompletionCause cause)
		{
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006FD")]
		[Address(RVA = "0xCA0710", Offset = "0xC9FB10", VA = "0x10CA0710")]
		[RequiredByNativeCode]
		private void DictationRecognizer_InvokeErrorEvent(string error, int hresult)
		{
		}

		// Token: 0x040003F9 RID: 1017
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003F9")]
		private IntPtr m_Recognizer;

		// Token: 0x040003FA RID: 1018
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003FA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private DictationRecognizer.DictationHypothesisDelegate DictationHypothesis;

		// Token: 0x040003FB RID: 1019
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003FB")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private DictationRecognizer.DictationResultDelegate DictationResult;

		// Token: 0x040003FC RID: 1020
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003FC")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private DictationRecognizer.DictationCompletedDelegate DictationComplete;

		// Token: 0x040003FD RID: 1021
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003FD")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private DictationRecognizer.DictationErrorHandler DictationError;

		// Token: 0x02000102 RID: 258
		// (Invoke) Token: 0x060006FF RID: 1791
		[Token(Token = "0x2000102")]
		public delegate void DictationHypothesisDelegate(string text);

		// Token: 0x02000103 RID: 259
		// (Invoke) Token: 0x06000703 RID: 1795
		[Token(Token = "0x2000103")]
		public delegate void DictationResultDelegate(string text, ConfidenceLevel confidence);

		// Token: 0x02000104 RID: 260
		// (Invoke) Token: 0x06000707 RID: 1799
		[Token(Token = "0x2000104")]
		public delegate void DictationCompletedDelegate(DictationCompletionCause cause);

		// Token: 0x02000105 RID: 261
		// (Invoke) Token: 0x0600070B RID: 1803
		[Token(Token = "0x2000105")]
		public delegate void DictationErrorHandler(string error, int hresult);
	}
}

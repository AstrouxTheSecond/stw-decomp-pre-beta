using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020000FC RID: 252
	[Token(Token = "0x20000FC")]
	public static class PhraseRecognitionSystem
	{
		// Token: 0x060006EA RID: 1770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EA")]
		[Address(RVA = "0xCA1B30", Offset = "0xCA0F30", VA = "0x10CA1B30")]
		[RequiredByNativeCode]
		private static void PhraseRecognitionSystem_InvokeErrorEvent(SpeechError errorCode)
		{
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EB")]
		[Address(RVA = "0xCA1B70", Offset = "0xCA0F70", VA = "0x10CA1B70")]
		[RequiredByNativeCode]
		private static void PhraseRecognitionSystem_InvokeStatusChangedEvent(SpeechSystemStatus status)
		{
		}

		// Token: 0x040003F5 RID: 1013
		[Token(Token = "0x40003F5")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static PhraseRecognitionSystem.ErrorDelegate OnError;

		// Token: 0x040003F6 RID: 1014
		[Token(Token = "0x40003F6")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static PhraseRecognitionSystem.StatusDelegate OnStatusChanged;

		// Token: 0x020000FD RID: 253
		// (Invoke) Token: 0x060006ED RID: 1773
		[Token(Token = "0x20000FD")]
		public delegate void ErrorDelegate(SpeechError errorCode);

		// Token: 0x020000FE RID: 254
		// (Invoke) Token: 0x060006F1 RID: 1777
		[Token(Token = "0x20000FE")]
		public delegate void StatusDelegate(SpeechSystemStatus status);
	}
}

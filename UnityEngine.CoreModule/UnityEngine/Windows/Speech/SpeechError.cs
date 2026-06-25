using System;
using Cpp2IlInjected;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000108 RID: 264
	[Token(Token = "0x2000108")]
	public enum SpeechError
	{
		// Token: 0x04000408 RID: 1032
		[Token(Token = "0x4000408")]
		NoError,
		// Token: 0x04000409 RID: 1033
		[Token(Token = "0x4000409")]
		TopicLanguageNotSupported,
		// Token: 0x0400040A RID: 1034
		[Token(Token = "0x400040A")]
		GrammarLanguageMismatch,
		// Token: 0x0400040B RID: 1035
		[Token(Token = "0x400040B")]
		GrammarCompilationFailure,
		// Token: 0x0400040C RID: 1036
		[Token(Token = "0x400040C")]
		AudioQualityFailure,
		// Token: 0x0400040D RID: 1037
		[Token(Token = "0x400040D")]
		PauseLimitExceeded,
		// Token: 0x0400040E RID: 1038
		[Token(Token = "0x400040E")]
		TimeoutExceeded,
		// Token: 0x0400040F RID: 1039
		[Token(Token = "0x400040F")]
		NetworkFailure,
		// Token: 0x04000410 RID: 1040
		[Token(Token = "0x4000410")]
		MicrophoneUnavailable,
		// Token: 0x04000411 RID: 1041
		[Token(Token = "0x4000411")]
		UnknownError
	}
}

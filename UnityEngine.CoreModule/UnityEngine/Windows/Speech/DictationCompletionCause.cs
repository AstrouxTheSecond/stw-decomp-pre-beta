using System;
using Cpp2IlInjected;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000109 RID: 265
	[Token(Token = "0x2000109")]
	public enum DictationCompletionCause
	{
		// Token: 0x04000413 RID: 1043
		[Token(Token = "0x4000413")]
		Complete,
		// Token: 0x04000414 RID: 1044
		[Token(Token = "0x4000414")]
		AudioQualityFailure,
		// Token: 0x04000415 RID: 1045
		[Token(Token = "0x4000415")]
		Canceled,
		// Token: 0x04000416 RID: 1046
		[Token(Token = "0x4000416")]
		TimeoutExceeded,
		// Token: 0x04000417 RID: 1047
		[Token(Token = "0x4000417")]
		PauseLimitExceeded,
		// Token: 0x04000418 RID: 1048
		[Token(Token = "0x4000418")]
		NetworkFailure,
		// Token: 0x04000419 RID: 1049
		[Token(Token = "0x4000419")]
		MicrophoneUnavailable,
		// Token: 0x0400041A RID: 1050
		[Token(Token = "0x400041A")]
		UnknownError
	}
}

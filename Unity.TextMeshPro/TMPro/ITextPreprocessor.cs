using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public interface ITextPreprocessor
	{
		// Token: 0x06000011 RID: 17
		[Token(Token = "0x6000011")]
		[Address(Slot = "0")]
		string PreprocessText(string text);
	}
}

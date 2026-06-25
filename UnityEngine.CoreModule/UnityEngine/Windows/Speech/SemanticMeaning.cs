using System;
using Cpp2IlInjected;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x0200010A RID: 266
	[Token(Token = "0x200010A")]
	public struct SemanticMeaning
	{
		// Token: 0x0400041B RID: 1051
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400041B")]
		public string key;

		// Token: 0x0400041C RID: 1052
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400041C")]
		public string[] values;
	}
}

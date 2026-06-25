using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Provides information about the version of Unicode used to compare and order strings.</summary>
	// Token: 0x020002D1 RID: 721
	[Token(Token = "0x20002D1")]
	[Serializable]
	public sealed class SortVersion
	{
		// Token: 0x04000E41 RID: 3649
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E41")]
		private int m_NlsVersion;

		// Token: 0x04000E42 RID: 3650
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000E42")]
		private Guid m_SortId;
	}
}

using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Wraps objects the marshaler should marshal as a <see langword="VT_ERROR" />.</summary>
	// Token: 0x0200052B RID: 1323
	[Token(Token = "0x200052B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class ErrorWrapper
	{
		// Token: 0x04001721 RID: 5921
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001721")]
		private int m_ErrorCode;
	}
}

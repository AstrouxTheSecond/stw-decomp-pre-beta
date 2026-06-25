using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event.</summary>
	// Token: 0x0200010B RID: 267
	[Token(Token = "0x200010B")]
	public class XmlElementEventArgs : EventArgs
	{
		// Token: 0x06000C7C RID: 3196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C7C")]
		[Address(RVA = "0x9739F0", Offset = "0x972DF0", VA = "0x109739F0")]
		internal XmlElementEventArgs(XmlElement elem, int lineNumber, int linePosition, object o, string qnames)
		{
		}

		// Token: 0x04000687 RID: 1671
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000687")]
		private object o;

		// Token: 0x04000688 RID: 1672
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000688")]
		private XmlElement elem;

		// Token: 0x04000689 RID: 1673
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000689")]
		private string qnames;

		// Token: 0x0400068A RID: 1674
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400068A")]
		private int lineNumber;

		// Token: 0x0400068B RID: 1675
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400068B")]
		private int linePosition;
	}
}

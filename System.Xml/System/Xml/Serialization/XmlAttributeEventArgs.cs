using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event.</summary>
	// Token: 0x02000109 RID: 265
	[Token(Token = "0x2000109")]
	public class XmlAttributeEventArgs : EventArgs
	{
		// Token: 0x06000C77 RID: 3191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C77")]
		[Address(RVA = "0x512330", Offset = "0x511730", VA = "0x10512330")]
		internal XmlAttributeEventArgs(XmlAttribute attr, int lineNumber, int linePosition, object o, string qnames)
		{
		}

		// Token: 0x04000682 RID: 1666
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000682")]
		private object o;

		// Token: 0x04000683 RID: 1667
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000683")]
		private XmlAttribute attr;

		// Token: 0x04000684 RID: 1668
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000684")]
		private string qnames;

		// Token: 0x04000685 RID: 1669
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000685")]
		private int lineNumber;

		// Token: 0x04000686 RID: 1670
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000686")]
		private int linePosition;
	}
}

using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event.</summary>
	// Token: 0x0200010D RID: 269
	[Token(Token = "0x200010D")]
	public class XmlNodeEventArgs : EventArgs
	{
		// Token: 0x06000C81 RID: 3201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0x973B10", Offset = "0x972F10", VA = "0x10973B10")]
		internal XmlNodeEventArgs(XmlNode xmlNode, int lineNumber, int linePosition, object o)
		{
		}

		// Token: 0x0400068C RID: 1676
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400068C")]
		private object o;

		// Token: 0x0400068D RID: 1677
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400068D")]
		private XmlNode xmlNode;

		// Token: 0x0400068E RID: 1678
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400068E")]
		private int lineNumber;

		// Token: 0x0400068F RID: 1679
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400068F")]
		private int linePosition;
	}
}

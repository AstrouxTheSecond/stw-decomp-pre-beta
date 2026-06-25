using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Gets the node immediately preceding or following this node.</summary>
	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	public abstract class XmlLinkedNode : XmlNode
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x5B7190", Offset = "0x5B6590", VA = "0x105B7190")]
		internal XmlLinkedNode(XmlDocument doc)
		{
		}

		/// <summary>Gets the node immediately preceding this node.</summary>
		/// <returns>The preceding <see cref="T:System.Xml.XmlNode" /> or <see langword="null" /> if one does not exist.</returns>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000283")]
		public override XmlNode PreviousSibling
		{
			[Token(Token = "0x6000924")]
			[Address(RVA = "0x5B7260", Offset = "0x5B6660", VA = "0x105B7260", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the node immediately following this node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> immediately following this node or <see langword="null" /> if one does not exist.</returns>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000284")]
		public override XmlNode NextSibling
		{
			[Token(Token = "0x6000925")]
			[Address(RVA = "0x5B7210", Offset = "0x5B6610", VA = "0x105B7210", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000525 RID: 1317
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000525")]
		internal XmlLinkedNode next;
	}
}

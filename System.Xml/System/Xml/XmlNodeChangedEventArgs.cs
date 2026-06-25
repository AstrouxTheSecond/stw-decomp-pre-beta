using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Provides data for the <see cref="E:System.Xml.XmlDocument.NodeChanged" />, <see cref="E:System.Xml.XmlDocument.NodeChanging" />, <see cref="E:System.Xml.XmlDocument.NodeInserted" />, <see cref="E:System.Xml.XmlDocument.NodeInserting" />, <see cref="E:System.Xml.XmlDocument.NodeRemoved" /> and <see cref="E:System.Xml.XmlDocument.NodeRemoving" /> events.</summary>
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	public class XmlNodeChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlNodeChangedEventArgs" /> class.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> that generated the event.</param>
		/// <param name="oldParent">The old parent <see cref="T:System.Xml.XmlNode" /> of the <see cref="T:System.Xml.XmlNode" /> that generated the event.</param>
		/// <param name="newParent">The new parent <see cref="T:System.Xml.XmlNode" /> of the <see cref="T:System.Xml.XmlNode" /> that generated the event.</param>
		/// <param name="oldValue">The old value of the <see cref="T:System.Xml.XmlNode" /> that generated the event.</param>
		/// <param name="newValue">The new value of the <see cref="T:System.Xml.XmlNode" /> that generated the event.</param>
		/// <param name="action">The <see cref="T:System.Xml.XmlNodeChangedAction" />.</param>
		// Token: 0x060009B0 RID: 2480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009B0")]
		[Address(RVA = "0x5BCAE0", Offset = "0x5BBEE0", VA = "0x105BCAE0")]
		public XmlNodeChangedEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action)
		{
		}

		/// <summary>Gets a value indicating what type of node change event is occurring.</summary>
		/// <returns>An <see langword="XmlNodeChangedAction" /> value describing the node change event.XmlNodeChangedAction Value Description Insert A node has been or will be inserted. Remove A node has been or will be removed. Change A node has been or will be changed. The <see langword="Action" /> value does not differentiate between when the event occurred (before or after). You can create separate event handlers to handle both instances.</returns>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00005580 File Offset: 0x00003780
		[Token(Token = "0x170002B6")]
		public XmlNodeChangedAction Action
		{
			[Token(Token = "0x60009B1")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return XmlNodeChangedAction.Insert;
			}
		}

		// Token: 0x0400053A RID: 1338
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400053A")]
		private XmlNodeChangedAction action;

		// Token: 0x0400053B RID: 1339
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400053B")]
		private XmlNode node;

		// Token: 0x0400053C RID: 1340
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400053C")]
		private XmlNode oldParent;

		// Token: 0x0400053D RID: 1341
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400053D")]
		private XmlNode newParent;

		// Token: 0x0400053E RID: 1342
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400053E")]
		private string oldValue;

		// Token: 0x0400053F RID: 1343
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400053F")]
		private string newValue;
	}
}

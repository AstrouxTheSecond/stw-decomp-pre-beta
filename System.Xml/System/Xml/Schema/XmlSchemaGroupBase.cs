using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>An abstract class for <see cref="T:System.Xml.Schema.XmlSchemaAll" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" />.</summary>
	// Token: 0x0200023A RID: 570
	[Token(Token = "0x200023A")]
	public abstract class XmlSchemaGroupBase : XmlSchemaParticle
	{
		/// <summary>This collection is used to add new elements to the compositor.</summary>
		/// <returns>An <see langword="XmlSchemaObjectCollection" />.</returns>
		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001643 RID: 5699
		[Token(Token = "0x1700063A")]
		[XmlIgnore]
		public abstract XmlSchemaObjectCollection Items { [Token(Token = "0x6001643")] [Address(Slot = "16")] get; }

		// Token: 0x06001644 RID: 5700
		[Token(Token = "0x6001644")]
		[Address(Slot = "17")]
		internal abstract void SetItems(XmlSchemaObjectCollection newItems);

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaGroupBase" /> class.</summary>
		// Token: 0x06001645 RID: 5701 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001645")]
		[Address(RVA = "0x4A8270", Offset = "0x4A7670", VA = "0x104A8270")]
		protected XmlSchemaGroupBase()
		{
		}
	}
}

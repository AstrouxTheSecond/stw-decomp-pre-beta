using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the enumerator for the <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" />.</summary>
	// Token: 0x02000247 RID: 583
	[Token(Token = "0x2000247")]
	public class XmlSchemaObjectEnumerator : IEnumerator
	{
		// Token: 0x060016AB RID: 5803 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016AB")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal XmlSchemaObjectEnumerator(IEnumerator enumerator)
		{
		}

		/// <summary>Moves to the next item in the collection.</summary>
		/// <returns>
		///     <see langword="false" /> at the end of the collection.</returns>
		// Token: 0x060016AC RID: 5804 RVA: 0x00009AE0 File Offset: 0x00007CE0
		[Token(Token = "0x60016AC")]
		[Address(RVA = "0x4B19F0", Offset = "0x4B0DF0", VA = "0x104B19F0")]
		public bool MoveNext()
		{
			return default(bool);
		}

		/// <summary>Gets the current <see cref="T:System.Xml.Schema.XmlSchemaObject" /> in the collection.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000660")]
		public XmlSchemaObject Current
		{
			[Token(Token = "0x60016AD")]
			[Address(RVA = "0x4B1B30", Offset = "0x4B0F30", VA = "0x104B1B30")]
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaObjectEnumerator.Reset" />.</summary>
		// Token: 0x060016AE RID: 5806 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016AE")]
		[Address(RVA = "0x4B1A90", Offset = "0x4B0E90", VA = "0x104B1A90", Slot = "6")]
		void IEnumerator.Reset()
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaObjectEnumerator.MoveNext" />.</summary>
		/// <returns>The next <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x060016AF RID: 5807 RVA: 0x00009AF8 File Offset: 0x00007CF8
		[Token(Token = "0x60016AF")]
		[Address(RVA = "0x4B1A40", Offset = "0x4B0E40", VA = "0x104B1A40", Slot = "4")]
		bool IEnumerator.MoveNext()
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaObjectEnumerator.Current" />.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060016B0 RID: 5808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000661")]
		object IEnumerator.Current
		{
			[Token(Token = "0x60016B0")]
			[Address(RVA = "0x4B1AE0", Offset = "0x4B0EE0", VA = "0x104B1AE0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000C50 RID: 3152
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C50")]
		private IEnumerator enumerator;
	}
}

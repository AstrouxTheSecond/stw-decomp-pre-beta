using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>A collection of <see cref="T:System.Xml.Schema.XmlSchemaObject" />s.</summary>
	// Token: 0x02000246 RID: 582
	[Token(Token = "0x2000246")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlSchemaObjectCollection : CollectionBase
	{
		/// <summary>Initializes a new instance of the <see langword="XmlSchemaObjectCollection" /> class.</summary>
		// Token: 0x0600169E RID: 5790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600169E")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public XmlSchemaObjectCollection()
		{
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaObject" /> at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Xml.Schema.XmlSchemaObject" />. </param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> at the specified index.</returns>
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700065F")]
		public virtual XmlSchemaObject Item
		{
			[Token(Token = "0x600169F")]
			[Address(RVA = "0x4B18D0", Offset = "0x4B0CD0", VA = "0x104B18D0", Slot = "28")]
			get
			{
				return null;
			}
			[Token(Token = "0x60016A0")]
			[Address(RVA = "0x4B19A0", Offset = "0x4B0DA0", VA = "0x104B19A0", Slot = "29")]
			set
			{
			}
		}

		/// <summary>Returns an enumerator for iterating through the <see langword="XmlSchemaObjects" /> contained in the <see langword="XmlSchemaObjectCollection" />.</summary>
		/// <returns>The iterator returns <see cref="T:System.Xml.Schema.XmlSchemaObjectEnumerator" />.</returns>
		// Token: 0x060016A1 RID: 5793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016A1")]
		[Address(RVA = "0x4B1670", Offset = "0x4B0A70", VA = "0x104B1670")]
		public new XmlSchemaObjectEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Adds an <see cref="T:System.Xml.Schema.XmlSchemaObject" /> to the <see langword="XmlSchemaObjectCollection" />.</summary>
		/// <param name="item">The <see cref="T:System.Xml.Schema.XmlSchemaObject" />. </param>
		/// <returns>The index at which the item has been added.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.-or- 
		///         <paramref name="index" /> is greater than <see langword="Count" />. </exception>
		/// <exception cref="T:System.InvalidCastException">The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> parameter specified is not of type <see cref="T:System.Xml.Schema.XmlSchemaExternal" /> or its derived types <see cref="T:System.Xml.Schema.XmlSchemaImport" />, <see cref="T:System.Xml.Schema.XmlSchemaInclude" />, and <see cref="T:System.Xml.Schema.XmlSchemaRedefine" />.</exception>
		// Token: 0x060016A2 RID: 5794 RVA: 0x00009AC8 File Offset: 0x00007CC8
		[Token(Token = "0x60016A2")]
		[Address(RVA = "0x4B1540", Offset = "0x4B0940", VA = "0x104B1540")]
		public int Add(XmlSchemaObject item)
		{
			return 0;
		}

		/// <summary>Inserts an <see cref="T:System.Xml.Schema.XmlSchemaObject" /> to the <see langword="XmlSchemaObjectCollection" />.</summary>
		/// <param name="index">The zero-based index at which an item should be inserted. </param>
		/// <param name="item">The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> to insert. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.-or- 
		///         <paramref name="index" /> is greater than <see langword="Count" />. </exception>
		// Token: 0x060016A3 RID: 5795 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016A3")]
		[Address(RVA = "0x4B16E0", Offset = "0x4B0AE0", VA = "0x104B16E0")]
		public void Insert(int index, XmlSchemaObject item)
		{
		}

		/// <summary>Removes an <see cref="T:System.Xml.Schema.XmlSchemaObject" /> from the <see langword="XmlSchemaObjectCollection" />.</summary>
		/// <param name="item">The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> to remove. </param>
		// Token: 0x060016A4 RID: 5796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016A4")]
		[Address(RVA = "0x4B1810", Offset = "0x4B0C10", VA = "0x104B1810")]
		public void Remove(XmlSchemaObject item)
		{
		}

		/// <summary>
		///     <see langword="OnInsert" /> is invoked before the standard <see langword="Insert" /> behavior. For more information, see <see langword="OnInsert" /> method <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <param name="index">The index of <see cref="T:System.Xml.Schema.XmlSchemaObject" />. </param>
		/// <param name="item">The item. </param>
		// Token: 0x060016A5 RID: 5797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016A5")]
		[Address(RVA = "0x4B1760", Offset = "0x4B0B60", VA = "0x104B1760", Slot = "20")]
		protected override void OnInsert(int index, object item)
		{
		}

		/// <summary>
		///     <see langword="OnSet" /> is invoked before the standard <see langword="Set" /> behavior. For more information, see the OnSet method for <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <param name="index">The index of <see cref="T:System.Xml.Schema.XmlSchemaObject" />. </param>
		/// <param name="oldValue">The old value. </param>
		/// <param name="newValue">The new value. </param>
		// Token: 0x060016A6 RID: 5798 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016A6")]
		[Address(RVA = "0x4B17C0", Offset = "0x4B0BC0", VA = "0x104B17C0", Slot = "19")]
		protected override void OnSet(int index, object oldValue, object newValue)
		{
		}

		/// <summary>
		///     <see langword="OnClear" /> is invoked before the standard <see langword="Clear" /> behavior. For more information, see OnClear method for <see cref="T:System.Collections.CollectionBase" />.</summary>
		// Token: 0x060016A7 RID: 5799 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016A7")]
		[Address(RVA = "0x4B1730", Offset = "0x4B0B30", VA = "0x104B1730", Slot = "21")]
		protected override void OnClear()
		{
		}

		/// <summary>
		///     <see langword="OnRemove" /> is invoked before the standard <see langword="Remove" /> behavior. For more information, see the <see langword="OnRemove" /> method for <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <param name="index">The index of <see cref="T:System.Xml.Schema.XmlSchemaObject" />. </param>
		/// <param name="item">The item. </param>
		// Token: 0x060016A8 RID: 5800 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016A8")]
		[Address(RVA = "0x4B1790", Offset = "0x4B0B90", VA = "0x104B1790", Slot = "22")]
		protected override void OnRemove(int index, object item)
		{
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016A9")]
		[Address(RVA = "0x4B15F0", Offset = "0x4B09F0", VA = "0x104B15F0")]
		internal XmlSchemaObjectCollection Clone()
		{
			return null;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016AA")]
		[Address(RVA = "0x4B1500", Offset = "0x4B0900", VA = "0x104B1500")]
		private void Add(XmlSchemaObjectCollection collToAdd)
		{
		}

		// Token: 0x04000C4F RID: 3151
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C4F")]
		private XmlSchemaObject parent;
	}
}

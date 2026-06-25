using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Represents a collection of attributes.</summary>
	// Token: 0x020000BB RID: 187
	[Token(Token = "0x20000BB")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0xCBC0", Offset = "0xBFC0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xCBC0", Offset = "0xBFC0")]
	public class AttributeCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AttributeCollection" /> class.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that provides the attributes for this collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributes" /> is <see langword="null" />.</exception>
		// Token: 0x06000448 RID: 1096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000448")]
		[Address(RVA = "0x79C130", Offset = "0x79B530", VA = "0x1079C130")]
		public AttributeCollection(params Attribute[] attributes)
		{
		}

		/// <summary>Gets the attribute collection.</summary>
		/// <returns>The attribute collection.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008E")]
		protected virtual Attribute[] Attributes
		{
			[Token(Token = "0x6000449")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of attributes.</summary>
		/// <returns>The number of attributes.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00003BD0 File Offset: 0x00001DD0
		[Token(Token = "0x1700008F")]
		public int Count
		{
			[Token(Token = "0x600044A")]
			[Address(RVA = "0x79C090", Offset = "0x79B490", VA = "0x1079C090")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the attribute with the specified type.</summary>
		/// <param name="attributeType">The <see cref="T:System.Type" /> of the <see cref="T:System.Attribute" /> to get from the collection.</param>
		/// <returns>The <see cref="T:System.Attribute" /> with the specified type or, if the attribute does not exist, the default value for the attribute type.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000090")]
		public virtual Attribute Item
		{
			[Token(Token = "0x600044B")]
			[Address(RVA = "0x79C1E0", Offset = "0x79B5E0", VA = "0x1079C1E0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether this collection of attributes has the specified attribute.</summary>
		/// <param name="attribute">An <see cref="T:System.Attribute" /> to find in the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the collection contains the attribute or is the default attribute for the type of attribute; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600044C RID: 1100 RVA: 0x00003BE8 File Offset: 0x00001DE8
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x79BB30", Offset = "0x79AF30", VA = "0x1079BB30")]
		public bool Contains(Attribute attribute)
		{
			return default(bool);
		}

		/// <summary>Returns the default <see cref="T:System.Attribute" /> of a given <see cref="T:System.Type" />.</summary>
		/// <param name="attributeType">The <see cref="T:System.Type" /> of the attribute to retrieve.</param>
		/// <returns>The default <see cref="T:System.Attribute" /> of a given <paramref name="attributeType" />.</returns>
		// Token: 0x0600044D RID: 1101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044D")]
		[Address(RVA = "0x79BBF0", Offset = "0x79AFF0", VA = "0x1079BBF0")]
		protected Attribute GetDefaultAttribute(Type attributeType)
		{
			return null;
		}

		/// <summary>Gets an enumerator for this collection.</summary>
		/// <returns>An enumerator of type <see cref="T:System.Collections.IEnumerator" />.</returns>
		// Token: 0x0600044E RID: 1102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044E")]
		[Address(RVA = "0x79C050", Offset = "0x79B450", VA = "0x1079C050")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets the number of elements contained in the collection.</summary>
		/// <returns>The number of elements contained in the collection.</returns>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00003C00 File Offset: 0x00001E00
		[Token(Token = "0x17000091")]
		int ICollection.Count
		{
			[Token(Token = "0x600044F")]
			[Address(RVA = "0x79C090", Offset = "0x79B490", VA = "0x1079C090", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000092")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000450")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the collection to an array, starting at the specified index.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> to copy the collection to.</param>
		/// <param name="index">The index to start from.</param>
		// Token: 0x06000451 RID: 1105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x79BB90", Offset = "0x79AF90", VA = "0x1079BB90", Slot = "4")]
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x06000452 RID: 1106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x79C050", Offset = "0x79B450", VA = "0x1079C050", Slot = "7")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x79C0C0", Offset = "0x79B4C0", VA = "0x1079C0C0")]
		static AttributeCollection()
		{
		}

		/// <summary>Specifies an empty collection that you can use, rather than creating a new one. This field is read-only.</summary>
		// Token: 0x0400032F RID: 815
		[Token(Token = "0x400032F")]
		public static readonly AttributeCollection Empty;

		// Token: 0x04000330 RID: 816
		[Token(Token = "0x4000330")]
		private static Hashtable _defaultAttributes;

		// Token: 0x04000331 RID: 817
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000331")]
		private Attribute[] _attributes;

		// Token: 0x04000332 RID: 818
		[Token(Token = "0x4000332")]
		private static object internalSyncObject;

		// Token: 0x04000333 RID: 819
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000333")]
		private AttributeCollection.AttributeEntry[] _foundAttributeTypes;

		// Token: 0x04000334 RID: 820
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000334")]
		private int _index;

		// Token: 0x020000BC RID: 188
		[Token(Token = "0x20000BC")]
		private struct AttributeEntry
		{
			// Token: 0x04000335 RID: 821
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000335")]
			public Type type;

			// Token: 0x04000336 RID: 822
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000336")]
			public int index;
		}
	}
}

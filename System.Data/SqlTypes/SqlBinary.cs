using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a variable-length stream of binary data to be stored in or retrieved from a database.</summary>
	// Token: 0x0200009C RID: 156
	[Token(Token = "0x200009C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x42C70", Offset = "0x42070")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42C70", Offset = "0x42070")]
	[Serializable]
	public struct SqlBinary : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600083E RID: 2110 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600083E")]
		[Address(RVA = "0x246D20", Offset = "0x246120", VA = "0x10246D20")]
		private SqlBinary(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure, setting the <see cref="P:System.Data.SqlTypes.SqlBinary.Value" /> property to the contents of the supplied byte array.</summary>
		/// <param name="value">The byte array to be stored or retrieved.</param>
		// Token: 0x0600083F RID: 2111 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600083F")]
		[Address(RVA = "0x4D9360", Offset = "0x4D8760", VA = "0x104D9360")]
		public SqlBinary(byte[] value)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure is null. This property is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00004BD4 File Offset: 0x00002DD4
		[Token(Token = "0x17000138")]
		public bool IsNull
		{
			[Token(Token = "0x6000840")]
			[Address(RVA = "0x246D30", Offset = "0x246130", VA = "0x10246D30", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure. This property is read-only.</summary>
		/// <returns>The value of the <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The <see cref="P:System.Data.SqlTypes.SqlBinary.Value" /> property is read when the property contains <see cref="F:System.Data.SqlTypes.SqlBinary.Null" />.</exception>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000139")]
		public byte[] Value
		{
			[Token(Token = "0x6000841")]
			[Address(RVA = "0x4D93C0", Offset = "0x4D87C0", VA = "0x104D93C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Converts an array of bytes to a <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure.</summary>
		/// <param name="x">The array of bytes to be converted.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure that represents the converted array of bytes.</returns>
		// Token: 0x06000842 RID: 2114 RVA: 0x00004BEC File Offset: 0x00002DEC
		[Token(Token = "0x6000842")]
		[Address(RVA = "0x4D95B0", Offset = "0x4D89B0", VA = "0x104D95B0")]
		public static implicit operator SqlBinary(byte[] x)
		{
			return default(SqlBinary);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlBinary" /> object to a string.</summary>
		/// <returns>A string that contains the <see cref="P:System.Data.SqlTypes.SqlBinary.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBinary" />. If the <see cref="P:System.Data.SqlTypes.SqlBinary.Value" /> is null the string will contain "null".</returns>
		// Token: 0x06000843 RID: 2115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000843")]
		[Address(RVA = "0x4D9280", Offset = "0x4D8680", VA = "0x104D9280", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00004C04 File Offset: 0x00002E04
		[Token(Token = "0x6000844")]
		[Address(RVA = "0x4D8FC0", Offset = "0x4D83C0", VA = "0x104D8FC0")]
		private static EComparison PerformCompareByte(byte[] x, byte[] y)
		{
			return EComparison.LT;
		}

		/// <summary>Compares two <see cref="T:System.Data.SqlTypes.SqlBinary" /> structures to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlBinary" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000845 RID: 2117 RVA: 0x00004C1C File Offset: 0x00002E1C
		[Token(Token = "0x6000845")]
		[Address(RVA = "0x4D9450", Offset = "0x4D8850", VA = "0x104D9450")]
		public static SqlBoolean operator ==(SqlBinary x, SqlBinary y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two <see cref="T:System.Data.SqlTypes.SqlBinary" /> structures to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlBinary" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000846 RID: 2118 RVA: 0x00004C34 File Offset: 0x00002E34
		[Token(Token = "0x6000846")]
		[Address(RVA = "0x4D9610", Offset = "0x4D8A10", VA = "0x104D9610")]
		public static SqlBoolean operator <(SqlBinary x, SqlBinary y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two <see cref="T:System.Data.SqlTypes.SqlBinary" /> structures to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlBinary" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000847 RID: 2119 RVA: 0x00004C4C File Offset: 0x00002E4C
		[Token(Token = "0x6000847")]
		[Address(RVA = "0x4D9500", Offset = "0x4D8900", VA = "0x104D9500")]
		public static SqlBoolean operator >(SqlBinary x, SqlBinary y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlBinary" /> object to the supplied object and returns an indication of their relative values.</summary>
		/// <param name="value">The object to be compared to this <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure.</param>
		/// <returns>A signed number that indicates the relative values of this <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   The value of this <see cref="T:System.Data.SqlTypes.SqlBinary" /> object is less than the object.  
		///
		///   Zero  
		///
		///   This <see cref="T:System.Data.SqlTypes.SqlBinary" /> object is the same as object.  
		///
		///   Greater than zero  
		///
		///   This <see cref="T:System.Data.SqlTypes.SqlBinary" /> object is greater than object.  
		///
		///  -or-  
		///
		///  The object is a null reference.</returns>
		// Token: 0x06000848 RID: 2120 RVA: 0x00004C64 File Offset: 0x00002E64
		[Token(Token = "0x6000848")]
		[Address(RVA = "0x4D8C00", Offset = "0x4D8000", VA = "0x104D8C00", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlBinary" /> object to the supplied <see cref="T:System.Data.SqlTypes.SqlBinary" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlBinary" /> object to be compared to this <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure.</param>
		/// <returns>A signed number that indicates the relative values of this <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   The value of this <see cref="T:System.Data.SqlTypes.SqlBinary" /> object is less than the object.  
		///
		///   Zero  
		///
		///   This <see cref="T:System.Data.SqlTypes.SqlBinary" /> object is the same as object.  
		///
		///   Greater than zero  
		///
		///   This <see cref="T:System.Data.SqlTypes.SqlBinary" /> object is greater than object.  
		///
		///  -or-  
		///
		///  The object is a null reference.</returns>
		// Token: 0x06000849 RID: 2121 RVA: 0x00004C7C File Offset: 0x00002E7C
		[Token(Token = "0x6000849")]
		[Address(RVA = "0x4D89E0", Offset = "0x4D7DE0", VA = "0x104D89E0")]
		public int CompareTo(SqlBinary value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlBinary.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlBinary" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlBinary" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x0600084A RID: 2122 RVA: 0x00004C94 File Offset: 0x00002E94
		[Token(Token = "0x600084A")]
		[Address(RVA = "0x4D8CF0", Offset = "0x4D80F0", VA = "0x104D8CF0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00004CAC File Offset: 0x00002EAC
		[Token(Token = "0x600084B")]
		[Address(RVA = "0x4D8F60", Offset = "0x4D8360", VA = "0x104D8F60")]
		internal static int HashByteArray(byte[] rgbValue, int length)
		{
			return 0;
		}

		/// <summary>Returns the hash code for this <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600084C RID: 2124 RVA: 0x00004CC4 File Offset: 0x00002EC4
		[Token(Token = "0x600084C")]
		[Address(RVA = "0x4D8E60", Offset = "0x4D8260", VA = "0x104D8E60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> instance.</returns>
		// Token: 0x0600084D RID: 2125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084D")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" />.</summary>
		/// <param name="reader">A <see cref="T:System.Xml.XmlReader" />.</param>
		// Token: 0x0600084E RID: 2126 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600084E")]
		[Address(RVA = "0x4D90B0", Offset = "0x4D84B0", VA = "0x104D90B0", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" />.</summary>
		/// <param name="writer">A <see cref="T:System.Xml.XmlWriter" />.</param>
		// Token: 0x0600084F RID: 2127 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600084F")]
		[Address(RVA = "0x4D91D0", Offset = "0x4D85D0", VA = "0x104D91D0", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000850 RID: 2128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000850")]
		[Address(RVA = "0x4D8F10", Offset = "0x4D8310", VA = "0x104D8F10")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000851")]
		[Address(RVA = "0x4D9330", Offset = "0x4D8730", VA = "0x104D9330")]
		static SqlBinary()
		{
		}

		// Token: 0x04000328 RID: 808
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000328")]
		private byte[] _value;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlBinary" /> structure.</summary>
		// Token: 0x04000329 RID: 809
		[Token(Token = "0x4000329")]
		public static readonly SqlBinary Null;
	}
}

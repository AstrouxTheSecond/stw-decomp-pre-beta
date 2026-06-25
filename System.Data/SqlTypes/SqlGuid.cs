using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a GUID to be stored in or retrieved from a database.</summary>
	// Token: 0x020000A5 RID: 165
	[Token(Token = "0x20000A5")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlGuid : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600092C RID: 2348 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600092C")]
		[Address(RVA = "0x246D20", Offset = "0x246120", VA = "0x10246D20")]
		private SqlGuid(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure using the specified <see cref="T:System.Guid" /> parameter.</summary>
		/// <param name="g">A <see cref="T:System.Guid" /></param>
		// Token: 0x0600092D RID: 2349 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600092D")]
		[Address(RVA = "0x246D00", Offset = "0x246100", VA = "0x10246D00")]
		public SqlGuid(Guid g)
		{
		}

		/// <summary>Gets a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="null" />. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x000058F4 File Offset: 0x00003AF4
		[Token(Token = "0x17000156")]
		public bool IsNull
		{
			[Token(Token = "0x600092E")]
			[Address(RVA = "0x246D30", Offset = "0x246130", VA = "0x10246D30", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure. This property is read-only.</summary>
		/// <returns>A <see cref="T:System.Guid" /> structure.</returns>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0000590C File Offset: 0x00003B0C
		[Token(Token = "0x17000157")]
		public Guid Value
		{
			[Token(Token = "0x600092F")]
			[Address(RVA = "0x246D40", Offset = "0x246140", VA = "0x10246D40")]
			get
			{
				return default(Guid);
			}
		}

		/// <summary>Converts the supplied <see cref="T:System.Guid" /> parameter to <see cref="T:System.Data.SqlTypes.SqlGuid" />.</summary>
		/// <param name="x">A <see cref="T:System.Guid" />.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlGuid" /> whose <see cref="P:System.Data.SqlTypes.SqlGuid.Value" /> is equal to the <see cref="T:System.Guid" /> parameter.</returns>
		// Token: 0x06000930 RID: 2352 RVA: 0x00005924 File Offset: 0x00003B24
		[Token(Token = "0x6000930")]
		[Address(RVA = "0x246F10", Offset = "0x246310", VA = "0x10246F10")]
		public static implicit operator SqlGuid(Guid x)
		{
			return default(SqlGuid);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure to a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the string representation of the <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</returns>
		// Token: 0x06000931 RID: 2353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000931")]
		[Address(RVA = "0x246C50", Offset = "0x246050", VA = "0x10246C50", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0000593C File Offset: 0x00003B3C
		[Token(Token = "0x6000932")]
		[Address(RVA = "0x246790", Offset = "0x245B90", VA = "0x10246790")]
		private static EComparison Compare(SqlGuid x, SqlGuid y)
		{
			return EComparison.LT;
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlGuid" /> structures to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlGuid" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000933 RID: 2355 RVA: 0x00005954 File Offset: 0x00003B54
		[Token(Token = "0x6000933")]
		[Address(RVA = "0x246DB0", Offset = "0x2461B0", VA = "0x10246DB0")]
		public static SqlBoolean operator ==(SqlGuid x, SqlGuid y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlGuid" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlGuid" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000934 RID: 2356 RVA: 0x0000596C File Offset: 0x00003B6C
		[Token(Token = "0x6000934")]
		[Address(RVA = "0x246F30", Offset = "0x246330", VA = "0x10246F30")]
		public static SqlBoolean operator <(SqlGuid x, SqlGuid y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlGuid" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlGuid" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000935 RID: 2357 RVA: 0x00005984 File Offset: 0x00003B84
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x246E60", Offset = "0x246260", VA = "0x10246E60")]
		public static SqlBoolean operator >(SqlGuid x, SqlGuid y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure to the supplied object and returns an indication of their relative values. Compares more than the last 6 bytes, but treats the last 6 bytes as the most significant ones in comparisons.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than object.  
		///
		///   Zero  
		///
		///   This instance is the same as object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than object  
		///
		///  -or-  
		///
		///  object is a null reference (<see langword="Nothing" />)</returns>
		// Token: 0x06000936 RID: 2358 RVA: 0x0000599C File Offset: 0x00003B9C
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x2466A0", Offset = "0x245AA0", VA = "0x102466A0", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure to the supplied <see cref="T:System.Data.SqlTypes.SqlGuid" /> and returns an indication of their relative values. Compares more than the last 6 bytes, but treats the last 6 bytes as the most significant ones in comparisons.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlGuid" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than object.  
		///
		///   Zero  
		///
		///   This instance is the same as object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than object  
		///
		///  -or-  
		///
		///  object is a null reference (<see langword="Nothing" />).</returns>
		// Token: 0x06000937 RID: 2359 RVA: 0x000059B4 File Offset: 0x00003BB4
		[Token(Token = "0x6000937")]
		[Address(RVA = "0x2464A0", Offset = "0x2458A0", VA = "0x102464A0")]
		public int CompareTo(SqlGuid value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlGuid.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlGuid" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlGuid" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x06000938 RID: 2360 RVA: 0x000059CC File Offset: 0x00003BCC
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x246880", Offset = "0x245C80", VA = "0x10246880", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code of this <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000939 RID: 2361 RVA: 0x000059E4 File Offset: 0x00003BE4
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x2469F0", Offset = "0x245DF0", VA = "0x102469F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x0600093A RID: 2362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093A")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x0600093B RID: 2363 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600093B")]
		[Address(RVA = "0x246A80", Offset = "0x245E80", VA = "0x10246A80", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x0600093C RID: 2364 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600093C")]
		[Address(RVA = "0x246B80", Offset = "0x245F80", VA = "0x10246B80", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x0600093D RID: 2365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093D")]
		[Address(RVA = "0x246A30", Offset = "0x245E30", VA = "0x10246A30")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600093E")]
		[Address(RVA = "0x246C90", Offset = "0x246090", VA = "0x10246C90")]
		static SqlGuid()
		{
		}

		// Token: 0x040003A4 RID: 932
		[Token(Token = "0x40003A4")]
		private static readonly int s_sizeOfGuid;

		// Token: 0x040003A5 RID: 933
		[Token(Token = "0x40003A5")]
		private static readonly int[] s_rgiGuidOrder;

		// Token: 0x040003A6 RID: 934
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003A6")]
		private byte[] m_value;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlGuid" /> structure.</summary>
		// Token: 0x040003A7 RID: 935
		[Token(Token = "0x40003A7")]
		public static readonly SqlGuid Null;
	}
}

using System;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a variable-length stream of characters to be stored in or retrieved from the database. <see cref="T:System.Data.SqlTypes.SqlString" /> has a different underlying data structure from its corresponding .NET Framework <see cref="T:System.String" /> data type.</summary>
	// Token: 0x020000AC RID: 172
	[Token(Token = "0x20000AC")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlString : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060009E7 RID: 2535 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009E7")]
		[Address(RVA = "0x24F140", Offset = "0x24E540", VA = "0x1024F140")]
		private SqlString(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlString" /> structure using the specified string, locale id, and compare option values.</summary>
		/// <param name="data">The string to store.</param>
		/// <param name="lcid">Specifies the geographical locale and language for the new <see cref="T:System.Data.SqlTypes.SqlString" /> structure.</param>
		/// <param name="compareOptions">Specifies the compare options for the new <see cref="T:System.Data.SqlTypes.SqlString" /> structure.</param>
		// Token: 0x060009E8 RID: 2536 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009E8")]
		[Address(RVA = "0x24F170", Offset = "0x24E570", VA = "0x1024F170")]
		public SqlString(string data, int lcid, SqlCompareOptions compareOptions)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlString" /> structure using the specified string.</summary>
		/// <param name="data">The string to store.</param>
		// Token: 0x060009E9 RID: 2537 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009E9")]
		[Address(RVA = "0x24F030", Offset = "0x24E430", VA = "0x1024F030")]
		public SqlString(string data)
		{
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009EA")]
		[Address(RVA = "0x24F1F0", Offset = "0x24E5F0", VA = "0x1024F1F0")]
		private SqlString(int lcid, SqlCompareOptions compareOptions, string data, CompareInfo cmpInfo)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlString" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if <see cref="P:System.Data.SqlTypes.SqlString.Value" /> is <see cref="F:System.Data.SqlTypes.SqlString.Null" />. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0000659C File Offset: 0x0000479C
		[Token(Token = "0x17000162")]
		public bool IsNull
		{
			[Token(Token = "0x60009EB")]
			[Address(RVA = "0x24F270", Offset = "0x24E670", VA = "0x1024F270", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the string that is stored in this <see cref="T:System.Data.SqlTypes.SqlString" /> structure. This property is read-only.</summary>
		/// <returns>The string that is stored.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The value of the string is <see cref="F:System.Data.SqlTypes.SqlString.Null" />.</exception>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000163")]
		public string Value
		{
			[Token(Token = "0x60009EC")]
			[Address(RVA = "0x24F280", Offset = "0x24E680", VA = "0x1024F280")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009ED")]
		[Address(RVA = "0x24E980", Offset = "0x24DD80", VA = "0x1024E980")]
		private void SetCompareInfo()
		{
		}

		/// <summary>Converts the <see cref="T:System.String" /> parameter to a <see cref="T:System.Data.SqlTypes.SqlString" />.</summary>
		/// <param name="x">The <see cref="T:System.String" /> to be converted.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlString" /> that contains the value of the specified <see langword="String" />.</returns>
		// Token: 0x060009EE RID: 2542 RVA: 0x000065B4 File Offset: 0x000047B4
		[Token(Token = "0x60009EE")]
		[Address(RVA = "0x24F560", Offset = "0x24E960", VA = "0x1024F560")]
		public static implicit operator SqlString(string x)
		{
			return default(SqlString);
		}

		/// <summary>Converts a <see cref="T:System.Data.SqlTypes.SqlString" /> object to a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> with the same value as this <see cref="T:System.Data.SqlTypes.SqlString" /> structure.</returns>
		// Token: 0x060009EF RID: 2543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009EF")]
		[Address(RVA = "0x24EE70", Offset = "0x24E270", VA = "0x1024EE70", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Concatenates the two specified <see cref="T:System.Data.SqlTypes.SqlString" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlString" />.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlString" />.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlString" /> that contains the newly concatenated value representing the contents of the two <see cref="T:System.Data.SqlTypes.SqlString" /> parameters.</returns>
		// Token: 0x060009F0 RID: 2544 RVA: 0x000065CC File Offset: 0x000047CC
		[Token(Token = "0x60009F0")]
		[Address(RVA = "0x24F2E0", Offset = "0x24E6E0", VA = "0x1024F2E0")]
		public static SqlString operator +(SqlString x, SqlString y)
		{
			return default(SqlString);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000065E4 File Offset: 0x000047E4
		[Token(Token = "0x60009F1")]
		[Address(RVA = "0x24EA00", Offset = "0x24DE00", VA = "0x1024EA00")]
		private static int StringCompare(SqlString x, SqlString y)
		{
			return 0;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x000065FC File Offset: 0x000047FC
		[Token(Token = "0x60009F2")]
		[Address(RVA = "0x24E390", Offset = "0x24D790", VA = "0x1024E390")]
		private static SqlBoolean Compare(SqlString x, SqlString y, EComparison ecExpectedResult)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlString" /> operands to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlString" />.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlString" />.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlString" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009F3 RID: 2547 RVA: 0x00006614 File Offset: 0x00004814
		[Token(Token = "0x60009F3")]
		[Address(RVA = "0x24F450", Offset = "0x24E850", VA = "0x1024F450")]
		public static SqlBoolean operator ==(SqlString x, SqlString y)
		{
			return default(SqlBoolean);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009F4")]
		[Address(RVA = "0x24EE90", Offset = "0x24E290", VA = "0x1024EE90")]
		private static void ValidateSqlCompareOptions(SqlCompareOptions compareOptions)
		{
		}

		/// <summary>Gets the <see cref="T:System.Globalization.CompareOptions" /> enumeration equilvalent of the specified <see cref="T:System.Data.SqlTypes.SqlCompareOptions" /> value.</summary>
		/// <param name="compareOptions">A <see cref="T:System.Data.SqlTypes.SqlCompareOptions" /> value that describes the comparison options for this <see cref="T:System.Data.SqlTypes.SqlString" /> structure.</param>
		/// <returns>A <see langword="CompareOptions" /> value that corresponds to the <see langword="SqlCompareOptions" /> for this <see cref="T:System.Data.SqlTypes.SqlString" /> structure.</returns>
		// Token: 0x060009F5 RID: 2549 RVA: 0x0000662C File Offset: 0x0000482C
		[Token(Token = "0x60009F5")]
		[Address(RVA = "0x24E120", Offset = "0x24D520", VA = "0x1024E120")]
		public static CompareOptions CompareOptionsFromSqlCompareOptions(SqlCompareOptions compareOptions)
		{
			return CompareOptions.None;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00006644 File Offset: 0x00004844
		[Token(Token = "0x60009F6")]
		[Address(RVA = "0x24E6A0", Offset = "0x24DAA0", VA = "0x1024E6A0")]
		private bool FBinarySort()
		{
			return default(bool);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0000665C File Offset: 0x0000485C
		[Token(Token = "0x60009F7")]
		[Address(RVA = "0x24DF10", Offset = "0x24D310", VA = "0x1024DF10")]
		private static int CompareBinary(SqlString x, SqlString y)
		{
			return 0;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00006674 File Offset: 0x00004874
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x24DDE0", Offset = "0x24D1E0", VA = "0x1024DDE0")]
		private static int CompareBinary2(SqlString x, SqlString y)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlString" /> object to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than the object.  
		///
		///   Zero  
		///
		///   This instance is the same as the object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than the object  
		///
		///  -or-  
		///
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x060009F9 RID: 2553 RVA: 0x0000668C File Offset: 0x0000488C
		[Token(Token = "0x60009F9")]
		[Address(RVA = "0x24E1E0", Offset = "0x24D5E0", VA = "0x1024E1E0", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlString" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlString" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlString" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than the object.  
		///
		///   Zero  
		///
		///   This instance is the same as the object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than the object  
		///
		///  -or-  
		///
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x060009FA RID: 2554 RVA: 0x000066A4 File Offset: 0x000048A4
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x24E2E0", Offset = "0x24D6E0", VA = "0x1024E2E0")]
		public int CompareTo(SqlString value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlString.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlString" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if the object is an instance of <see cref="T:System.Data.SqlTypes.SqlString" /> and the two are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060009FB RID: 2555 RVA: 0x000066BC File Offset: 0x000048BC
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x24E4B0", Offset = "0x24D8B0", VA = "0x1024E4B0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Gets the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060009FC RID: 2556 RVA: 0x000066D4 File Offset: 0x000048D4
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x24E6C0", Offset = "0x24DAC0", VA = "0x1024E6C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x060009FD RID: 2557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FD")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x060009FE RID: 2558 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009FE")]
		[Address(RVA = "0x24ED20", Offset = "0x24E120", VA = "0x1024ED20", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x060009FF RID: 2559 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009FF")]
		[Address(RVA = "0x24EDF0", Offset = "0x24E1F0", VA = "0x1024EDF0", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000A00 RID: 2560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A00")]
		[Address(RVA = "0x24E930", Offset = "0x24DD30", VA = "0x1024E930")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A01")]
		[Address(RVA = "0x24EF10", Offset = "0x24E310", VA = "0x1024EF10")]
		static SqlString()
		{
		}

		// Token: 0x040003D8 RID: 984
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003D8")]
		private string m_value;

		// Token: 0x040003D9 RID: 985
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003D9")]
		private CompareInfo m_cmpInfo;

		// Token: 0x040003DA RID: 986
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003DA")]
		private int m_lcid;

		// Token: 0x040003DB RID: 987
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003DB")]
		private SqlCompareOptions m_flag;

		// Token: 0x040003DC RID: 988
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003DC")]
		private bool m_fNotNull;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlString" /> structure.</summary>
		// Token: 0x040003DD RID: 989
		[Token(Token = "0x40003DD")]
		public static readonly SqlString Null;

		// Token: 0x040003DE RID: 990
		[Token(Token = "0x40003DE")]
		internal static readonly UnicodeEncoding s_unicodeEncoding;

		/// <summary>Specifies that <see cref="T:System.Data.SqlTypes.SqlString" /> comparisons should ignore case.</summary>
		// Token: 0x040003DF RID: 991
		[Token(Token = "0x40003DF")]
		public static readonly int IgnoreCase;

		/// <summary>Specifies that the string comparison must ignore the character width.</summary>
		// Token: 0x040003E0 RID: 992
		[Token(Token = "0x40003E0")]
		public static readonly int IgnoreWidth;

		/// <summary>Specifies that the string comparison must ignore non-space combining characters, such as diacritics.</summary>
		// Token: 0x040003E1 RID: 993
		[Token(Token = "0x40003E1")]
		public static readonly int IgnoreNonSpace;

		/// <summary>Specifies that the string comparison must ignore the Kana type.</summary>
		// Token: 0x040003E2 RID: 994
		[Token(Token = "0x40003E2")]
		public static readonly int IgnoreKanaType;

		/// <summary>Specifies that sorts should be based on a characters numeric value instead of its alphabetical value.</summary>
		// Token: 0x040003E3 RID: 995
		[Token(Token = "0x40003E3")]
		public static readonly int BinarySort;

		/// <summary>Specifies that sorts should be based on a character's numeric value instead of its alphabetical value.</summary>
		// Token: 0x040003E4 RID: 996
		[Token(Token = "0x40003E4")]
		public static readonly int BinarySort2;

		// Token: 0x040003E5 RID: 997
		[Token(Token = "0x40003E5")]
		private static readonly SqlCompareOptions s_iDefaultFlag;

		// Token: 0x040003E6 RID: 998
		[Token(Token = "0x40003E6")]
		private static readonly CompareOptions s_iValidCompareOptionMask;

		// Token: 0x040003E7 RID: 999
		[Token(Token = "0x40003E7")]
		internal static readonly SqlCompareOptions s_iValidSqlCompareOptionMask;

		// Token: 0x040003E8 RID: 1000
		[Token(Token = "0x40003E8")]
		internal static readonly int s_lcidUSEnglish;

		// Token: 0x040003E9 RID: 1001
		[Token(Token = "0x40003E9")]
		private static readonly int s_lcidBinary;
	}
}

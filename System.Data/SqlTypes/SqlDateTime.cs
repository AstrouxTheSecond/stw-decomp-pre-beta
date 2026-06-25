using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents the date and time data ranging in value from January 1, 1753 to December 31, 9999 to an accuracy of 3.33 milliseconds to be stored in or retrieved from a database. The <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure has a different underlying data structure from its corresponding .NET Framework type, <see cref="T:System.DateTime" />, which can represent any time between 12:00:00 AM 1/1/0001 and 11:59:59 PM 12/31/9999, to the accuracy of 100 nanoseconds. <see cref="T:System.Data.SqlTypes.SqlDateTime" /> actually stores the relative difference to 00:00:00 AM 1/1/1900. Therefore, a conversion from "00:00:00 AM 1/1/1900" to an integer will return 0.</summary>
	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlDateTime : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A8")]
		[Address(RVA = "0x4DD870", Offset = "0x4DCC70", VA = "0x104DD870")]
		private SqlDateTime(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure using the specified <see cref="T:System.DateTime" /> value.</summary>
		/// <param name="value">A <see langword="DateTime" /> structure.</param>
		// Token: 0x060008A9 RID: 2217 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A9")]
		[Address(RVA = "0x4DD9B0", Offset = "0x4DCDB0", VA = "0x104DD9B0")]
		public SqlDateTime(DateTime value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure using the supplied parameters.</summary>
		/// <param name="dayTicks">An integer value that represents the date as ticks.</param>
		/// <param name="timeTicks">An integer value that represents the time as ticks.</param>
		// Token: 0x060008AA RID: 2218 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008AA")]
		[Address(RVA = "0x4DD890", Offset = "0x4DCC90", VA = "0x104DD890")]
		public SqlDateTime(int dayTicks, int timeTicks)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x000050B4 File Offset: 0x000032B4
		[Token(Token = "0x1700014B")]
		public bool IsNull
		{
			[Token(Token = "0x60008AB")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x000050CC File Offset: 0x000032CC
		[Token(Token = "0x60008AC")]
		[Address(RVA = "0x4DD220", Offset = "0x4DC620", VA = "0x104DD220")]
		private static TimeSpan ToTimeSpan(SqlDateTime value)
		{
			return default(TimeSpan);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x000050E4 File Offset: 0x000032E4
		[Token(Token = "0x60008AD")]
		[Address(RVA = "0x4DD070", Offset = "0x4DC470", VA = "0x104DD070")]
		private static DateTime ToDateTime(SqlDateTime value)
		{
			return default(DateTime);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x000050FC File Offset: 0x000032FC
		[Token(Token = "0x60008AE")]
		[Address(RVA = "0x4DCA50", Offset = "0x4DBE50", VA = "0x104DCA50")]
		private static SqlDateTime FromTimeSpan(TimeSpan value)
		{
			return default(SqlDateTime);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00005114 File Offset: 0x00003314
		[Token(Token = "0x60008AF")]
		[Address(RVA = "0x4DC940", Offset = "0x4DBD40", VA = "0x104DC940")]
		private static SqlDateTime FromDateTime(DateTime value)
		{
			return default(SqlDateTime);
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure. This property is read-only.</summary>
		/// <returns>The value of this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The exception that is thrown when the <see langword="Value" /> property of a <see cref="N:System.Data.SqlTypes" /> structure is set to null.</exception>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0000512C File Offset: 0x0000332C
		[Token(Token = "0x1700014C")]
		public DateTime Value
		{
			[Token(Token = "0x60008B0")]
			[Address(RVA = "0x4DDAE0", Offset = "0x4DCEE0", VA = "0x104DDAE0")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the number of ticks representing the date of this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</summary>
		/// <returns>The number of ticks representing the date that is contained in the <see cref="P:System.Data.SqlTypes.SqlDateTime.Value" /> property of this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The exception that is thrown when the <see langword="Value" /> property of a <see cref="N:System.Data.SqlTypes" /> structure is set to null.</exception>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00005144 File Offset: 0x00003344
		[Token(Token = "0x1700014D")]
		public int DayTicks
		{
			[Token(Token = "0x60008B1")]
			[Address(RVA = "0x4DDA20", Offset = "0x4DCE20", VA = "0x104DDA20")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the number of ticks representing the time of this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</summary>
		/// <returns>The number of ticks representing the time of this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</returns>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0000515C File Offset: 0x0000335C
		[Token(Token = "0x1700014E")]
		public int TimeTicks
		{
			[Token(Token = "0x60008B2")]
			[Address(RVA = "0x4DDA80", Offset = "0x4DCE80", VA = "0x104DDA80")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts a <see cref="T:System.DateTime" /> structure to a <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</summary>
		/// <param name="value">A <see langword="DateTime" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDateTime.Value" /> is equal to the combined <see cref="P:System.DateTime.Date" /> and <see cref="P:System.DateTime.TimeOfDay" /> properties of the supplied <see cref="T:System.DateTime" /> structure.</returns>
		// Token: 0x060008B3 RID: 2227 RVA: 0x00005174 File Offset: 0x00003374
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0x4DDC80", Offset = "0x4DD080", VA = "0x104DDC80")]
		public static implicit operator SqlDateTime(DateTime value)
		{
			return default(SqlDateTime);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure to a <see cref="T:System.String" />.</summary>
		/// <returns>A <see langword="String" /> representing the <see cref="P:System.Data.SqlTypes.SqlDateTime.Value" /> property of this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</returns>
		// Token: 0x060008B4 RID: 2228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B4")]
		[Address(RVA = "0x4DD160", Offset = "0x4DC560", VA = "0x104DD160", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structures to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if the two values are equal. Otherwise, <see langword="false" />.</returns>
		// Token: 0x060008B5 RID: 2229 RVA: 0x0000518C File Offset: 0x0000338C
		[Token(Token = "0x60008B5")]
		[Address(RVA = "0x4DDB80", Offset = "0x4DCF80", VA = "0x104DDB80")]
		public static SqlBoolean operator ==(SqlDateTime x, SqlDateTime y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008B6 RID: 2230 RVA: 0x000051A4 File Offset: 0x000033A4
		[Token(Token = "0x60008B6")]
		[Address(RVA = "0x4DDCB0", Offset = "0x4DD0B0", VA = "0x104DDCB0")]
		public static SqlBoolean operator <(SqlDateTime x, SqlDateTime y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlBoolean" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008B7 RID: 2231 RVA: 0x000051BC File Offset: 0x000033BC
		[Token(Token = "0x60008B7")]
		[Address(RVA = "0x4DDBF0", Offset = "0x4DCFF0", VA = "0x104DDBF0")]
		public static SqlBoolean operator >(SqlDateTime x, SqlDateTime y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008B8 RID: 2232 RVA: 0x000051D4 File Offset: 0x000033D4
		[Token(Token = "0x60008B8")]
		[Address(RVA = "0x4DCD60", Offset = "0x4DC160", VA = "0x104DCD60")]
		public static SqlBoolean LessThan(SqlDateTime x, SqlDateTime y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008B9 RID: 2233 RVA: 0x000051EC File Offset: 0x000033EC
		[Token(Token = "0x60008B9")]
		[Address(RVA = "0x4DCCE0", Offset = "0x4DC0E0", VA = "0x104DCCE0")]
		public static SqlBoolean GreaterThan(SqlDateTime x, SqlDateTime y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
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
		///  The object is a null reference (<see langword="Nothing" /> as Visual Basic).</returns>
		// Token: 0x060008BA RID: 2234 RVA: 0x00005204 File Offset: 0x00003404
		[Token(Token = "0x60008BA")]
		[Address(RVA = "0x4DC580", Offset = "0x4DB980", VA = "0x104DC580", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure to the supplied <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than <see cref="T:System.Data.SqlTypes.SqlDateTime" />.  
		///
		///   Zero  
		///
		///   This instance is the same as <see cref="T:System.Data.SqlTypes.SqlDateTime" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <see cref="T:System.Data.SqlTypes.SqlDateTime" />  
		///
		///  -or-  
		///
		///  <see cref="T:System.Data.SqlTypes.SqlDateTime" /> is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x060008BB RID: 2235 RVA: 0x0000521C File Offset: 0x0000341C
		[Token(Token = "0x60008BB")]
		[Address(RVA = "0x4DC680", Offset = "0x4DBA80", VA = "0x104DC680")]
		public int CompareTo(SqlDateTime value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlDateTime.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlDateTime" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if the object is an instance of <see cref="T:System.Data.SqlTypes.SqlDateTime" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x060008BC RID: 2236 RVA: 0x00005234 File Offset: 0x00003434
		[Token(Token = "0x60008BC")]
		[Address(RVA = "0x4DC7F0", Offset = "0x4DBBF0", VA = "0x104DC7F0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Gets the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060008BD RID: 2237 RVA: 0x0000524C File Offset: 0x0000344C
		[Token(Token = "0x60008BD")]
		[Address(RVA = "0x4DCC50", Offset = "0x4DC050", VA = "0x104DCC50", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x060008BE RID: 2238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x060008BF RID: 2239 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0x4DCDE0", Offset = "0x4DC1E0", VA = "0x104DCDE0", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x060008C0 RID: 2240 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008C0")]
		[Address(RVA = "0x4DCF80", Offset = "0x4DC380", VA = "0x104DCF80", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x060008C1 RID: 2241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0x4DCC90", Offset = "0x4DC090", VA = "0x104DCC90")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x4DD2B0", Offset = "0x4DC6B0", VA = "0x104DD2B0")]
		static SqlDateTime()
		{
		}

		// Token: 0x04000345 RID: 837
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000345")]
		private bool m_fNotNull;

		// Token: 0x04000346 RID: 838
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000346")]
		private int m_day;

		// Token: 0x04000347 RID: 839
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000347")]
		private int m_time;

		// Token: 0x04000348 RID: 840
		[Token(Token = "0x4000348")]
		private static readonly double s_SQLTicksPerMillisecond;

		/// <summary>A constant whose value is the number of ticks equivalent to one second.</summary>
		// Token: 0x04000349 RID: 841
		[Token(Token = "0x4000349")]
		public static readonly int SQLTicksPerSecond;

		/// <summary>A constant whose value is the number of ticks equivalent to one minute.</summary>
		// Token: 0x0400034A RID: 842
		[Token(Token = "0x400034A")]
		public static readonly int SQLTicksPerMinute;

		/// <summary>A constant whose value is the number of ticks equivalent to one hour.</summary>
		// Token: 0x0400034B RID: 843
		[Token(Token = "0x400034B")]
		public static readonly int SQLTicksPerHour;

		// Token: 0x0400034C RID: 844
		[Token(Token = "0x400034C")]
		private static readonly int s_SQLTicksPerDay;

		// Token: 0x0400034D RID: 845
		[Token(Token = "0x400034D")]
		private static readonly long s_ticksPerSecond;

		// Token: 0x0400034E RID: 846
		[Token(Token = "0x400034E")]
		private static readonly DateTime s_SQLBaseDate;

		// Token: 0x0400034F RID: 847
		[Token(Token = "0x400034F")]
		private static readonly long s_SQLBaseDateTicks;

		// Token: 0x04000350 RID: 848
		[Token(Token = "0x4000350")]
		private static readonly int s_minYear;

		// Token: 0x04000351 RID: 849
		[Token(Token = "0x4000351")]
		private static readonly int s_maxYear;

		// Token: 0x04000352 RID: 850
		[Token(Token = "0x4000352")]
		private static readonly int s_minDay;

		// Token: 0x04000353 RID: 851
		[Token(Token = "0x4000353")]
		private static readonly int s_maxDay;

		// Token: 0x04000354 RID: 852
		[Token(Token = "0x4000354")]
		private static readonly int s_minTime;

		// Token: 0x04000355 RID: 853
		[Token(Token = "0x4000355")]
		private static readonly int s_maxTime;

		// Token: 0x04000356 RID: 854
		[Token(Token = "0x4000356")]
		private static readonly int s_dayBase;

		// Token: 0x04000357 RID: 855
		[Token(Token = "0x4000357")]
		private static readonly int[] s_daysToMonth365;

		// Token: 0x04000358 RID: 856
		[Token(Token = "0x4000358")]
		private static readonly int[] s_daysToMonth366;

		// Token: 0x04000359 RID: 857
		[Token(Token = "0x4000359")]
		private static readonly DateTime s_minDateTime;

		// Token: 0x0400035A RID: 858
		[Token(Token = "0x400035A")]
		private static readonly DateTime s_maxDateTime;

		// Token: 0x0400035B RID: 859
		[Token(Token = "0x400035B")]
		private static readonly TimeSpan s_minTimeSpan;

		// Token: 0x0400035C RID: 860
		[Token(Token = "0x400035C")]
		private static readonly TimeSpan s_maxTimeSpan;

		// Token: 0x0400035D RID: 861
		[Token(Token = "0x400035D")]
		private static readonly string s_ISO8601_DateTimeFormat;

		// Token: 0x0400035E RID: 862
		[Token(Token = "0x400035E")]
		private static readonly string[] s_dateTimeFormats;

		/// <summary>Represents the minimum valid date value for a <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</summary>
		// Token: 0x0400035F RID: 863
		[Token(Token = "0x400035F")]
		public static readonly SqlDateTime MinValue;

		/// <summary>Represents the maximum valid date value for a <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</summary>
		// Token: 0x04000360 RID: 864
		[Token(Token = "0x4000360")]
		public static readonly SqlDateTime MaxValue;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlDateTime" /> structure.</summary>
		// Token: 0x04000361 RID: 865
		[Token(Token = "0x4000361")]
		public static readonly SqlDateTime Null;
	}
}

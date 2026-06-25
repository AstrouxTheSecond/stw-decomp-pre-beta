using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Provides information about a specific culture (called a locale for unmanaged code development). The information includes the names for the culture, the writing system, the calendar used, the sort order of strings, and formatting for dates and numbers.</summary>
	// Token: 0x020002EC RID: 748
	[Token(Token = "0x20002EC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	[StructLayout(0)]
	public class CultureInfo : ICloneable, IFormatProvider
	{
		/// <summary>Gets the <see cref="T:System.Globalization.CultureInfo" /> object that is culture-independent (invariant).</summary>
		/// <returns>The object that is culture-independent (invariant).</returns>
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000388")]
		public static CultureInfo InvariantCulture
		{
			[Token(Token = "0x6001AA7")]
			[Address(RVA = "0xA6ECB0", Offset = "0xA6E0B0", VA = "0x10A6ECB0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Globalization.CultureInfo" /> object that represents the culture used by the current thread.</summary>
		/// <returns>An object that represents the culture used by the current thread.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is set to <see langword="null" />.</exception>
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000389")]
		public static CultureInfo CurrentCulture
		{
			[Token(Token = "0x6001AA8")]
			[Address(RVA = "0xA6E9E0", Offset = "0xA6DDE0", VA = "0x10A6E9E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Globalization.CultureInfo" /> object that represents the current user interface culture used by the Resource Manager to look up culture-specific resources at run time.</summary>
		/// <returns>The culture used by the Resource Manager to look up culture-specific resources at run time.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is set to a culture name that cannot be used to locate a resource file. Resource filenames can include only letters, numbers, hyphens, or underscores.</exception>
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700038A")]
		public static CultureInfo CurrentUICulture
		{
			[Token(Token = "0x6001AA9")]
			[Address(RVA = "0xA6EA00", Offset = "0xA6DE00", VA = "0x10A6EA00")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AAA")]
		[Address(RVA = "0xA6B4C0", Offset = "0xA6A8C0", VA = "0x10A6B4C0")]
		internal static CultureInfo ConstructCurrentCulture()
		{
			return null;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AAB")]
		[Address(RVA = "0xA6B690", Offset = "0xA6AA90", VA = "0x10A6B690")]
		internal static CultureInfo ConstructCurrentUICulture()
		{
			return null;
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700038B")]
		internal string Territory
		{
			[Token(Token = "0x6001AAC")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the culture identifier for the current <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <returns>The culture identifier for the current <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x00011E98 File Offset: 0x00010098
		[Token(Token = "0x1700038C")]
		public virtual int LCID
		{
			[Token(Token = "0x6001AAD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the culture name in the format languagecode2-country/regioncode2.</summary>
		/// <returns>The culture name in the format languagecode2-country/regioncode2. languagecode2 is a lowercase two-letter code derived from ISO 639-1. country/regioncode2 is derived from ISO 3166 and usually consists of two uppercase letters, or a BCP-47 language tag.</returns>
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700038D")]
		public virtual string Name
		{
			[Token(Token = "0x6001AAE")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the default calendar used by the culture.</summary>
		/// <returns>A <see cref="T:System.Globalization.Calendar" /> that represents the default calendar used by the culture.</returns>
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700038E")]
		public virtual Calendar Calendar
		{
			[Token(Token = "0x6001AAF")]
			[Address(RVA = "0xA6E830", Offset = "0xA6DC30", VA = "0x10A6E830", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Globalization.CultureInfo" /> that represents the parent culture of the current <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <returns>The <see cref="T:System.Globalization.CultureInfo" /> that represents the parent culture of the current <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700038F")]
		public virtual CultureInfo Parent
		{
			[Token(Token = "0x6001AB0")]
			[Address(RVA = "0xA6EDC0", Offset = "0xA6E1C0", VA = "0x10A6EDC0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Globalization.TextInfo" /> that defines the writing system associated with the culture.</summary>
		/// <returns>The <see cref="T:System.Globalization.TextInfo" /> that defines the writing system associated with the culture.</returns>
		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000390")]
		public virtual TextInfo TextInfo
		{
			[Token(Token = "0x6001AB1")]
			[Address(RVA = "0xA6EFC0", Offset = "0xA6E3C0", VA = "0x10A6EFC0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a copy of the current <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <returns>A copy of the current <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x06001AB2 RID: 6834 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AB2")]
		[Address(RVA = "0xA6B2B0", Offset = "0xA6A6B0", VA = "0x10A6B2B0", Slot = "11")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Determines whether the specified object is the same culture as the current <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <param name="value">The object to compare with the current <see cref="T:System.Globalization.CultureInfo" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is the same culture as the current <see cref="T:System.Globalization.CultureInfo" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001AB3 RID: 6835 RVA: 0x00011EB0 File Offset: 0x000100B0
		[Token(Token = "0x6001AB3")]
		[Address(RVA = "0xA6D750", Offset = "0xA6CB50", VA = "0x10A6D750", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Gets the list of supported cultures filtered by the specified <see cref="T:System.Globalization.CultureTypes" /> parameter.</summary>
		/// <param name="types">A bitwise combination of the enumeration values that filter the cultures to retrieve.</param>
		/// <returns>An array that contains the cultures specified by the <paramref name="types" /> parameter. The array of cultures is unsorted.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="types" /> specifies an invalid combination of <see cref="T:System.Globalization.CultureTypes" /> values.</exception>
		// Token: 0x06001AB4 RID: 6836 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AB4")]
		[Address(RVA = "0xA6DBF0", Offset = "0xA6CFF0", VA = "0x10A6DBF0")]
		public static CultureInfo[] GetCultures(CultureTypes types)
		{
			return null;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00011EC8 File Offset: 0x000100C8
		[Token(Token = "0x6001AB5")]
		[Address(RVA = "0xA6DF70", Offset = "0xA6D370", VA = "0x10A6DF70")]
		private CultureInfo.Data GetTextInfoData()
		{
			return default(CultureInfo.Data);
		}

		/// <summary>Serves as a hash function for the current <see cref="T:System.Globalization.CultureInfo" />, suitable for hashing algorithms and data structures, such as a hash table.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x06001AB6 RID: 6838 RVA: 0x00011EE0 File Offset: 0x000100E0
		[Token(Token = "0x6001AB6")]
		[Address(RVA = "0xA6DF50", Offset = "0xA6D350", VA = "0x10A6DF50", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a string containing the name of the current <see cref="T:System.Globalization.CultureInfo" /> in the format languagecode2-country/regioncode2.</summary>
		/// <returns>A string containing the name of the current <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x06001AB7 RID: 6839 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AB7")]
		[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Globalization.CompareInfo" /> that defines how to compare strings for the culture.</summary>
		/// <returns>The <see cref="T:System.Globalization.CompareInfo" /> that defines how to compare strings for the culture.</returns>
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000391")]
		public virtual CompareInfo CompareInfo
		{
			[Token(Token = "0x6001AB8")]
			[Address(RVA = "0xA6E8B0", Offset = "0xA6DCB0", VA = "0x10A6E8B0", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Globalization.CultureInfo" /> represents a neutral culture.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Globalization.CultureInfo" /> represents a neutral culture; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x00011EF8 File Offset: 0x000100F8
		[Token(Token = "0x17000392")]
		public virtual bool IsNeutralCulture
		{
			[Token(Token = "0x6001AB9")]
			[Address(RVA = "0xA6ED00", Offset = "0xA6E100", VA = "0x10A6ED00", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ABA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void CheckNeutral()
		{
		}

		/// <summary>Gets or sets a <see cref="T:System.Globalization.NumberFormatInfo" /> that defines the culturally appropriate format of displaying numbers, currency, and percentage.</summary>
		/// <returns>A <see cref="T:System.Globalization.NumberFormatInfo" /> that defines the culturally appropriate format of displaying numbers, currency, and percentage.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is set to null.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Globalization.CultureInfo.NumberFormat" /> property or any of the <see cref="T:System.Globalization.NumberFormatInfo" /> properties is set, and the <see cref="T:System.Globalization.CultureInfo" /> is read-only.</exception>
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001ABC RID: 6844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000393")]
		public virtual NumberFormatInfo NumberFormat
		{
			[Token(Token = "0x6001ABB")]
			[Address(RVA = "0xA6ED40", Offset = "0xA6E140", VA = "0x10A6ED40", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001ABC")]
			[Address(RVA = "0xA6F400", Offset = "0xA6E800", VA = "0x10A6F400", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Globalization.DateTimeFormatInfo" /> that defines the culturally appropriate format of displaying dates and times.</summary>
		/// <returns>A <see cref="T:System.Globalization.DateTimeFormatInfo" /> that defines the culturally appropriate format of displaying dates and times.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is set to null.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Globalization.CultureInfo.DateTimeFormat" /> property or any of the <see cref="T:System.Globalization.DateTimeFormatInfo" /> properties is set, and the <see cref="T:System.Globalization.CultureInfo" /> is read-only.</exception>
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001ABE RID: 6846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000394")]
		public virtual DateTimeFormatInfo DateTimeFormat
		{
			[Token(Token = "0x6001ABD")]
			[Address(RVA = "0xA6EA20", Offset = "0xA6DE20", VA = "0x10A6EA20", Slot = "16")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001ABE")]
			[Address(RVA = "0xA6F350", Offset = "0xA6E750", VA = "0x10A6F350", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets the culture name in the format languagefull [country/regionfull] in English.</summary>
		/// <returns>The culture name in the format languagefull [country/regionfull] in English, where languagefull is the full name of the language and country/regionfull is the full name of the country/region.</returns>
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000395")]
		public virtual string EnglishName
		{
			[Token(Token = "0x6001ABF")]
			[Address(RVA = "0xA6EBA0", Offset = "0xA6DFA0", VA = "0x10A6EBA0", Slot = "18")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Globalization.CultureInfo" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Globalization.CultureInfo" /> is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x00011F10 File Offset: 0x00010110
		[Token(Token = "0x17000396")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6001AC0")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that defines how to format the specified type.</summary>
		/// <param name="formatType">The <see cref="T:System.Type" /> for which to get a formatting object. This method only supports the <see cref="T:System.Globalization.NumberFormatInfo" /> and <see cref="T:System.Globalization.DateTimeFormatInfo" /> types.</param>
		/// <returns>The value of the <see cref="P:System.Globalization.CultureInfo.NumberFormat" /> property, which is a <see cref="T:System.Globalization.NumberFormatInfo" /> containing the default number format information for the current <see cref="T:System.Globalization.CultureInfo" />, if <paramref name="formatType" /> is the <see cref="T:System.Type" /> object for the <see cref="T:System.Globalization.NumberFormatInfo" /> class.  
		///  -or-  
		///  The value of the <see cref="P:System.Globalization.CultureInfo.DateTimeFormat" /> property, which is a <see cref="T:System.Globalization.DateTimeFormatInfo" /> containing the default date and time format information for the current <see cref="T:System.Globalization.CultureInfo" />, if <paramref name="formatType" /> is the <see cref="T:System.Type" /> object for the <see cref="T:System.Globalization.DateTimeFormatInfo" /> class.  
		///  -or-  
		///  null, if <paramref name="formatType" /> is any other object.</returns>
		// Token: 0x06001AC1 RID: 6849 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AC1")]
		[Address(RVA = "0xA6DE70", Offset = "0xA6D270", VA = "0x10A6DE70", Slot = "19")]
		public virtual object GetFormat(Type formatType)
		{
			return null;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AC2")]
		[Address(RVA = "0xA6B7C0", Offset = "0xA6ABC0", VA = "0x10A6B7C0")]
		private void Construct()
		{
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00011F28 File Offset: 0x00010128
		[Token(Token = "0x6001AC3")]
		[Address(RVA = "0xA6E750", Offset = "0xA6DB50", VA = "0x10A6E750")]
		private bool construct_internal_locale_from_lcid(int lcid)
		{
			return default(bool);
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x00011F40 File Offset: 0x00010140
		[Token(Token = "0x6001AC4")]
		[Address(RVA = "0xA6E770", Offset = "0xA6DB70", VA = "0x10A6E770")]
		private bool construct_internal_locale_from_name(string name)
		{
			return default(bool);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AC5")]
		[Address(RVA = "0xA6F1F0", Offset = "0xA6E5F0", VA = "0x10A6F1F0")]
		private static string get_current_locale_name()
		{
			return null;
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AC6")]
		[Address(RVA = "0xA6F330", Offset = "0xA6E730", VA = "0x10A6F330")]
		private static CultureInfo[] internal_get_cultures(bool neutral, bool specific, bool installed)
		{
			return null;
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AC7")]
		[Address(RVA = "0xA6B6E0", Offset = "0xA6AAE0", VA = "0x10A6B6E0")]
		private void ConstructInvariant(bool read_only)
		{
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AC8")]
		[Address(RVA = "0xA6D6F0", Offset = "0xA6CAF0", VA = "0x10A6D6F0")]
		private TextInfo CreateTextInfo(bool readOnly)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureInfo" /> class based on the culture specified by the culture identifier.</summary>
		/// <param name="culture">A predefined <see cref="T:System.Globalization.CultureInfo" /> identifier, <see cref="P:System.Globalization.CultureInfo.LCID" /> property of an existing <see cref="T:System.Globalization.CultureInfo" /> object, or Windows-only culture identifier.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="culture" /> is less than zero.</exception>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="culture" /> is not a valid culture identifier. See the Notes to Callers section for more information.</exception>
		// Token: 0x06001AC9 RID: 6857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AC9")]
		[Address(RVA = "0xA6E300", Offset = "0xA6D700", VA = "0x10A6E300")]
		public CultureInfo(int culture)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureInfo" /> class based on the culture specified by the culture identifier and on the Boolean that specifies whether to use the user-selected culture settings from the system.</summary>
		/// <param name="culture">A predefined <see cref="T:System.Globalization.CultureInfo" /> identifier, <see cref="P:System.Globalization.CultureInfo.LCID" /> property of an existing <see cref="T:System.Globalization.CultureInfo" /> object, or Windows-only culture identifier.</param>
		/// <param name="useUserOverride">A Boolean that denotes whether to use the user-selected culture settings (<see langword="true" />) or the default culture settings (<see langword="false" />).</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="culture" /> is less than zero.</exception>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="culture" /> is not a valid culture identifier. See the Notes to Callers section for more information.</exception>
		// Token: 0x06001ACA RID: 6858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ACA")]
		[Address(RVA = "0xA6E2E0", Offset = "0xA6D6E0", VA = "0x10A6E2E0")]
		public CultureInfo(int culture, bool useUserOverride)
		{
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ACB")]
		[Address(RVA = "0xA6E320", Offset = "0xA6D720", VA = "0x10A6E320")]
		private CultureInfo(int culture, bool useUserOverride, bool read_only)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureInfo" /> class based on the culture specified by name.</summary>
		/// <param name="name">A predefined <see cref="T:System.Globalization.CultureInfo" /> name, <see cref="P:System.Globalization.CultureInfo.Name" /> of an existing <see cref="T:System.Globalization.CultureInfo" />, or Windows-only culture name. <paramref name="name" /> is not case-sensitive.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is null.</exception>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="name" /> is not a valid culture name. For more information, see the Notes to Callers section.</exception>
		// Token: 0x06001ACC RID: 6860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ACC")]
		[Address(RVA = "0xA6E550", Offset = "0xA6D950", VA = "0x10A6E550")]
		public CultureInfo(string name)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureInfo" /> class based on the culture specified by name and on the Boolean that specifies whether to use the user-selected culture settings from the system.</summary>
		/// <param name="name">A predefined <see cref="T:System.Globalization.CultureInfo" /> name, <see cref="P:System.Globalization.CultureInfo.Name" /> of an existing <see cref="T:System.Globalization.CultureInfo" />, or Windows-only culture name. <paramref name="name" /> is not case-sensitive.</param>
		/// <param name="useUserOverride">A Boolean that denotes whether to use the user-selected culture settings (<see langword="true" />) or the default culture settings (<see langword="false" />).</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is null.</exception>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="name" /> is not a valid culture name. See the Notes to Callers section for more information.</exception>
		// Token: 0x06001ACD RID: 6861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ACD")]
		[Address(RVA = "0xA6E510", Offset = "0xA6D910", VA = "0x10A6E510")]
		public CultureInfo(string name, bool useUserOverride)
		{
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ACE")]
		[Address(RVA = "0xA6E570", Offset = "0xA6D970", VA = "0x10A6E570")]
		private CultureInfo(string name, bool useUserOverride, bool read_only)
		{
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ACF")]
		[Address(RVA = "0xA6E530", Offset = "0xA6D930", VA = "0x10A6E530")]
		private CultureInfo()
		{
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AD0")]
		[Address(RVA = "0xA6F200", Offset = "0xA6E600", VA = "0x10A6F200")]
		private static void insert_into_shared_tables(CultureInfo c)
		{
		}

		/// <summary>Retrieves a cached, read-only instance of a culture by using the specified culture identifier.</summary>
		/// <param name="culture">A locale identifier (LCID).</param>
		/// <returns>A read-only <see cref="T:System.Globalization.CultureInfo" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="culture" /> is less than zero.</exception>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="culture" /> specifies a culture that is not supported. See the Notes to Caller section for more information.</exception>
		// Token: 0x06001AD1 RID: 6865 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD1")]
		[Address(RVA = "0xA6D7C0", Offset = "0xA6CBC0", VA = "0x10A6D7C0")]
		public static CultureInfo GetCultureInfo(int culture)
		{
			return null;
		}

		/// <summary>Retrieves a cached, read-only instance of a culture using the specified culture name.</summary>
		/// <param name="name">The name of a culture. <paramref name="name" /> is not case-sensitive.</param>
		/// <returns>A read-only <see cref="T:System.Globalization.CultureInfo" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is null.</exception>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="name" /> specifies a culture that is not supported. See the Notes to Callers section for more information.</exception>
		// Token: 0x06001AD2 RID: 6866 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD2")]
		[Address(RVA = "0xA6D9E0", Offset = "0xA6CDE0", VA = "0x10A6D9E0")]
		public static CultureInfo GetCultureInfo(string name)
		{
			return null;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD3")]
		[Address(RVA = "0xA6B970", Offset = "0xA6AD70", VA = "0x10A6B970")]
		internal static CultureInfo CreateCulture(string name, bool reference)
		{
			return null;
		}

		/// <summary>Creates a <see cref="T:System.Globalization.CultureInfo" /> that represents the specific culture that is associated with the specified name.</summary>
		/// <param name="name">A predefined <see cref="T:System.Globalization.CultureInfo" /> name or the name of an existing <see cref="T:System.Globalization.CultureInfo" /> object. <paramref name="name" /> is not case-sensitive.</param>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> object that represents:  
		///  The invariant culture, if <paramref name="name" /> is an empty string ("").  
		///  -or-  
		///  The specific culture associated with <paramref name="name" />, if <paramref name="name" /> is a neutral culture.  
		///  -or-  
		///  The culture specified by <paramref name="name" />, if <paramref name="name" /> is already a specific culture.</returns>
		/// <exception cref="T:System.Globalization.CultureNotFoundException">
		///   <paramref name="name" /> is not a valid culture name.  
		/// -or-  
		/// The culture specified by <paramref name="name" /> does not have a specific culture associated with it.</exception>
		/// <exception cref="T:System.NullReferenceException">
		///   <paramref name="name" /> is null.</exception>
		// Token: 0x06001AD4 RID: 6868 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD4")]
		[Address(RVA = "0xA6D490", Offset = "0xA6C890", VA = "0x10A6D490")]
		public static CultureInfo CreateSpecificCulture(string name)
		{
			return null;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD5")]
		[Address(RVA = "0xA6BA30", Offset = "0xA6AE30", VA = "0x10A6BA30")]
		private static CultureInfo CreateSpecificCultureFromNeutral(string name)
		{
			return null;
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x00011F58 File Offset: 0x00010158
		[Token(Token = "0x17000397")]
		internal int CalendarType
		{
			[Token(Token = "0x6001AD6")]
			[Address(RVA = "0xA6E790", Offset = "0xA6DB90", VA = "0x10A6E790")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD7")]
		[Address(RVA = "0xA6B7E0", Offset = "0xA6ABE0", VA = "0x10A6B7E0")]
		private static Calendar CreateCalendar(int calendarType)
		{
			return null;
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AD8")]
		[Address(RVA = "0xA6B9D0", Offset = "0xA6ADD0", VA = "0x10A6B9D0")]
		private static Exception CreateNotFoundException(string name)
		{
			return null;
		}

		/// <summary>Gets or sets the default culture for threads in the current application domain.</summary>
		/// <returns>The default culture for threads in the current application domain, or <see langword="null" /> if the current system culture is the default thread culture in the application domain.</returns>
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000398")]
		public static CultureInfo DefaultThreadCurrentCulture
		{
			[Token(Token = "0x6001AD9")]
			[Address(RVA = "0xA6EB00", Offset = "0xA6DF00", VA = "0x10A6EB00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the default UI culture for threads in the current application domain.</summary>
		/// <returns>The default UI culture for threads in the current application domain, or <see langword="null" /> if the current system UI culture is the default thread UI culture in the application domain.</returns>
		/// <exception cref="T:System.ArgumentException">In a set operation, the <see cref="P:System.Globalization.CultureInfo.Name" /> property value is invalid.</exception>
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000399")]
		public static CultureInfo DefaultThreadCurrentUICulture
		{
			[Token(Token = "0x6001ADA")]
			[Address(RVA = "0xA6EB50", Offset = "0xA6DF50", VA = "0x10A6EB50")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700039A")]
		internal string SortName
		{
			[Token(Token = "0x6001ADB")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700039B")]
		internal static CultureInfo UserDefaultUICulture
		{
			[Token(Token = "0x6001ADC")]
			[Address(RVA = "0xA6F160", Offset = "0xA6E560", VA = "0x10A6F160")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700039C")]
		internal static CultureInfo UserDefaultCulture
		{
			[Token(Token = "0x6001ADD")]
			[Address(RVA = "0xA6F110", Offset = "0xA6E510", VA = "0x10A6F110")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ADE")]
		[Address(RVA = "0xA6B160", Offset = "0xA6A560", VA = "0x10A6B160")]
		internal static void CheckDomainSafetyObject(object obj, object container)
		{
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x00011F70 File Offset: 0x00010170
		[Token(Token = "0x1700039D")]
		internal bool HasInvariantCultureName
		{
			[Token(Token = "0x6001ADF")]
			[Address(RVA = "0xA6EBD0", Offset = "0xA6DFD0", VA = "0x10A6EBD0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x00011F88 File Offset: 0x00010188
		[Token(Token = "0x6001AE0")]
		[Address(RVA = "0xA6DF90", Offset = "0xA6D390", VA = "0x10A6DF90")]
		internal static bool VerifyCultureName(string cultureName, bool throwException)
		{
			return default(bool);
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001AE1")]
		[Address(RVA = "0xA6E090", Offset = "0xA6D490", VA = "0x10A6E090")]
		static CultureInfo()
		{
		}

		// Token: 0x04000EF0 RID: 3824
		[Token(Token = "0x4000EF0")]
		private static CultureInfo invariant_culture_info;

		// Token: 0x04000EF1 RID: 3825
		[Token(Token = "0x4000EF1")]
		private static object shared_table_lock;

		// Token: 0x04000EF2 RID: 3826
		[Token(Token = "0x4000EF2")]
		private static CultureInfo default_current_culture;

		// Token: 0x04000EF3 RID: 3827
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000EF3")]
		private bool m_isReadOnly;

		// Token: 0x04000EF4 RID: 3828
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000EF4")]
		private int cultureID;

		// Token: 0x04000EF5 RID: 3829
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000EF5")]
		[NonSerialized]
		private int parent_lcid;

		// Token: 0x04000EF6 RID: 3830
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000EF6")]
		[NonSerialized]
		private int datetime_index;

		// Token: 0x04000EF7 RID: 3831
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000EF7")]
		[NonSerialized]
		private int number_index;

		// Token: 0x04000EF8 RID: 3832
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000EF8")]
		[NonSerialized]
		private int default_calendar_type;

		// Token: 0x04000EF9 RID: 3833
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000EF9")]
		private bool m_useUserOverride;

		// Token: 0x04000EFA RID: 3834
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000EFA")]
		internal NumberFormatInfo numInfo;

		// Token: 0x04000EFB RID: 3835
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000EFB")]
		internal DateTimeFormatInfo dateTimeInfo;

		// Token: 0x04000EFC RID: 3836
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000EFC")]
		private TextInfo textInfo;

		// Token: 0x04000EFD RID: 3837
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000EFD")]
		internal string m_name;

		// Token: 0x04000EFE RID: 3838
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000EFE")]
		[NonSerialized]
		private string englishname;

		// Token: 0x04000EFF RID: 3839
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000EFF")]
		[NonSerialized]
		private string nativename;

		// Token: 0x04000F00 RID: 3840
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000F00")]
		[NonSerialized]
		private string iso3lang;

		// Token: 0x04000F01 RID: 3841
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000F01")]
		[NonSerialized]
		private string iso2lang;

		// Token: 0x04000F02 RID: 3842
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000F02")]
		[NonSerialized]
		private string win3lang;

		// Token: 0x04000F03 RID: 3843
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000F03")]
		[NonSerialized]
		private string territory;

		// Token: 0x04000F04 RID: 3844
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000F04")]
		[NonSerialized]
		private string[] native_calendar_names;

		// Token: 0x04000F05 RID: 3845
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000F05")]
		private CompareInfo compareInfo;

		// Token: 0x04000F06 RID: 3846
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000F06")]
		[NonSerialized]
		private unsafe readonly void* textinfo_data;

		// Token: 0x04000F07 RID: 3847
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000F07")]
		private int m_dataItem;

		// Token: 0x04000F08 RID: 3848
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000F08")]
		private Calendar calendar;

		// Token: 0x04000F09 RID: 3849
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000F09")]
		[NonSerialized]
		private CultureInfo parent_culture;

		// Token: 0x04000F0A RID: 3850
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000F0A")]
		[NonSerialized]
		private bool constructed;

		// Token: 0x04000F0B RID: 3851
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000F0B")]
		[NonSerialized]
		internal byte[] cached_serialized_form;

		// Token: 0x04000F0C RID: 3852
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000F0C")]
		[NonSerialized]
		internal CultureData m_cultureData;

		// Token: 0x04000F0D RID: 3853
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000F0D")]
		[NonSerialized]
		internal bool m_isInherited;

		// Token: 0x04000F0E RID: 3854
		[Token(Token = "0x4000F0E")]
		internal const int InvariantCultureId = 127;

		// Token: 0x04000F0F RID: 3855
		[Token(Token = "0x4000F0F")]
		private const int CalendarTypeBits = 8;

		// Token: 0x04000F10 RID: 3856
		[Token(Token = "0x4000F10")]
		private const string MSG_READONLY = "This instance is read only";

		// Token: 0x04000F11 RID: 3857
		[Token(Token = "0x4000F11")]
		private static CultureInfo s_DefaultThreadCurrentUICulture;

		// Token: 0x04000F12 RID: 3858
		[Token(Token = "0x4000F12")]
		private static CultureInfo s_DefaultThreadCurrentCulture;

		// Token: 0x04000F13 RID: 3859
		[Token(Token = "0x4000F13")]
		private static Dictionary<int, CultureInfo> shared_by_number;

		// Token: 0x04000F14 RID: 3860
		[Token(Token = "0x4000F14")]
		private static Dictionary<string, CultureInfo> shared_by_name;

		// Token: 0x04000F15 RID: 3861
		[Token(Token = "0x4000F15")]
		internal static readonly bool IsTaiwanSku;

		// Token: 0x020002ED RID: 749
		[Token(Token = "0x20002ED")]
		private struct Data
		{
			// Token: 0x04000F16 RID: 3862
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000F16")]
			public int ansi;

			// Token: 0x04000F17 RID: 3863
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000F17")]
			public int ebcdic;

			// Token: 0x04000F18 RID: 3864
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000F18")]
			public int mac;

			// Token: 0x04000F19 RID: 3865
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000F19")]
			public int oem;

			// Token: 0x04000F1A RID: 3866
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000F1A")]
			public bool right_to_left;

			// Token: 0x04000F1B RID: 3867
			[Cpp2IlInjected.FieldOffset(Offset = "0x11")]
			[Token(Token = "0x4000F1B")]
			public byte list_sep;
		}
	}
}

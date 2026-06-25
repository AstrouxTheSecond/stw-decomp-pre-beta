using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Contains information about the country/region.</summary>
	// Token: 0x020002F1 RID: 753
	[Token(Token = "0x20002F1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	[StructLayout(0)]
	public class RegionInfo
	{
		/// <summary>Gets the <see cref="T:System.Globalization.RegionInfo" /> that represents the country/region used by the current thread.</summary>
		/// <returns>The <see cref="T:System.Globalization.RegionInfo" /> that represents the country/region used by the current thread.</returns>
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700039E")]
		public static RegionInfo CurrentRegion
		{
			[Token(Token = "0x6001AF7")]
			[Address(RVA = "0x863F30", Offset = "0x863330", VA = "0x10863F30")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.RegionInfo" /> class based on the country/region associated with the specified culture identifier.</summary>
		/// <param name="culture">A culture identifier.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="culture" /> specifies either an invariant, custom, or neutral culture.</exception>
		// Token: 0x06001AF8 RID: 6904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AF8")]
		[Address(RVA = "0x863DD0", Offset = "0x8631D0", VA = "0x10863DD0")]
		public RegionInfo(int culture)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.RegionInfo" /> class based on the country/region or specific culture, specified by name.</summary>
		/// <param name="name">A string that contains a two-letter code defined in ISO 3166 for country/region.  
		///  -or-  
		///  A string that contains the culture name for a specific culture, custom culture, or Windows-only culture. If the culture name is not in RFC 4646 format, your application should specify the entire culture name instead of just the country/region.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is not a valid country/region name or specific culture name.</exception>
		// Token: 0x06001AF9 RID: 6905 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AF9")]
		[Address(RVA = "0x863C60", Offset = "0x863060", VA = "0x10863C60")]
		public RegionInfo(string name)
		{
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AFA")]
		[Address(RVA = "0x863B70", Offset = "0x862F70", VA = "0x10863B70")]
		private RegionInfo(CultureInfo ci)
		{
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00012018 File Offset: 0x00010218
		[Token(Token = "0x6001AFB")]
		[Address(RVA = "0x863AA0", Offset = "0x862EA0", VA = "0x10863AA0")]
		private bool GetByTerritory(CultureInfo ci)
		{
			return default(bool);
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00012030 File Offset: 0x00010230
		[Token(Token = "0x6001AFC")]
		[Address(RVA = "0x863F10", Offset = "0x863310", VA = "0x10863F10")]
		private bool construct_internal_region_from_name(string name)
		{
			return default(bool);
		}

		/// <summary>Gets the name, in English, of the currency used in the country/region.</summary>
		/// <returns>The name, in English, of the currency used in the country/region.</returns>
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700039F")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual string CurrencyEnglishName
		{
			[Token(Token = "0x6001AFD")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the currency symbol associated with the country/region.</summary>
		/// <returns>The currency symbol associated with the country/region.</returns>
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A0")]
		public virtual string CurrencySymbol
		{
			[Token(Token = "0x6001AFE")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the full name of the country/region in the language of the localized version of .NET Framework.</summary>
		/// <returns>The full name of the country/region in the language of the localized version of .NET Framework.</returns>
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A1")]
		[MonoTODO]
		public virtual string DisplayName
		{
			[Token(Token = "0x6001AFF")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the full name of the country/region in English.</summary>
		/// <returns>The full name of the country/region in English.</returns>
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A2")]
		public virtual string EnglishName
		{
			[Token(Token = "0x6001B00")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a unique identification number for a geographical region, country, city, or location.</summary>
		/// <returns>A 32-bit signed number that uniquely identifies a geographical location.</returns>
		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x00012048 File Offset: 0x00010248
		[Token(Token = "0x170003A3")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual int GeoId
		{
			[Token(Token = "0x6001B01")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether the country/region uses the metric system for measurements.</summary>
		/// <returns>
		///   <see langword="true" /> if the country/region uses the metric system for measurements; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x00012060 File Offset: 0x00010260
		[Token(Token = "0x170003A4")]
		public virtual bool IsMetric
		{
			[Token(Token = "0x6001B02")]
			[Address(RVA = "0x8640A0", Offset = "0x8634A0", VA = "0x108640A0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the three-character ISO 4217 currency symbol associated with the country/region.</summary>
		/// <returns>The three-character ISO 4217 currency symbol associated with the country/region.</returns>
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A5")]
		public virtual string ISOCurrencySymbol
		{
			[Token(Token = "0x6001B03")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of a country/region formatted in the native language of the country/region.</summary>
		/// <returns>The native name of the country/region formatted in the language associated with the ISO 3166 country/region code.</returns>
		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A6")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual string NativeName
		{
			[Token(Token = "0x6001B04")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the currency used in the country/region, formatted in the native language of the country/region.</summary>
		/// <returns>The native name of the currency used in the country/region, formatted in the language associated with the ISO 3166 country/region code.</returns>
		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A7")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual string CurrencyNativeName
		{
			[Token(Token = "0x6001B05")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name or ISO 3166 two-letter country/region code for the current <see cref="T:System.Globalization.RegionInfo" /> object.</summary>
		/// <returns>The value specified by the <paramref name="name" /> parameter of the <see cref="M:System.Globalization.RegionInfo.#ctor(System.String)" /> constructor. The return value is in uppercase.  
		///  -or-  
		///  The two-letter code defined in ISO 3166 for the country/region specified by the <paramref name="culture" /> parameter of the <see cref="M:System.Globalization.RegionInfo.#ctor(System.Int32)" /> constructor. The return value is in uppercase.</returns>
		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A8")]
		public virtual string Name
		{
			[Token(Token = "0x6001B06")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the three-letter code defined in ISO 3166 for the country/region.</summary>
		/// <returns>The three-letter code defined in ISO 3166 for the country/region.</returns>
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003A9")]
		public virtual string ThreeLetterISORegionName
		{
			[Token(Token = "0x6001B07")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "14")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the three-letter code assigned by Windows to the country/region represented by this <see cref="T:System.Globalization.RegionInfo" />.</summary>
		/// <returns>The three-letter code assigned by Windows to the country/region represented by this <see cref="T:System.Globalization.RegionInfo" />.</returns>
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003AA")]
		public virtual string ThreeLetterWindowsRegionName
		{
			[Token(Token = "0x6001B08")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "15")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the two-letter code defined in ISO 3166 for the country/region.</summary>
		/// <returns>The two-letter code defined in ISO 3166 for the country/region.</returns>
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003AB")]
		public virtual string TwoLetterISORegionName
		{
			[Token(Token = "0x6001B09")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether the specified object is the same instance as the current <see cref="T:System.Globalization.RegionInfo" />.</summary>
		/// <param name="value">The object to compare with the current <see cref="T:System.Globalization.RegionInfo" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter is a <see cref="T:System.Globalization.RegionInfo" /> object and its <see cref="P:System.Globalization.RegionInfo.Name" /> property is the same as the <see cref="P:System.Globalization.RegionInfo.Name" /> property of the current <see cref="T:System.Globalization.RegionInfo" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B0A RID: 6922 RVA: 0x00012078 File Offset: 0x00010278
		[Token(Token = "0x6001B0A")]
		[Address(RVA = "0x863A10", Offset = "0x862E10", VA = "0x10863A10", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for the current <see cref="T:System.Globalization.RegionInfo" />, suitable for hashing algorithms and data structures, such as a hash table.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Globalization.RegionInfo" />.</returns>
		// Token: 0x06001B0B RID: 6923 RVA: 0x00012090 File Offset: 0x00010290
		[Token(Token = "0x6001B0B")]
		[Address(RVA = "0x863B30", Offset = "0x862F30", VA = "0x10863B30", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a string containing the culture name or ISO 3166 two-letter country/region codes specified for the current <see cref="T:System.Globalization.RegionInfo" />.</summary>
		/// <returns>A string containing the culture name or ISO 3166 two-letter country/region codes defined for the current <see cref="T:System.Globalization.RegionInfo" />.</returns>
		// Token: 0x06001B0C RID: 6924 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B0C")]
		[Address(RVA = "0x451A90", Offset = "0x450E90", VA = "0x10451A90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B0D")]
		[Address(RVA = "0x8639E0", Offset = "0x862DE0", VA = "0x108639E0")]
		internal static void ClearCachedData()
		{
		}

		// Token: 0x04000F27 RID: 3879
		[Token(Token = "0x4000F27")]
		private static RegionInfo currentRegion;

		// Token: 0x04000F28 RID: 3880
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F28")]
		private int regionId;

		// Token: 0x04000F29 RID: 3881
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F29")]
		private string iso2Name;

		// Token: 0x04000F2A RID: 3882
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F2A")]
		private string iso3Name;

		// Token: 0x04000F2B RID: 3883
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000F2B")]
		private string win3Name;

		// Token: 0x04000F2C RID: 3884
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F2C")]
		private string englishName;

		// Token: 0x04000F2D RID: 3885
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000F2D")]
		private string nativeName;

		// Token: 0x04000F2E RID: 3886
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000F2E")]
		private string currencySymbol;

		// Token: 0x04000F2F RID: 3887
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000F2F")]
		private string isoCurrencySymbol;

		// Token: 0x04000F30 RID: 3888
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000F30")]
		private string currencyEnglishName;

		// Token: 0x04000F31 RID: 3889
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000F31")]
		private string currencyNativeName;
	}
}

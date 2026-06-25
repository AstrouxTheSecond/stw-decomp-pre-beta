using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Provides culture-specific information for formatting and parsing numeric values.</summary>
	// Token: 0x020002CF RID: 719
	[Token(Token = "0x20002CF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class NumberFormatInfo : ICloneable, IFormatProvider
	{
		/// <summary>Initializes a new writable instance of the <see cref="T:System.Globalization.NumberFormatInfo" /> class that is culture-independent (invariant).</summary>
		// Token: 0x060019A1 RID: 6561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A1")]
		[Address(RVA = "0x8636B0", Offset = "0x862AB0", VA = "0x108636B0")]
		public NumberFormatInfo()
		{
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A2")]
		[Address(RVA = "0x862F60", Offset = "0x862360", VA = "0x10862F60")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A5")]
		[Address(RVA = "0x8631F0", Offset = "0x8625F0", VA = "0x108631F0")]
		internal NumberFormatInfo(CultureData cultureData)
		{
		}

		/// <summary>Gets a read-only <see cref="T:System.Globalization.NumberFormatInfo" /> object that is culture-independent (invariant).</summary>
		/// <returns>A read-only  object that is culture-independent (invariant).</returns>
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000339")]
		public static NumberFormatInfo InvariantInfo
		{
			[Token(Token = "0x60019A6")]
			[Address(RVA = "0x863800", Offset = "0x862C00", VA = "0x10863800")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Globalization.NumberFormatInfo" /> associated with the specified <see cref="T:System.IFormatProvider" />.</summary>
		/// <param name="formatProvider">The <see cref="T:System.IFormatProvider" /> used to get the <see cref="T:System.Globalization.NumberFormatInfo" />.  
		///  -or-  
		///  <see langword="null" /> to get <see cref="P:System.Globalization.NumberFormatInfo.CurrentInfo" />.</param>
		/// <returns>The <see cref="T:System.Globalization.NumberFormatInfo" /> associated with the specified <see cref="T:System.IFormatProvider" />.</returns>
		// Token: 0x060019A7 RID: 6567 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019A7")]
		[Address(RVA = "0x862D60", Offset = "0x862160", VA = "0x10862D60")]
		public static NumberFormatInfo GetInstance(IFormatProvider formatProvider)
		{
			return null;
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Globalization.NumberFormatInfo" /> object.</summary>
		/// <returns>A new object copied from the original <see cref="T:System.Globalization.NumberFormatInfo" /> object.</returns>
		// Token: 0x060019A8 RID: 6568 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019A8")]
		[Address(RVA = "0x862C90", Offset = "0x862090", VA = "0x10862C90", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Gets or sets the number of decimal places to use in currency values.</summary>
		/// <returns>The number of decimal places to use in currency values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 2.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 99.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x00011310 File Offset: 0x0000F510
		[Token(Token = "0x1700033A")]
		public int CurrencyDecimalDigits
		{
			[Token(Token = "0x60019A9")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the string to use as the decimal separator in currency values.</summary>
		/// <returns>The string to use as the decimal separator in currency values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is ".".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an empty string.</exception>
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700033B")]
		public string CurrencyDecimalSeparator
		{
			[Token(Token = "0x60019AA")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value that indicates whether this <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Globalization.NumberFormatInfo" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x00011328 File Offset: 0x0000F528
		[Token(Token = "0x1700033C")]
		public bool IsReadOnly
		{
			[Token(Token = "0x60019AB")]
			[Address(RVA = "0x1C6740", Offset = "0x1C5B40", VA = "0x101C6740")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the number of digits in each group to the left of the decimal in currency values.</summary>
		/// <returns>The number of digits in each group to the left of the decimal in currency values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is a one-dimensional array with only one element, which is set to 3.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set and the array contains an entry that is less than 0 or greater than 9.  
		///  -or-  
		///  The property is being set and the array contains an entry, other than the last entry, that is set to 0.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700033D")]
		public int[] CurrencyGroupSizes
		{
			[Token(Token = "0x60019AC")]
			[Address(RVA = "0x8636D0", Offset = "0x862AD0", VA = "0x108636D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the number of digits in each group to the left of the decimal in numeric values.</summary>
		/// <returns>The number of digits in each group to the left of the decimal in numeric values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is a one-dimensional array with only one element, which is set to 3.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set and the array contains an entry that is less than 0 or greater than 9.  
		///  -or-  
		///  The property is being set and the array contains an entry, other than the last entry, that is set to 0.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060019AD RID: 6573 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700033E")]
		public int[] NumberGroupSizes
		{
			[Token(Token = "0x60019AD")]
			[Address(RVA = "0x8638D0", Offset = "0x862CD0", VA = "0x108638D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the number of digits in each group to the left of the decimal in percent values.</summary>
		/// <returns>The number of digits in each group to the left of the decimal in percent values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is a one-dimensional array with only one element, which is set to 3.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set and the array contains an entry that is less than 0 or greater than 9.  
		///  -or-  
		///  The property is being set and the array contains an entry, other than the last entry, that is set to 0.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700033F")]
		public int[] PercentGroupSizes
		{
			[Token(Token = "0x60019AE")]
			[Address(RVA = "0x863940", Offset = "0x862D40", VA = "0x10863940")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that separates groups of digits to the left of the decimal in currency values.</summary>
		/// <returns>The string that separates groups of digits to the left of the decimal in currency values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is ",".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000340")]
		public string CurrencyGroupSeparator
		{
			[Token(Token = "0x60019AF")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string to use as the currency symbol.</summary>
		/// <returns>The string to use as the currency symbol. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "¤".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060019B0 RID: 6576 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000341")]
		public string CurrencySymbol
		{
			[Token(Token = "0x60019B0")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a read-only <see cref="T:System.Globalization.NumberFormatInfo" /> that formats values based on the current culture.</summary>
		/// <returns>A read-only <see cref="T:System.Globalization.NumberFormatInfo" /> based on the culture of the current thread.</returns>
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000342")]
		public static NumberFormatInfo CurrentInfo
		{
			[Token(Token = "0x60019B1")]
			[Address(RVA = "0x863740", Offset = "0x862B40", VA = "0x10863740")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that represents the IEEE NaN (not a number) value.</summary>
		/// <returns>The string that represents the IEEE NaN (not a number) value. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "NaN".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000343")]
		public string NaNSymbol
		{
			[Token(Token = "0x60019B2")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the format pattern for negative currency values.</summary>
		/// <returns>The format pattern for negative currency values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 0, which represents "($n)", where "$" is the <see cref="P:System.Globalization.NumberFormatInfo.CurrencySymbol" /> and <paramref name="n" /> is a number.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 15.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x00011340 File Offset: 0x0000F540
		[Token(Token = "0x17000344")]
		public int CurrencyNegativePattern
		{
			[Token(Token = "0x60019B3")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the format pattern for negative numeric values.</summary>
		/// <returns>The format pattern for negative numeric values.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 4.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x00011358 File Offset: 0x0000F558
		[Token(Token = "0x17000345")]
		public int NumberNegativePattern
		{
			[Token(Token = "0x60019B4")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the format pattern for positive percent values.</summary>
		/// <returns>The format pattern for positive percent values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 0, which represents "n %", where "%" is the <see cref="P:System.Globalization.NumberFormatInfo.PercentSymbol" /> and <paramref name="n" /> is a number.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 3.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060019B5 RID: 6581 RVA: 0x00011370 File Offset: 0x0000F570
		[Token(Token = "0x17000346")]
		public int PercentPositivePattern
		{
			[Token(Token = "0x60019B5")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the format pattern for negative percent values.</summary>
		/// <returns>The format pattern for negative percent values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 0, which represents "-n %", where "%" is the <see cref="P:System.Globalization.NumberFormatInfo.PercentSymbol" /> and <paramref name="n" /> is a number.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 11.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x00011388 File Offset: 0x0000F588
		[Token(Token = "0x17000347")]
		public int PercentNegativePattern
		{
			[Token(Token = "0x60019B6")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the string that represents negative infinity.</summary>
		/// <returns>The string that represents negative infinity. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "-Infinity".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000348")]
		public string NegativeInfinitySymbol
		{
			[Token(Token = "0x60019B7")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that denotes that the associated number is negative.</summary>
		/// <returns>The string that denotes that the associated number is negative. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "-".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000349")]
		public string NegativeSign
		{
			[Token(Token = "0x60019B8")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the number of decimal places to use in numeric values.</summary>
		/// <returns>The number of decimal places to use in numeric values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 2.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 99.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x000113A0 File Offset: 0x0000F5A0
		[Token(Token = "0x1700034A")]
		public int NumberDecimalDigits
		{
			[Token(Token = "0x60019B9")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the string to use as the decimal separator in numeric values.</summary>
		/// <returns>The string to use as the decimal separator in numeric values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is ".".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an empty string.</exception>
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700034B")]
		public string NumberDecimalSeparator
		{
			[Token(Token = "0x60019BA")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that separates groups of digits to the left of the decimal in numeric values.</summary>
		/// <returns>The string that separates groups of digits to the left of the decimal in numeric values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is ",".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700034C")]
		public string NumberGroupSeparator
		{
			[Token(Token = "0x60019BB")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the format pattern for positive currency values.</summary>
		/// <returns>The format pattern for positive currency values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 0, which represents "$n", where "$" is the <see cref="P:System.Globalization.NumberFormatInfo.CurrencySymbol" /> and <paramref name="n" /> is a number.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 3.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x000113B8 File Offset: 0x0000F5B8
		[Token(Token = "0x1700034D")]
		public int CurrencyPositivePattern
		{
			[Token(Token = "0x60019BC")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the string that represents positive infinity.</summary>
		/// <returns>The string that represents positive infinity. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "Infinity".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700034E")]
		public string PositiveInfinitySymbol
		{
			[Token(Token = "0x60019BD")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that denotes that the associated number is positive.</summary>
		/// <returns>The string that denotes that the associated number is positive. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "+".</returns>
		/// <exception cref="T:System.ArgumentNullException">In a set operation, the value to be assigned is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700034F")]
		public string PositiveSign
		{
			[Token(Token = "0x60019BE")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the number of decimal places to use in percent values.</summary>
		/// <returns>The number of decimal places to use in percent values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is 2.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a value that is less than 0 or greater than 99.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x000113D0 File Offset: 0x0000F5D0
		[Token(Token = "0x17000350")]
		public int PercentDecimalDigits
		{
			[Token(Token = "0x60019BF")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the string to use as the decimal separator in percent values.</summary>
		/// <returns>The string to use as the decimal separator in percent values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is ".".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an empty string.</exception>
		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000351")]
		public string PercentDecimalSeparator
		{
			[Token(Token = "0x60019C0")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that separates groups of digits to the left of the decimal in percent values.</summary>
		/// <returns>The string that separates groups of digits to the left of the decimal in percent values. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is ",".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000352")]
		public string PercentGroupSeparator
		{
			[Token(Token = "0x60019C1")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string to use as the percent symbol.</summary>
		/// <returns>The string to use as the percent symbol. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "%".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000353")]
		public string PercentSymbol
		{
			[Token(Token = "0x60019C2")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string to use as the per mille symbol.</summary>
		/// <returns>The string to use as the per mille symbol. The default for <see cref="P:System.Globalization.NumberFormatInfo.InvariantInfo" /> is "‰", which is the Unicode character U+2030.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.NumberFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000354")]
		public string PerMilleSymbol
		{
			[Token(Token = "0x60019C3")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object of the specified type that provides a number formatting service.</summary>
		/// <param name="formatType">The <see cref="T:System.Type" /> of the required formatting service.</param>
		/// <returns>The current <see cref="T:System.Globalization.NumberFormatInfo" />, if <paramref name="formatType" /> is the same as the type of the current <see cref="T:System.Globalization.NumberFormatInfo" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x060019C4 RID: 6596 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019C4")]
		[Address(RVA = "0x862CF0", Offset = "0x8620F0", VA = "0x10862CF0", Slot = "5")]
		public object GetFormat(Type formatType)
		{
			return null;
		}

		/// <summary>Returns a read-only <see cref="T:System.Globalization.NumberFormatInfo" /> wrapper.</summary>
		/// <param name="nfi">The <see cref="T:System.Globalization.NumberFormatInfo" /> to wrap.</param>
		/// <returns>A read-only <see cref="T:System.Globalization.NumberFormatInfo" /> wrapper around <paramref name="nfi" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="nfi" /> is <see langword="null" />.</exception>
		// Token: 0x060019C5 RID: 6597 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019C5")]
		[Address(RVA = "0x863000", Offset = "0x862400", VA = "0x10863000")]
		public static NumberFormatInfo ReadOnly(NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019C6")]
		[Address(RVA = "0x863140", Offset = "0x862540", VA = "0x10863140")]
		internal static void ValidateParseStyleInteger(NumberStyles style)
		{
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019C7")]
		[Address(RVA = "0x863090", Offset = "0x862490", VA = "0x10863090")]
		internal static void ValidateParseStyleFloatingPoint(NumberStyles style)
		{
		}

		// Token: 0x04000E0B RID: 3595
		[Token(Token = "0x4000E0B")]
		private static NumberFormatInfo invariantInfo;

		// Token: 0x04000E0C RID: 3596
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E0C")]
		internal int[] numberGroupSizes;

		// Token: 0x04000E0D RID: 3597
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000E0D")]
		internal int[] currencyGroupSizes;

		// Token: 0x04000E0E RID: 3598
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E0E")]
		internal int[] percentGroupSizes;

		// Token: 0x04000E0F RID: 3599
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E0F")]
		internal string positiveSign;

		// Token: 0x04000E10 RID: 3600
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E10")]
		internal string negativeSign;

		// Token: 0x04000E11 RID: 3601
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000E11")]
		internal string numberDecimalSeparator;

		// Token: 0x04000E12 RID: 3602
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000E12")]
		internal string numberGroupSeparator;

		// Token: 0x04000E13 RID: 3603
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000E13")]
		internal string currencyGroupSeparator;

		// Token: 0x04000E14 RID: 3604
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000E14")]
		internal string currencyDecimalSeparator;

		// Token: 0x04000E15 RID: 3605
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000E15")]
		internal string currencySymbol;

		// Token: 0x04000E16 RID: 3606
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000E16")]
		internal string ansiCurrencySymbol;

		// Token: 0x04000E17 RID: 3607
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000E17")]
		internal string nanSymbol;

		// Token: 0x04000E18 RID: 3608
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000E18")]
		internal string positiveInfinitySymbol;

		// Token: 0x04000E19 RID: 3609
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000E19")]
		internal string negativeInfinitySymbol;

		// Token: 0x04000E1A RID: 3610
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000E1A")]
		internal string percentDecimalSeparator;

		// Token: 0x04000E1B RID: 3611
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000E1B")]
		internal string percentGroupSeparator;

		// Token: 0x04000E1C RID: 3612
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000E1C")]
		internal string percentSymbol;

		// Token: 0x04000E1D RID: 3613
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000E1D")]
		internal string perMilleSymbol;

		// Token: 0x04000E1E RID: 3614
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000E1E")]
		[OptionalField]
		internal string[] nativeDigits;

		// Token: 0x04000E1F RID: 3615
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000E1F")]
		[OptionalField]
		internal int m_dataItem;

		// Token: 0x04000E20 RID: 3616
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000E20")]
		internal int numberDecimalDigits;

		// Token: 0x04000E21 RID: 3617
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000E21")]
		internal int currencyDecimalDigits;

		// Token: 0x04000E22 RID: 3618
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000E22")]
		internal int currencyPositivePattern;

		// Token: 0x04000E23 RID: 3619
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000E23")]
		internal int currencyNegativePattern;

		// Token: 0x04000E24 RID: 3620
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000E24")]
		internal int numberNegativePattern;

		// Token: 0x04000E25 RID: 3621
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000E25")]
		internal int percentPositivePattern;

		// Token: 0x04000E26 RID: 3622
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000E26")]
		internal int percentNegativePattern;

		// Token: 0x04000E27 RID: 3623
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000E27")]
		internal int percentDecimalDigits;

		// Token: 0x04000E28 RID: 3624
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000E28")]
		[OptionalField]
		internal int digitSubstitution;

		// Token: 0x04000E29 RID: 3625
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000E29")]
		internal bool isReadOnly;

		// Token: 0x04000E2A RID: 3626
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E2A")]
		[OptionalField]
		internal bool m_useUserOverride;

		// Token: 0x04000E2B RID: 3627
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E2B")]
		[OptionalField]
		internal bool m_isInvariant;

		// Token: 0x04000E2C RID: 3628
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E2C")]
		[OptionalField]
		internal bool validForParseAsNumber;

		// Token: 0x04000E2D RID: 3629
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E2D")]
		[OptionalField]
		internal bool validForParseAsCurrency;

		// Token: 0x04000E2E RID: 3630
		[Token(Token = "0x4000E2E")]
		private const NumberStyles InvalidNumberStyles = ~(NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingSign | NumberStyles.AllowParentheses | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent | NumberStyles.AllowCurrencySymbol | NumberStyles.AllowHexSpecifier);
	}
}

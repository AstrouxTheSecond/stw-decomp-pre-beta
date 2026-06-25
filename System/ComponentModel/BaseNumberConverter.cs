using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a base type converter for nonfloating-point numerical types.</summary>
	// Token: 0x0200011F RID: 287
	[Token(Token = "0x200011F")]
	public abstract class BaseNumberConverter : TypeConverter
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00004638 File Offset: 0x00002838
		[Token(Token = "0x170000F9")]
		internal virtual bool AllowHex
		{
			[Token(Token = "0x6000664")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000665 RID: 1637
		[Token(Token = "0x170000FA")]
		internal abstract Type TargetType { [Token(Token = "0x6000665")] [Address(Slot = "9")] get; }

		// Token: 0x06000666 RID: 1638
		[Token(Token = "0x6000666")]
		[Address(Slot = "10")]
		internal abstract object FromString(string value, int radix);

		// Token: 0x06000667 RID: 1639
		[Token(Token = "0x6000667")]
		[Address(Slot = "11")]
		internal abstract object FromString(string value, NumberFormatInfo formatInfo);

		// Token: 0x06000668 RID: 1640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000668")]
		[Address(RVA = "0x79CBB0", Offset = "0x79BFB0", VA = "0x1079CBB0", Slot = "12")]
		internal virtual Exception FromStringError(string failedText, Exception innerException)
		{
			return null;
		}

		// Token: 0x06000669 RID: 1641
		[Token(Token = "0x6000669")]
		[Address(Slot = "13")]
		internal abstract string ToString(object value, NumberFormatInfo formatInfo);

		/// <summary>Determines if this converter can convert an object in the given source type to the native type of the converter.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="sourceType">A <see cref="T:System.Type" /> that represents the type from which you want to convert.</param>
		/// <returns>
		///   <see langword="true" /> if this converter can perform the operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600066A RID: 1642 RVA: 0x00004650 File Offset: 0x00002850
		[Token(Token = "0x600066A")]
		[Address(RVA = "0x79C5D0", Offset = "0x79B9D0", VA = "0x1079C5D0", Slot = "4")]
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return default(bool);
		}

		/// <summary>Converts the given object to the converter's native type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture to represent the number.</param>
		/// <param name="value">The object to convert.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the converted value.</returns>
		/// <exception cref="T:System.Exception">
		///   <paramref name="value" /> is not a valid value for the target type.</exception>
		/// <exception cref="T:System.NotSupportedException">The conversion cannot be performed.</exception>
		// Token: 0x0600066B RID: 1643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600066B")]
		[Address(RVA = "0x79C690", Offset = "0x79BA90", VA = "0x1079C690", Slot = "6")]
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return null;
		}

		/// <summary>Converts the specified object to another type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture to represent the number.</param>
		/// <param name="value">The object to convert.</param>
		/// <param name="destinationType">The type to convert the object to.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the converted value.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="destinationType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The conversion cannot be performed.</exception>
		// Token: 0x0600066C RID: 1644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600066C")]
		[Address(RVA = "0x79C980", Offset = "0x79BD80", VA = "0x1079C980", Slot = "7")]
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return null;
		}

		/// <summary>Returns a value indicating whether this converter can convert an object to the given destination type using the context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="t">A <see cref="T:System.Type" /> that represents the type to which you want to convert.</param>
		/// <returns>
		///   <see langword="true" /> if this converter can perform the operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600066D RID: 1645 RVA: 0x00004668 File Offset: 0x00002868
		[Token(Token = "0x600066D")]
		[Address(RVA = "0x79C650", Offset = "0x79BA50", VA = "0x1079C650", Slot = "5")]
		public override bool CanConvertTo(ITypeDescriptorContext context, Type t)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BaseNumberConverter" /> class.</summary>
		// Token: 0x0600066E RID: 1646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600066E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected BaseNumberConverter()
		{
		}
	}
}

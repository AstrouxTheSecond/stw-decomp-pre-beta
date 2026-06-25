using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies whether the property this attribute is bound to is read-only or read/write. This class cannot be inherited</summary>
	// Token: 0x020000FF RID: 255
	[Token(Token = "0x20000FF")]
	public sealed class ReadOnlyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ReadOnlyAttribute" /> class.</summary>
		/// <param name="isReadOnly">
		///   <see langword="true" /> to show that the property this attribute is bound to is read-only; <see langword="false" /> to show that the property is read/write.</param>
		// Token: 0x06000592 RID: 1426 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000592")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public ReadOnlyAttribute(bool isReadOnly)
		{
		}

		/// <summary>Gets a value indicating whether the property this attribute is bound to is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the property this attribute is bound to is read-only; <see langword="false" /> if the property is read/write.</returns>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x000043C8 File Offset: 0x000025C8
		[Token(Token = "0x170000E2")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000593")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Indicates whether this instance and a specified object are equal.</summary>
		/// <param name="value">Another object to compare to.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000594 RID: 1428 RVA: 0x000043E0 File Offset: 0x000025E0
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x7AC810", Offset = "0x7ABC10", VA = "0x107AC810", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.ReadOnlyAttribute" />.</returns>
		// Token: 0x06000595 RID: 1429 RVA: 0x000043F8 File Offset: 0x000025F8
		[Token(Token = "0x6000595")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000596 RID: 1430 RVA: 0x00004410 File Offset: 0x00002610
		[Token(Token = "0x6000596")]
		[Address(RVA = "0x7AC870", Offset = "0x7ABC70", VA = "0x107AC870", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000597")]
		[Address(RVA = "0x7AC8E0", Offset = "0x7ABCE0", VA = "0x107AC8E0")]
		static ReadOnlyAttribute()
		{
		}

		// Token: 0x040003B6 RID: 950
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B6")]
		private bool isReadOnly;

		/// <summary>Specifies that the property this attribute is bound to is read-only and cannot be modified in the server explorer. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040003B7 RID: 951
		[Token(Token = "0x40003B7")]
		public static readonly ReadOnlyAttribute Yes;

		/// <summary>Specifies that the property this attribute is bound to is read/write and can be modified. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040003B8 RID: 952
		[Token(Token = "0x40003B8")]
		public static readonly ReadOnlyAttribute No;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.ReadOnlyAttribute" />, which is <see cref="F:System.ComponentModel.ReadOnlyAttribute.No" /> (that is, the property this attribute is bound to is read/write). This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040003B9 RID: 953
		[Token(Token = "0x40003B9")]
		public static readonly ReadOnlyAttribute Default;
	}
}

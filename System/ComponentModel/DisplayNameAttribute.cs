using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the display name for a property, event, or public void method which takes no arguments.</summary>
	// Token: 0x020000D8 RID: 216
	[Token(Token = "0x20000D8")]
	public class DisplayNameAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DisplayNameAttribute" /> class.</summary>
		// Token: 0x060004B5 RID: 1205 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0x79F580", Offset = "0x79E980", VA = "0x1079F580")]
		public DisplayNameAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DisplayNameAttribute" /> class using the display name.</summary>
		/// <param name="displayName">The display name.</param>
		// Token: 0x060004B6 RID: 1206 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DisplayNameAttribute(string displayName)
		{
		}

		/// <summary>Gets the display name for a property, event, or public void method that takes no arguments stored in this attribute.</summary>
		/// <returns>The display name.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A7")]
		public virtual string DisplayName
		{
			[Token(Token = "0x60004B7")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the display name.</summary>
		/// <returns>The display name.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A8")]
		protected string DisplayNameValue
		{
			[Token(Token = "0x60004B8")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether two <see cref="T:System.ComponentModel.DisplayNameAttribute" /> instances are equal.</summary>
		/// <param name="obj">The <see cref="T:System.ComponentModel.DisplayNameAttribute" /> to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004B9 RID: 1209 RVA: 0x00003F30 File Offset: 0x00002130
		[Token(Token = "0x60004B9")]
		[Address(RVA = "0x79F3B0", Offset = "0x79E7B0", VA = "0x1079F3B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.DisplayNameAttribute" />.</returns>
		// Token: 0x060004BA RID: 1210 RVA: 0x00003F48 File Offset: 0x00002148
		[Token(Token = "0x60004BA")]
		[Address(RVA = "0x79F450", Offset = "0x79E850", VA = "0x1079F450", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004BB RID: 1211 RVA: 0x00003F60 File Offset: 0x00002160
		[Token(Token = "0x60004BB")]
		[Address(RVA = "0x79F490", Offset = "0x79E890", VA = "0x1079F490", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004BC")]
		[Address(RVA = "0x79F500", Offset = "0x79E900", VA = "0x1079F500")]
		static DisplayNameAttribute()
		{
		}

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DisplayNameAttribute" />. This field is read-only.</summary>
		// Token: 0x04000366 RID: 870
		[Token(Token = "0x4000366")]
		public static readonly DisplayNameAttribute Default;

		// Token: 0x04000367 RID: 871
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000367")]
		private string _displayName;
	}
}

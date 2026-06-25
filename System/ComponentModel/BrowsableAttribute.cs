using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies whether a property or event should be displayed in a Properties window.</summary>
	// Token: 0x020000BF RID: 191
	[Token(Token = "0x20000BF")]
	public sealed class BrowsableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BrowsableAttribute" /> class.</summary>
		/// <param name="browsable">
		///   <see langword="true" /> if a property or event can be modified at design time; otherwise, <see langword="false" />. The default is <see langword="true" />.</param>
		// Token: 0x06000459 RID: 1113 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000459")]
		[Address(RVA = "0x79D460", Offset = "0x79C860", VA = "0x1079D460")]
		public BrowsableAttribute(bool browsable)
		{
		}

		/// <summary>Gets a value indicating whether an object is browsable.</summary>
		/// <returns>
		///   <see langword="true" /> if the object is browsable; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00003C30 File Offset: 0x00001E30
		[Token(Token = "0x17000095")]
		public bool Browsable
		{
			[Token(Token = "0x600045A")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Indicates whether this instance and a specified object are equal.</summary>
		/// <param name="obj">Another object to compare to.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600045B RID: 1115 RVA: 0x00003C48 File Offset: 0x00001E48
		[Token(Token = "0x600045B")]
		[Address(RVA = "0x79D2E0", Offset = "0x79C6E0", VA = "0x1079D2E0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600045C RID: 1116 RVA: 0x00003C60 File Offset: 0x00001E60
		[Token(Token = "0x600045C")]
		[Address(RVA = "0x79D340", Offset = "0x79C740", VA = "0x1079D340", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600045D RID: 1117 RVA: 0x00003C78 File Offset: 0x00001E78
		[Token(Token = "0x600045D")]
		[Address(RVA = "0x79D360", Offset = "0x79C760", VA = "0x1079D360", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600045E")]
		[Address(RVA = "0x79D3D0", Offset = "0x79C7D0", VA = "0x1079D3D0")]
		static BrowsableAttribute()
		{
		}

		/// <summary>Specifies that a property or event can be modified at design time. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400033A RID: 826
		[Token(Token = "0x400033A")]
		public static readonly BrowsableAttribute Yes;

		/// <summary>Specifies that a property or event cannot be modified at design time. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400033B RID: 827
		[Token(Token = "0x400033B")]
		public static readonly BrowsableAttribute No;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.BrowsableAttribute" />, which is <see cref="F:System.ComponentModel.BrowsableAttribute.Yes" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400033C RID: 828
		[Token(Token = "0x400033C")]
		public static readonly BrowsableAttribute Default;

		// Token: 0x0400033D RID: 829
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400033D")]
		private bool browsable;
	}
}

using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies whether a property can only be set at design time.</summary>
	// Token: 0x020000D2 RID: 210
	[Token(Token = "0x20000D2")]
	public sealed class DesignOnlyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DesignOnlyAttribute" /> class.</summary>
		/// <param name="isDesignOnly">
		///   <see langword="true" /> if a property can be set only at design time; <see langword="false" /> if the property can be set at design time and at run time.</param>
		// Token: 0x06000497 RID: 1175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public DesignOnlyAttribute(bool isDesignOnly)
		{
		}

		/// <summary>Gets a value indicating whether a property can be set only at design time.</summary>
		/// <returns>
		///   <see langword="true" /> if a property can be set only at design time; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00003D98 File Offset: 0x00001F98
		[Token(Token = "0x170000A1")]
		public bool IsDesignOnly
		{
			[Token(Token = "0x6000498")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000499 RID: 1177 RVA: 0x00003DB0 File Offset: 0x00001FB0
		[Token(Token = "0x6000499")]
		[Address(RVA = "0x79EB10", Offset = "0x79DF10", VA = "0x1079EB10", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DesignOnlyAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600049A RID: 1178 RVA: 0x00003DC8 File Offset: 0x00001FC8
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x79EAB0", Offset = "0x79DEB0", VA = "0x1079EAB0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600049B RID: 1179 RVA: 0x00003DE0 File Offset: 0x00001FE0
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x79D340", Offset = "0x79C740", VA = "0x1079D340", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x79EB80", Offset = "0x79DF80", VA = "0x1079EB80")]
		static DesignOnlyAttribute()
		{
		}

		// Token: 0x0400034C RID: 844
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400034C")]
		private bool isDesignOnly;

		/// <summary>Specifies that a property can be set only at design time. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400034D RID: 845
		[Token(Token = "0x400034D")]
		public static readonly DesignOnlyAttribute Yes;

		/// <summary>Specifies that a property can be set at design time or at run time. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400034E RID: 846
		[Token(Token = "0x400034E")]
		public static readonly DesignOnlyAttribute No;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DesignOnlyAttribute" />, which is <see cref="F:System.ComponentModel.DesignOnlyAttribute.No" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400034F RID: 847
		[Token(Token = "0x400034F")]
		public static readonly DesignOnlyAttribute Default;
	}
}

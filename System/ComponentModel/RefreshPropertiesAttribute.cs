using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Indicates that the property grid should refresh when the associated property value changes. This class cannot be inherited.</summary>
	// Token: 0x02000121 RID: 289
	[Token(Token = "0x2000121")]
	public sealed class RefreshPropertiesAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.RefreshPropertiesAttribute" /> class.</summary>
		/// <param name="refresh">A <see cref="T:System.ComponentModel.RefreshProperties" /> value indicating the nature of the refresh.</param>
		// Token: 0x0600066F RID: 1647 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600066F")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public RefreshPropertiesAttribute(RefreshProperties refresh)
		{
		}

		/// <summary>Gets the refresh properties for the member.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.RefreshProperties" /> that indicates the current refresh properties for the member.</returns>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00004680 File Offset: 0x00002880
		[Token(Token = "0x170000FB")]
		public RefreshProperties RefreshProperties
		{
			[Token(Token = "0x6000670")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return RefreshProperties.None;
			}
		}

		/// <summary>Overrides the object's <see cref="Overload:System.Object.Equals" /> method.</summary>
		/// <param name="value">The object to test for equality.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object is the same; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000671 RID: 1649 RVA: 0x00004698 File Offset: 0x00002898
		[Token(Token = "0x6000671")]
		[Address(RVA = "0x84DF30", Offset = "0x84D330", VA = "0x1084DF30", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this object.</summary>
		/// <returns>The hash code for the object that the attribute belongs to.</returns>
		// Token: 0x06000672 RID: 1650 RVA: 0x000046B0 File Offset: 0x000028B0
		[Token(Token = "0x6000672")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets a value indicating whether the current value of the attribute is the default value for the attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if the current value of the attribute is the default; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000673 RID: 1651 RVA: 0x000046C8 File Offset: 0x000028C8
		[Token(Token = "0x6000673")]
		[Address(RVA = "0x84DF90", Offset = "0x84D390", VA = "0x1084DF90", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000674")]
		[Address(RVA = "0x84E000", Offset = "0x84D400", VA = "0x1084E000")]
		static RefreshPropertiesAttribute()
		{
		}

		/// <summary>Indicates that all properties are queried again and refreshed if the property value is changed. This field is read-only.</summary>
		// Token: 0x04000413 RID: 1043
		[Token(Token = "0x4000413")]
		public static readonly RefreshPropertiesAttribute All;

		/// <summary>Indicates that all properties are repainted if the property value is changed. This field is read-only.</summary>
		// Token: 0x04000414 RID: 1044
		[Token(Token = "0x4000414")]
		public static readonly RefreshPropertiesAttribute Repaint;

		/// <summary>Indicates that no other properties are refreshed if the property value is changed. This field is read-only.</summary>
		// Token: 0x04000415 RID: 1045
		[Token(Token = "0x4000415")]
		public static readonly RefreshPropertiesAttribute Default;

		// Token: 0x04000416 RID: 1046
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000416")]
		private RefreshProperties refresh;
	}
}

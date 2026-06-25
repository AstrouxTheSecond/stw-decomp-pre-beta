using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the default property for a component.</summary>
	// Token: 0x020000CF RID: 207
	[Token(Token = "0x20000CF")]
	public sealed class DefaultPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultPropertyAttribute" /> class.</summary>
		/// <param name="name">The name of the default property for the component this attribute is bound to.</param>
		// Token: 0x06000482 RID: 1154 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000482")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultPropertyAttribute(string name)
		{
		}

		/// <summary>Gets the name of the default property for the component this attribute is bound to.</summary>
		/// <returns>The name of the default property for the component this attribute is bound to. The default value is <see langword="null" />.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009E")]
		public string Name
		{
			[Token(Token = "0x6000483")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DefaultPropertyAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000484 RID: 1156 RVA: 0x00003D38 File Offset: 0x00001F38
		[Token(Token = "0x6000484")]
		[Address(RVA = "0x79E490", Offset = "0x79D890", VA = "0x1079E490", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000485 RID: 1157 RVA: 0x00003D50 File Offset: 0x00001F50
		[Token(Token = "0x6000485")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000486")]
		[Address(RVA = "0x79E4F0", Offset = "0x79D8F0", VA = "0x1079E4F0")]
		static DefaultPropertyAttribute()
		{
		}

		// Token: 0x04000348 RID: 840
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000348")]
		private readonly string name;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DefaultPropertyAttribute" />, which is <see langword="null" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000349 RID: 841
		[Token(Token = "0x4000349")]
		public static readonly DefaultPropertyAttribute Default;
	}
}

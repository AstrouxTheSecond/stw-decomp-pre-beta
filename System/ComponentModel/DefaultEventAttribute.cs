using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the default event for a component.</summary>
	// Token: 0x020000CE RID: 206
	[Token(Token = "0x20000CE")]
	public sealed class DefaultEventAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultEventAttribute" /> class.</summary>
		/// <param name="name">The name of the default event for the component this attribute is bound to.</param>
		// Token: 0x0600047D RID: 1149 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047D")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultEventAttribute(string name)
		{
		}

		/// <summary>Gets the name of the default event for the component this attribute is bound to.</summary>
		/// <returns>The name of the default event for the component this attribute is bound to. The default value is <see langword="null" />.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009D")]
		public string Name
		{
			[Token(Token = "0x600047E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DefaultEventAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600047F RID: 1151 RVA: 0x00003D08 File Offset: 0x00001F08
		[Token(Token = "0x600047F")]
		[Address(RVA = "0x79E3D0", Offset = "0x79D7D0", VA = "0x1079E3D0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000480 RID: 1152 RVA: 0x00003D20 File Offset: 0x00001F20
		[Token(Token = "0x6000480")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000481")]
		[Address(RVA = "0x79E440", Offset = "0x79D840", VA = "0x1079E440")]
		static DefaultEventAttribute()
		{
		}

		// Token: 0x04000346 RID: 838
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000346")]
		private readonly string name;

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DefaultEventAttribute" />, which is <see langword="null" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000347 RID: 839
		[Token(Token = "0x4000347")]
		public static readonly DefaultEventAttribute Default;
	}
}

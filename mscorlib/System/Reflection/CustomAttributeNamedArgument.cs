using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents a named argument of a custom attribute in the reflection-only context.</summary>
	// Token: 0x02000237 RID: 567
	[Token(Token = "0x2000237")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct CustomAttributeNamedArgument
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.CustomAttributeNamedArgument" /> class, which represents the specified field or property of the custom attribute, and specifies the value of the field or property.</summary>
		/// <param name="memberInfo">A field or property of the custom attribute. The new <see cref="T:System.Reflection.CustomAttributeNamedArgument" /> object represents this member and its value.</param>
		/// <param name="value">The value of the field or property of the custom attribute.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="memberInfo" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="memberInfo" /> is not a field or property of the custom attribute.</exception>
		// Token: 0x060013B0 RID: 5040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013B0")]
		[Address(RVA = "0xAFE580", Offset = "0xAFD980", VA = "0x10AFE580")]
		public CustomAttributeNamedArgument(MemberInfo memberInfo, object value)
		{
		}

		/// <summary>Gets the attribute member that would be used to set the named argument.</summary>
		/// <returns>The attribute member that would be used to set the named argument.</returns>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000207")]
		public MemberInfo MemberInfo
		{
			[Token(Token = "0x60013B1")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.Reflection.CustomAttributeTypedArgument" /> structure that can be used to obtain the type and value of the current named argument.</summary>
		/// <returns>A structure that can be used to obtain the type and value of the current named argument.</returns>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x0000E9E8 File Offset: 0x0000CBE8
		[Token(Token = "0x17000208")]
		public CustomAttributeTypedArgument TypedValue
		{
			[Token(Token = "0x60013B2")]
			[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310")]
			get
			{
				return default(CustomAttributeTypedArgument);
			}
		}

		/// <summary>Returns a string that consists of the argument name, the equal sign, and a string representation of the argument value.</summary>
		/// <returns>A string that consists of the argument name, the equal sign, and a string representation of the argument value.</returns>
		// Token: 0x060013B3 RID: 5043 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013B3")]
		[Address(RVA = "0xAFE510", Offset = "0xAFD910", VA = "0x10AFE510", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013B4 RID: 5044 RVA: 0x0000EA00 File Offset: 0x0000CC00
		[Token(Token = "0x60013B4")]
		[Address(RVA = "0xAFE3D0", Offset = "0xAFD7D0", VA = "0x10AFE3D0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060013B5 RID: 5045 RVA: 0x0000EA18 File Offset: 0x0000CC18
		[Token(Token = "0x60013B5")]
		[Address(RVA = "0xAFE490", Offset = "0xAFD890", VA = "0x10AFE490", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000AFE RID: 2814
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AFE")]
		private CustomAttributeTypedArgument typedArgument;

		// Token: 0x04000AFF RID: 2815
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AFF")]
		private MemberInfo memberInfo;
	}
}

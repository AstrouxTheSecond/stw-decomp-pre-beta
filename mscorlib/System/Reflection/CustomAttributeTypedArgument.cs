using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents an argument of a custom attribute in the reflection-only context, or an element of an array argument.</summary>
	// Token: 0x02000238 RID: 568
	[Token(Token = "0x2000238")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct CustomAttributeTypedArgument
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.CustomAttributeTypedArgument" /> class with the specified type and value.</summary>
		/// <param name="argumentType">The type of the custom attribute argument.</param>
		/// <param name="value">The value of the custom attribute argument.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="argumentType" /> is <see langword="null" />.</exception>
		// Token: 0x060013B6 RID: 5046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013B6")]
		[Address(RVA = "0xAFE8B0", Offset = "0xAFDCB0", VA = "0x10AFE8B0")]
		public CustomAttributeTypedArgument(Type argumentType, object value)
		{
		}

		/// <summary>Gets the value of the argument for a simple argument or for an element of an array argument; gets a collection of values for an array argument.</summary>
		/// <returns>An object that represents the value of the argument or element, or a generic <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Reflection.CustomAttributeTypedArgument" /> objects that represent the values of an array-type argument.</returns>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000209")]
		public object Value
		{
			[Token(Token = "0x60013B7")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a string consisting of the argument name, the equal sign, and a string representation of the argument value.</summary>
		/// <returns>A string consisting of the argument name, the equal sign, and a string representation of the argument value.</returns>
		// Token: 0x060013B8 RID: 5048 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013B8")]
		[Address(RVA = "0xAFE740", Offset = "0xAFDB40", VA = "0x10AFE740", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Indicates whether this instance and a specified object are equal.</summary>
		/// <param name="obj">Another object to compare to.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> and this instance are the same type and represent the same value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013B9 RID: 5049 RVA: 0x0000EA30 File Offset: 0x0000CC30
		[Token(Token = "0x60013B9")]
		[Address(RVA = "0xAFE5F0", Offset = "0xAFD9F0", VA = "0x10AFE5F0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
		// Token: 0x060013BA RID: 5050 RVA: 0x0000EA48 File Offset: 0x0000CC48
		[Token(Token = "0x60013BA")]
		[Address(RVA = "0xAFE6E0", Offset = "0xAFDAE0", VA = "0x10AFE6E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000B00 RID: 2816
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B00")]
		private Type argumentType;

		// Token: 0x04000B01 RID: 2817
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000B01")]
		private object value;
	}
}

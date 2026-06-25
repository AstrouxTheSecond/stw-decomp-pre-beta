using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>A platform-specific type that is used to represent a pointer or a handle.</summary>
	// Token: 0x02000175 RID: 373
	[Token(Token = "0x2000175")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct IntPtr : ISerializable
	{
		/// <summary>Initializes a new instance of <see cref="T:System.IntPtr" /> using the specified 32-bit pointer or handle.</summary>
		/// <param name="value">A pointer or handle contained in a 32-bit signed integer.</param>
		// Token: 0x06000E50 RID: 3664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E50")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3BD10", Offset = "0x3B110")]
		public IntPtr(int value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.IntPtr" /> using the specified 64-bit pointer.</summary>
		/// <param name="value">A pointer or handle contained in a 64-bit signed integer.</param>
		/// <exception cref="T:System.OverflowException">On a 32-bit platform, <paramref name="value" /> is too large or too small to represent as an <see cref="T:System.IntPtr" />.</exception>
		// Token: 0x06000E51 RID: 3665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E51")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3BD10", Offset = "0x3B110")]
		public IntPtr(long value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.IntPtr" /> using the specified pointer to an unspecified type.</summary>
		/// <param name="value">A pointer to an unspecified type.</param>
		// Token: 0x06000E52 RID: 3666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E52")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x50780", Offset = "0x4FB80")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x50780", Offset = "0x4FB80")]
		public unsafe IntPtr(void* value)
		{
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E53")]
		[Address(RVA = "0x82FB90", Offset = "0x82EF90", VA = "0x1082FB90")]
		private IntPtr(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the size of this instance.</summary>
		/// <returns>The size of a pointer or handle in this process, measured in bytes. The value of this property is 4 in a 32-bit process, and 8 in a 64-bit process. You can define the process type by setting the <see langword="/platform" /> switch when you compile your code with the C# and Visual Basic compilers.</returns>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0000BF88 File Offset: 0x0000A188
		[Token(Token = "0x17000156")]
		public static int Size
		{
			[Token(Token = "0x6000E54")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize the current <see cref="T:System.IntPtr" /> object.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with data.</param>
		/// <param name="context">The destination for this serialization. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000E55 RID: 3669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E55")]
		[Address(RVA = "0x82FAB0", Offset = "0x82EEB0", VA = "0x1082FAB0", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.IntPtr" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E56 RID: 3670 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
		[Token(Token = "0x6000E56")]
		[Address(RVA = "0x82FA40", Offset = "0x82EE40", VA = "0x1082FA40", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000E57 RID: 3671 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		[Token(Token = "0x6000E57")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the value of this instance to a 64-bit signed integer.</summary>
		/// <returns>A 64-bit signed integer equal to the value of this instance.</returns>
		// Token: 0x06000E58 RID: 3672 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		[Token(Token = "0x6000E58")]
		[Address(RVA = "0x82FB20", Offset = "0x82EF20", VA = "0x1082FB20")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public long ToInt64()
		{
			return 0L;
		}

		/// <summary>Converts the value of this instance to a pointer to an unspecified type.</summary>
		/// <returns>A pointer to <see cref="T:System.Void" />; that is, a pointer to memory containing data of an unspecified type.</returns>
		// Token: 0x06000E59 RID: 3673 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E59")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		public unsafe void* ToPointer()
		{
			return null;
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.IntPtr" /> object to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x06000E5A RID: 3674 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E5A")]
		[Address(RVA = "0x82FB30", Offset = "0x82EF30", VA = "0x1082FB30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.IntPtr" /> object to its equivalent string representation.</summary>
		/// <param name="format">A format specification that governs how the current <see cref="T:System.IntPtr" /> object is converted.</param>
		/// <returns>The string representation of the value of the current <see cref="T:System.IntPtr" /> object.</returns>
		// Token: 0x06000E5B RID: 3675 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E5B")]
		[Address(RVA = "0x82FB60", Offset = "0x82EF60", VA = "0x1082FB60")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Determines whether two specified instances of <see cref="T:System.IntPtr" /> are equal.</summary>
		/// <param name="value1">The first pointer or handle to compare.</param>
		/// <param name="value2">The second pointer or handle to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value1" /> equals <paramref name="value2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E5C RID: 3676 RVA: 0x0000BFE8 File Offset: 0x0000A1E8
		[Token(Token = "0x6000E5C")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool operator ==(IntPtr value1, IntPtr value2)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified instances of <see cref="T:System.IntPtr" /> are not equal.</summary>
		/// <param name="value1">The first pointer or handle to compare.</param>
		/// <param name="value2">The second pointer or handle to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value1" /> does not equal <paramref name="value2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E5D RID: 3677 RVA: 0x0000C000 File Offset: 0x0000A200
		[Token(Token = "0x6000E5D")]
		[Address(RVA = "0x3578E0", Offset = "0x356CE0", VA = "0x103578E0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool operator !=(IntPtr value1, IntPtr value2)
		{
			return default(bool);
		}

		/// <summary>Converts the value of a 32-bit signed integer to an <see cref="T:System.IntPtr" />.</summary>
		/// <param name="value">A 32-bit signed integer.</param>
		/// <returns>A new instance of <see cref="T:System.IntPtr" /> initialized to <paramref name="value" />.</returns>
		// Token: 0x06000E5E RID: 3678 RVA: 0x0000C018 File Offset: 0x0000A218
		[Token(Token = "0x6000E5E")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3BD10", Offset = "0x3B110")]
		public static explicit operator IntPtr(int value)
		{
			return 0;
		}

		/// <summary>Converts the value of a 64-bit signed integer to an <see cref="T:System.IntPtr" />.</summary>
		/// <param name="value">A 64-bit signed integer.</param>
		/// <returns>A new instance of <see cref="T:System.IntPtr" /> initialized to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">On a 32-bit platform, <paramref name="value" /> is too large to represent as an <see cref="T:System.IntPtr" />.</exception>
		// Token: 0x06000E5F RID: 3679 RVA: 0x0000C030 File Offset: 0x0000A230
		[Token(Token = "0x6000E5F")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3BD10", Offset = "0x3B110")]
		public static explicit operator IntPtr(long value)
		{
			return 0;
		}

		/// <summary>Converts the specified pointer to an unspecified type to an <see cref="T:System.IntPtr" />.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">A pointer to an unspecified type.</param>
		/// <returns>A new instance of <see cref="T:System.IntPtr" /> initialized to <paramref name="value" />.</returns>
		// Token: 0x06000E60 RID: 3680 RVA: 0x0000C048 File Offset: 0x0000A248
		[Token(Token = "0x6000E60")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x50D30", Offset = "0x50130")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x50D30", Offset = "0x50130")]
		public unsafe static explicit operator IntPtr(void* value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.IntPtr" /> to a 32-bit signed integer.</summary>
		/// <param name="value">The pointer or handle to convert.</param>
		/// <returns>The contents of <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">On a 64-bit platform, the value of <paramref name="value" /> is too large to represent as a 32-bit signed integer.</exception>
		// Token: 0x06000E61 RID: 3681 RVA: 0x0000C060 File Offset: 0x0000A260
		[Token(Token = "0x6000E61")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public static explicit operator int(IntPtr value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.IntPtr" /> to a 64-bit signed integer.</summary>
		/// <param name="value">The pointer or handle to convert.</param>
		/// <returns>The contents of <paramref name="value" />.</returns>
		// Token: 0x06000E62 RID: 3682 RVA: 0x0000C078 File Offset: 0x0000A278
		[Token(Token = "0x6000E62")]
		[Address(RVA = "0x72A1B0", Offset = "0x7295B0", VA = "0x1072A1B0")]
		public static explicit operator long(IntPtr value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.IntPtr" /> to a pointer to an unspecified type.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">The pointer or handle to convert.</param>
		/// <returns>The contents of <paramref name="value" />.</returns>
		// Token: 0x06000E63 RID: 3683 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E63")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe static explicit operator void*(IntPtr value)
		{
			return null;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0000C090 File Offset: 0x0000A290
		[Token(Token = "0x6000E64")]
		[Address(RVA = "0x246D30", Offset = "0x246130", VA = "0x10246D30")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal bool IsNull()
		{
			return default(bool);
		}

		// Token: 0x0400060B RID: 1547
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400060B")]
		private unsafe void* m_value;

		/// <summary>A read-only field that represents a pointer or handle that has been initialized to zero.</summary>
		// Token: 0x0400060C RID: 1548
		[Token(Token = "0x400060C")]
		public static readonly IntPtr Zero;
	}
}

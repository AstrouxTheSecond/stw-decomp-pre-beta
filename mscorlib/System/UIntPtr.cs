using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>A platform-specific type that is used to represent a pointer or a handle.</summary>
	// Token: 0x020001A4 RID: 420
	[Token(Token = "0x20001A4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Serializable]
	public struct UIntPtr : ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.UIntPtr" /> structure using the specified 32-bit pointer or handle.</summary>
		/// <param name="value">A pointer or handle contained in a 32-bit unsigned integer.</param>
		// Token: 0x06000FAB RID: 4011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FAB")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		public UIntPtr(uint value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.UIntPtr" /> using the specified pointer to an unspecified type.</summary>
		/// <param name="value">A pointer to an unspecified type.</param>
		// Token: 0x06000FAC RID: 4012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FAC")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe UIntPtr(void* value)
		{
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.UIntPtr" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000FAD RID: 4013 RVA: 0x0000C990 File Offset: 0x0000AB90
		[Token(Token = "0x6000FAD")]
		[Address(RVA = "0xFF86C0", Offset = "0xFF7AC0", VA = "0x10FF86C0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000FAE RID: 4014 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		[Token(Token = "0x6000FAE")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x06000FAF RID: 4015 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FAF")]
		[Address(RVA = "0xFF87A0", Offset = "0xFF7BA0", VA = "0x10FF87A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize the current <see cref="T:System.UIntPtr" /> object.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with data.</param>
		/// <param name="context">The destination for this serialization. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000FB0 RID: 4016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FB0")]
		[Address(RVA = "0xFF8730", Offset = "0xFF7B30", VA = "0x10FF8730", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Determines whether two specified instances of <see cref="T:System.UIntPtr" /> are equal.</summary>
		/// <param name="value1">The first pointer or handle to compare.</param>
		/// <param name="value2">The second pointer or handle to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value1" /> equals <paramref name="value2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000FB1 RID: 4017 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		[Token(Token = "0x6000FB1")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		public static bool operator ==(UIntPtr value1, UIntPtr value2)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified <see cref="T:System.UIntPtr" /> to a 64-bit unsigned integer.</summary>
		/// <param name="value">The pointer or handle to convert.</param>
		/// <returns>The contents of <paramref name="value" />.</returns>
		// Token: 0x06000FB2 RID: 4018 RVA: 0x0000C9D8 File Offset: 0x0000ABD8
		[Token(Token = "0x6000FB2")]
		[Address(RVA = "0x3E67B0", Offset = "0x3E5BB0", VA = "0x103E67B0")]
		public static explicit operator ulong(UIntPtr value)
		{
			return 0UL;
		}

		/// <summary>Converts the specified pointer to an unspecified type to an <see cref="T:System.UIntPtr" />.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">A pointer to an unspecified type.</param>
		/// <returns>A new instance of <see cref="T:System.UIntPtr" /> initialized to <paramref name="value" />.</returns>
		// Token: 0x06000FB3 RID: 4019 RVA: 0x0000C9F0 File Offset: 0x0000ABF0
		[Token(Token = "0x6000FB3")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe static explicit operator UIntPtr(void* value)
		{
			return 0;
		}

		/// <summary>Gets the size of this instance.</summary>
		/// <returns>The size of a pointer or handle on this platform, measured in bytes. The value of this property is 4 on a 32-bit platform, and 8 on a 64-bit platform.</returns>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0000CA08 File Offset: 0x0000AC08
		[Token(Token = "0x17000178")]
		public static int Size
		{
			[Token(Token = "0x6000FB4")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000FB5")]
		[Address(RVA = "0xFF8800", Offset = "0xFF7C00", VA = "0x10FF8800")]
		static UIntPtr()
		{
		}

		/// <summary>A read-only field that represents a pointer or handle that has been initialized to zero.</summary>
		// Token: 0x0400086E RID: 2158
		[Token(Token = "0x400086E")]
		public static readonly UIntPtr Zero;

		// Token: 0x0400086F RID: 2159
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400086F")]
		private unsafe void* _pointer;
	}
}

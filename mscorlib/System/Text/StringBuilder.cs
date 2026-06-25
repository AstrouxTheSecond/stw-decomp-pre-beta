using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Represents a mutable string of characters. This class cannot be inherited.</summary>
	// Token: 0x020001D3 RID: 467
	[Token(Token = "0x20001D3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4BE80", Offset = "0x4B280")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x4BE80", Offset = "0x4B280")]
	[Serializable]
	[StructLayout(0)]
	public sealed class StringBuilder : ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.StringBuilder" /> class.</summary>
		// Token: 0x0600111F RID: 4383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600111F")]
		[Address(RVA = "0xB8FFB0", Offset = "0xB8F3B0", VA = "0x10B8FFB0")]
		public StringBuilder()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.StringBuilder" /> class using the specified capacity.</summary>
		/// <param name="capacity">The suggested starting size of this instance.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06001120 RID: 4384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001120")]
		[Address(RVA = "0xB8FBF0", Offset = "0xB8EFF0", VA = "0x10B8FBF0")]
		public StringBuilder(int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.StringBuilder" /> class using the specified string.</summary>
		/// <param name="value">The string used to initialize the value of the instance. If <paramref name="value" /> is <see langword="null" />, the new <see cref="T:System.Text.StringBuilder" /> will contain the empty string (that is, it contains <see cref="F:System.String.Empty" />).</param>
		// Token: 0x06001121 RID: 4385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001121")]
		[Address(RVA = "0xB8FEE0", Offset = "0xB8F2E0", VA = "0x10B8FEE0")]
		public StringBuilder(string value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.StringBuilder" /> class using the specified string and capacity.</summary>
		/// <param name="value">The string used to initialize the value of the instance. If <paramref name="value" /> is <see langword="null" />, the new <see cref="T:System.Text.StringBuilder" /> will contain the empty string (that is, it contains <see cref="F:System.String.Empty" />).</param>
		/// <param name="capacity">The suggested starting size of the <see cref="T:System.Text.StringBuilder" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06001122 RID: 4386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001122")]
		[Address(RVA = "0xB8FF10", Offset = "0xB8F310", VA = "0x10B8FF10")]
		public StringBuilder(string value, int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.StringBuilder" /> class from the specified substring and capacity.</summary>
		/// <param name="value">The string that contains the substring used to initialize the value of this instance. If <paramref name="value" /> is <see langword="null" />, the new <see cref="T:System.Text.StringBuilder" /> will contain the empty string (that is, it contains <see cref="F:System.String.Empty" />).</param>
		/// <param name="startIndex">The position within <paramref name="value" /> where the substring begins.</param>
		/// <param name="length">The number of characters in the substring.</param>
		/// <param name="capacity">The suggested starting size of the <see cref="T:System.Text.StringBuilder" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> plus <paramref name="length" /> is not a position within <paramref name="value" />.</exception>
		// Token: 0x06001123 RID: 4387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001123")]
		[Address(RVA = "0xB8F9F0", Offset = "0xB8EDF0", VA = "0x10B8F9F0")]
		public StringBuilder(string value, int startIndex, int length, int capacity)
		{
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001124")]
		[Address(RVA = "0xB8FC90", Offset = "0xB8F090", VA = "0x10B8FC90")]
		private StringBuilder(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data necessary to deserialize the current <see cref="T:System.Text.StringBuilder" /> object.</summary>
		/// <param name="info">The object to populate with serialization information.</param>
		/// <param name="context">The place to store and retrieve serialized data. Reserved for future use.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06001125 RID: 4389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001125")]
		[Address(RVA = "0xB8F4A0", Offset = "0xB8E8A0", VA = "0x10B8F4A0", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets or sets the maximum number of characters that can be contained in the memory allocated by the current instance.</summary>
		/// <returns>The maximum number of characters that can be contained in the memory allocated by the current instance. Its value can range from <see cref="P:System.Text.StringBuilder.Length" /> to <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than the current length of this instance.  
		///  -or-  
		///  The value specified for a set operation is greater than the maximum capacity.</exception>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0000D890 File Offset: 0x0000BA90
		[Token(Token = "0x170001B6")]
		public int Capacity
		{
			[Token(Token = "0x6001126")]
			[Address(RVA = "0xB90010", Offset = "0xB8F410", VA = "0x10B90010")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the maximum capacity of this instance.</summary>
		/// <returns>The maximum number of characters this instance can hold.</returns>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
		[Token(Token = "0x170001B7")]
		public int MaxCapacity
		{
			[Token(Token = "0x6001127")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the value of this instance to a <see cref="T:System.String" />.</summary>
		/// <returns>A string whose value is the same as this instance.</returns>
		// Token: 0x06001128 RID: 4392 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001128")]
		[Address(RVA = "0xB8F8D0", Offset = "0xB8ECD0", VA = "0x10B8F8D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of a substring of this instance to a <see cref="T:System.String" />.</summary>
		/// <param name="startIndex">The starting position of the substring in this instance.</param>
		/// <param name="length">The length of the substring.</param>
		/// <returns>A string whose value is the same as the specified substring of this instance.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="length" /> is less than zero.  
		/// -or-  
		/// The sum of <paramref name="startIndex" /> and <paramref name="length" /> is greater than the length of the current instance.</exception>
		// Token: 0x06001129 RID: 4393 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001129")]
		[Address(RVA = "0xB8F6D0", Offset = "0xB8EAD0", VA = "0x10B8F6D0")]
		public string ToString(int startIndex, int length)
		{
			return null;
		}

		/// <summary>Removes all characters from the current <see cref="T:System.Text.StringBuilder" /> instance.</summary>
		/// <returns>An object whose <see cref="P:System.Text.StringBuilder.Length" /> is 0 (zero).</returns>
		// Token: 0x0600112A RID: 4394 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600112A")]
		[Address(RVA = "0xB8DF00", Offset = "0xB8D300", VA = "0x10B8DF00")]
		public StringBuilder Clear()
		{
			return null;
		}

		/// <summary>Gets or sets the length of the current <see cref="T:System.Text.StringBuilder" /> object.</summary>
		/// <returns>The length of this instance.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than zero or greater than <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0000D8C0 File Offset: 0x0000BAC0
		// (set) Token: 0x0600112C RID: 4396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B8")]
		public int Length
		{
			[Token(Token = "0x600112B")]
			[Address(RVA = "0xB900C0", Offset = "0xB8F4C0", VA = "0x10B900C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600112C")]
			[Address(RVA = "0xB90180", Offset = "0xB8F580", VA = "0x10B90180")]
			set
			{
			}
		}

		/// <summary>Gets or sets the character at the specified character position in this instance.</summary>
		/// <param name="index">The position of the character.</param>
		/// <returns>The Unicode character at position <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the bounds of this instance while setting a character.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is outside the bounds of this instance while getting a character.</exception>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B9")]
		public char Chars
		{
			[Token(Token = "0x600112D")]
			[Address(RVA = "0xB90030", Offset = "0xB8F430", VA = "0x10B90030")]
			get
			{
				return '\0';
			}
			[Token(Token = "0x600112E")]
			[Address(RVA = "0xB900D0", Offset = "0xB8F4D0", VA = "0x10B900D0")]
			set
			{
			}
		}

		/// <summary>Appends a specified number of copies of the string representation of a Unicode character to this instance.</summary>
		/// <param name="value">The character to append.</param>
		/// <param name="repeatCount">The number of times to append <paramref name="value" />.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="repeatCount" /> is less than zero.  
		/// -or-  
		/// Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">Out of memory.</exception>
		// Token: 0x0600112F RID: 4399 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600112F")]
		[Address(RVA = "0xB8DB40", Offset = "0xB8CF40", VA = "0x10B8DB40")]
		public StringBuilder Append(char value, int repeatCount)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified subarray of Unicode characters to this instance.</summary>
		/// <param name="value">A character array.</param>
		/// <param name="startIndex">The starting position in <paramref name="value" />.</param>
		/// <param name="charCount">The number of characters to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />, and <paramref name="startIndex" /> and <paramref name="charCount" /> are not zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> + <paramref name="charCount" /> is greater than the length of <paramref name="value" />.  
		/// -or-  
		/// Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001130 RID: 4400 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001130")]
		[Address(RVA = "0xB8D910", Offset = "0xB8CD10", VA = "0x10B8D910")]
		public StringBuilder Append(char[] value, int startIndex, int charCount)
		{
			return null;
		}

		/// <summary>Appends a copy of the specified string to this instance.</summary>
		/// <param name="value">The string to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001131 RID: 4401 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001131")]
		[Address(RVA = "0xB8DE00", Offset = "0xB8D200", VA = "0x10B8DE00")]
		public StringBuilder Append(string value)
		{
			return null;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001132")]
		[Address(RVA = "0xB8D6D0", Offset = "0xB8CAD0", VA = "0x10B8D6D0")]
		private void AppendHelper(string value)
		{
		}

		/// <summary>Appends a copy of a specified substring to this instance.</summary>
		/// <param name="value">The string that contains the substring to append.</param>
		/// <param name="startIndex">The starting position of the substring within <paramref name="value" />.</param>
		/// <param name="count">The number of characters in <paramref name="value" /> to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />, and <paramref name="startIndex" /> and <paramref name="count" /> are not zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> + <paramref name="count" /> is greater than the length of <paramref name="value" />.  
		/// -or-  
		/// Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001133 RID: 4403 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001133")]
		[Address(RVA = "0xB8DC00", Offset = "0xB8D000", VA = "0x10B8DC00")]
		public StringBuilder Append(string value, int startIndex, int count)
		{
			return null;
		}

		/// <summary>Appends the default line terminator to the end of the current <see cref="T:System.Text.StringBuilder" /> object.</summary>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001134 RID: 4404 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001134")]
		[Address(RVA = "0xB8D730", Offset = "0xB8CB30", VA = "0x10B8D730")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public StringBuilder AppendLine()
		{
			return null;
		}

		/// <summary>Appends a copy of the specified string followed by the default line terminator to the end of the current <see cref="T:System.Text.StringBuilder" /> object.</summary>
		/// <param name="value">The string to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001135 RID: 4405 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001135")]
		[Address(RVA = "0xB8D700", Offset = "0xB8CB00", VA = "0x10B8D700")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public StringBuilder AppendLine(string value)
		{
			return null;
		}

		/// <summary>Inserts one or more copies of a specified string into this instance at the specified character position.</summary>
		/// <param name="index">The position in this instance where insertion begins.</param>
		/// <param name="value">The string to insert.</param>
		/// <param name="count">The number of times to insert <paramref name="value" />.</param>
		/// <returns>A reference to this instance after insertion has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the current length of this instance.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.OutOfMemoryException">The current length of this <see cref="T:System.Text.StringBuilder" /> object plus the length of <paramref name="value" /> times <paramref name="count" /> exceeds <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001136 RID: 4406 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001136")]
		[Address(RVA = "0xB8E3C0", Offset = "0xB8D7C0", VA = "0x10B8E3C0")]
		public StringBuilder Insert(int index, string value, int count)
		{
			return null;
		}

		/// <summary>Removes the specified range of characters from this instance.</summary>
		/// <param name="startIndex">The zero-based position in this instance where removal begins.</param>
		/// <param name="length">The number of characters to remove.</param>
		/// <returns>A reference to this instance after the excise operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">If <paramref name="startIndex" /> or <paramref name="length" /> is less than zero, or <paramref name="startIndex" /> + <paramref name="length" /> is greater than the length of this instance.</exception>
		// Token: 0x06001137 RID: 4407 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001137")]
		[Address(RVA = "0xB8EC50", Offset = "0xB8E050", VA = "0x10B8EC50")]
		public StringBuilder Remove(int startIndex, int length)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified 8-bit unsigned integer to this instance.</summary>
		/// <param name="value">The value to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001138 RID: 4408 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001138")]
		[Address(RVA = "0xB8D8A0", Offset = "0xB8CCA0", VA = "0x10B8D8A0")]
		public StringBuilder Append(byte value)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified <see cref="T:System.Char" /> object to this instance.</summary>
		/// <param name="value">The UTF-16-encoded code unit to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001139 RID: 4409 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001139")]
		[Address(RVA = "0xB8D750", Offset = "0xB8CB50", VA = "0x10B8D750")]
		public StringBuilder Append(char value)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified 32-bit signed integer to this instance.</summary>
		/// <param name="value">The value to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600113A RID: 4410 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600113A")]
		[Address(RVA = "0xB8DA60", Offset = "0xB8CE60", VA = "0x10B8DA60")]
		public StringBuilder Append(int value)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified 64-bit signed integer to this instance.</summary>
		/// <param name="value">The value to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600113B RID: 4411 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600113B")]
		[Address(RVA = "0xB8DD90", Offset = "0xB8D190", VA = "0x10B8DD90")]
		public StringBuilder Append(long value)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified single-precision floating-point number to this instance.</summary>
		/// <param name="value">The value to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600113C RID: 4412 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600113C")]
		[Address(RVA = "0xB8DAD0", Offset = "0xB8CED0", VA = "0x10B8DAD0")]
		public StringBuilder Append(float value)
		{
			return null;
		}

		/// <summary>Appends the string representation of a specified object to this instance.</summary>
		/// <param name="value">The object to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600113D RID: 4413 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600113D")]
		[Address(RVA = "0xB8DD20", Offset = "0xB8D120", VA = "0x10B8DD20")]
		public StringBuilder Append(object value)
		{
			return null;
		}

		/// <summary>Appends the string representation of the Unicode characters in a specified array to this instance.</summary>
		/// <param name="value">The array of characters to append.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600113E RID: 4414 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600113E")]
		[Address(RVA = "0xB8DD60", Offset = "0xB8D160", VA = "0x10B8DD60")]
		public StringBuilder Append(char[] value)
		{
			return null;
		}

		/// <summary>Inserts a string into this instance at the specified character position.</summary>
		/// <param name="index">The position in this instance where insertion begins.</param>
		/// <param name="value">The string to insert.</param>
		/// <returns>A reference to this instance after the insert operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the current length of this instance.  
		/// -or-  
		/// The current length of this <see cref="T:System.Text.StringBuilder" /> object plus the length of <paramref name="value" /> exceeds <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600113F RID: 4415 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600113F")]
		[Address(RVA = "0xB8E300", Offset = "0xB8D700", VA = "0x10B8E300")]
		public StringBuilder Insert(int index, string value)
		{
			return null;
		}

		/// <summary>Inserts the string representation of a specified Unicode character into this instance at the specified character position.</summary>
		/// <param name="index">The position in this instance where insertion begins.</param>
		/// <param name="value">The value to insert.</param>
		/// <returns>A reference to this instance after the insert operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the length of this instance.  
		/// -or-  
		/// Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001140 RID: 4416 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001140")]
		[Address(RVA = "0xB8E3A0", Offset = "0xB8D7A0", VA = "0x10B8E3A0")]
		public StringBuilder Insert(int index, char value)
		{
			return null;
		}

		/// <summary>Appends the string returned by processing a composite format string, which contains zero or more format items, to this instance. Each format item is replaced by the string representation of a single argument.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">An object to format.</param>
		/// <returns>A reference to this instance with <paramref name="format" /> appended. Each format item in <paramref name="format" /> is replaced by the string representation of <paramref name="arg0" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to 1.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of the expanded string would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001141 RID: 4417 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001141")]
		[Address(RVA = "0xB8D690", Offset = "0xB8CA90", VA = "0x10B8D690")]
		public StringBuilder AppendFormat(string format, object arg0)
		{
			return null;
		}

		/// <summary>Appends the string returned by processing a composite format string, which contains zero or more format items, to this instance. Each format item is replaced by the string representation of either of two arguments.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <returns>A reference to this instance with <paramref name="format" /> appended. Each format item in <paramref name="format" /> is replaced by the string representation of the corresponding object argument.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to 2.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of the expanded string would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001142 RID: 4418 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001142")]
		[Address(RVA = "0xB8D640", Offset = "0xB8CA40", VA = "0x10B8D640")]
		public StringBuilder AppendFormat(string format, object arg0, object arg1)
		{
			return null;
		}

		/// <summary>Appends the string returned by processing a composite format string, which contains zero or more format items, to this instance. Each format item is replaced by the string representation of either of three arguments.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <param name="arg2">The third object to format.</param>
		/// <returns>A reference to this instance with <paramref name="format" /> appended. Each format item in <paramref name="format" /> is replaced by the string representation of the corresponding object argument.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to 3.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of the expanded string would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001143 RID: 4419 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001143")]
		[Address(RVA = "0xB8D5A0", Offset = "0xB8C9A0", VA = "0x10B8D5A0")]
		public StringBuilder AppendFormat(string format, object arg0, object arg1, object arg2)
		{
			return null;
		}

		/// <summary>Appends the string returned by processing a composite format string, which contains zero or more format items, to this instance. Each format item is replaced by the string representation of a corresponding argument in a parameter array.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="args">An array of objects to format.</param>
		/// <returns>A reference to this instance with <paramref name="format" /> appended. Each format item in <paramref name="format" /> is replaced by the string representation of the corresponding object argument.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> or <paramref name="args" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to the length of the <paramref name="args" /> array.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of the expanded string would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001144 RID: 4420 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001144")]
		[Address(RVA = "0xB8D500", Offset = "0xB8C900", VA = "0x10B8D500")]
		public StringBuilder AppendFormat(string format, params object[] args)
		{
			return null;
		}

		/// <summary>Appends the string returned by processing a composite format string, which contains zero or more format items, to this instance. Each format item is replaced by the string representation of a single argument using a specified format provider.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The object to format.</param>
		/// <returns>A reference to this instance after the append operation has completed. After the append operation, this instance contains any data that existed before the operation, suffixed by a copy of <paramref name="format" /> in which any format specification is replaced by the string representation of <paramref name="arg0" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to one (1).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of the expanded string would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001145 RID: 4421 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001145")]
		[Address(RVA = "0xB8D4B0", Offset = "0xB8C8B0", VA = "0x10B8D4B0")]
		public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0)
		{
			return null;
		}

		/// <summary>Appends the string returned by processing a composite format string, which contains zero or more format items, to this instance. Each format item is replaced by the string representation of either of two arguments using a specified format provider.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <returns>A reference to this instance after the append operation has completed. After the append operation, this instance contains any data that existed before the operation, suffixed by a copy of <paramref name="format" /> where any format specification is replaced by the string representation of the corresponding object argument.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to 2 (two).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of the expanded string would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001146 RID: 4422 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001146")]
		[Address(RVA = "0xB8D5F0", Offset = "0xB8C9F0", VA = "0x10B8D5F0")]
		public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0, object arg1)
		{
			return null;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001147")]
		[Address(RVA = "0xB8E0A0", Offset = "0xB8D4A0", VA = "0x10B8E0A0")]
		private static void FormatError()
		{
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001148")]
		[Address(RVA = "0xB8CF20", Offset = "0xB8C320", VA = "0x10B8CF20")]
		internal StringBuilder AppendFormatHelper(IFormatProvider provider, string format, ParamsArray args)
		{
			return null;
		}

		/// <summary>Replaces all occurrences of a specified string in this instance with another specified string.</summary>
		/// <param name="oldValue">The string to replace.</param>
		/// <param name="newValue">The string that replaces <paramref name="oldValue" />, or <see langword="null" />.</param>
		/// <returns>A reference to this instance with all instances of <paramref name="oldValue" /> replaced by <paramref name="newValue" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="oldValue" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="oldValue" /> is zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x06001149 RID: 4425 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001149")]
		[Address(RVA = "0xB8F3C0", Offset = "0xB8E7C0", VA = "0x10B8F3C0")]
		public StringBuilder Replace(string oldValue, string newValue)
		{
			return null;
		}

		/// <summary>Replaces, within a substring of this instance, all occurrences of a specified string with another specified string.</summary>
		/// <param name="oldValue">The string to replace.</param>
		/// <param name="newValue">The string that replaces <paramref name="oldValue" />, or <see langword="null" />.</param>
		/// <param name="startIndex">The position in this instance where the substring begins.</param>
		/// <param name="count">The length of the substring.</param>
		/// <returns>A reference to this instance with all instances of <paramref name="oldValue" /> replaced by <paramref name="newValue" /> in the range from <paramref name="startIndex" /> to <paramref name="startIndex" /> + <paramref name="count" /> - 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="oldValue" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="oldValue" /> is zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> plus <paramref name="count" /> indicates a character position not within this instance.  
		/// -or-  
		/// Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		// Token: 0x0600114A RID: 4426 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600114A")]
		[Address(RVA = "0xB8F080", Offset = "0xB8E480", VA = "0x10B8F080")]
		public StringBuilder Replace(string oldValue, string newValue, int startIndex, int count)
		{
			return null;
		}

		/// <summary>Appends an array of Unicode characters starting at a specified address to this instance.</summary>
		/// <param name="value">A pointer to an array of characters.</param>
		/// <param name="valueCount">The number of characters in the array.</param>
		/// <returns>A reference to this instance after the append operation has completed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="valueCount" /> is less than zero.  
		/// -or-  
		/// Enlarging the value of this instance would exceed <see cref="P:System.Text.StringBuilder.MaxCapacity" />.</exception>
		/// <exception cref="T:System.NullReferenceException">
		///   <paramref name="value" /> is a null pointer.</exception>
		// Token: 0x0600114B RID: 4427 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600114B")]
		[Address(RVA = "0xB8D7B0", Offset = "0xB8CBB0", VA = "0x10B8D7B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe StringBuilder Append(char* value, int valueCount)
		{
			return null;
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114C")]
		[Address(RVA = "0xB8E100", Offset = "0xB8D500", VA = "0x10B8E100")]
		private unsafe void Insert(int index, char* value, int valueCount)
		{
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114D")]
		[Address(RVA = "0xB8ED70", Offset = "0xB8E170", VA = "0x10B8ED70")]
		private void ReplaceAllInChunk(int[] replacements, int replacementsCount, StringBuilder sourceChunk, int removeCount, string value)
		{
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0000D8F0 File Offset: 0x0000BAF0
		[Token(Token = "0x600114E")]
		[Address(RVA = "0xB8F3F0", Offset = "0xB8E7F0", VA = "0x10B8F3F0")]
		private bool StartsWith(StringBuilder chunk, int indexInChunk, int count, string value)
		{
			return default(bool);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114F")]
		[Address(RVA = "0xB8EED0", Offset = "0xB8E2D0", VA = "0x10B8EED0")]
		private unsafe void ReplaceInPlaceAtChunk(ref StringBuilder chunk, ref int indexInChunk, char* value, int count)
		{
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001150")]
		[Address(RVA = "0xB8F620", Offset = "0xB8EA20", VA = "0x10B8F620")]
		private unsafe static void ThreadSafeCopy(char* sourcePtr, char[] destination, int destinationIndex, int count)
		{
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001151")]
		[Address(RVA = "0xB8F570", Offset = "0xB8E970", VA = "0x10B8F570")]
		private static void ThreadSafeCopy(char[] source, int sourceIndex, char[] destination, int destinationIndex, int count)
		{
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001152")]
		[Address(RVA = "0xB8E070", Offset = "0xB8D470", VA = "0x10B8E070")]
		private StringBuilder FindChunkForIndex(int index)
		{
			return null;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001153")]
		[Address(RVA = "0xB8EA60", Offset = "0xB8DE60", VA = "0x10B8EA60")]
		private StringBuilder Next(StringBuilder chunk)
		{
			return null;
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001154")]
		[Address(RVA = "0xB8DF20", Offset = "0xB8D320", VA = "0x10B8DF20")]
		private void ExpandByABlock(int minBlockCharCount)
		{
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001155")]
		[Address(RVA = "0xB8FC50", Offset = "0xB8F050", VA = "0x10B8FC50")]
		private StringBuilder(StringBuilder from)
		{
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001156")]
		[Address(RVA = "0xB8E6A0", Offset = "0xB8DAA0", VA = "0x10B8E6A0")]
		private void MakeRoom(int index, int count, out StringBuilder chunk, out int indexInChunk, bool doneMoveFollowingChars)
		{
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001157")]
		[Address(RVA = "0xB8FF50", Offset = "0xB8F350", VA = "0x10B8FF50")]
		private StringBuilder(int size, int maxCapacity, StringBuilder previousBlock)
		{
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001158")]
		[Address(RVA = "0xB8EAA0", Offset = "0xB8DEA0", VA = "0x10B8EAA0")]
		private void Remove(int startIndex, int count, out StringBuilder chunk, out int indexInChunk)
		{
		}

		// Token: 0x04000945 RID: 2373
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000945")]
		internal char[] m_ChunkChars;

		// Token: 0x04000946 RID: 2374
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000946")]
		internal StringBuilder m_ChunkPrevious;

		// Token: 0x04000947 RID: 2375
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000947")]
		internal int m_ChunkLength;

		// Token: 0x04000948 RID: 2376
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000948")]
		internal int m_ChunkOffset;

		// Token: 0x04000949 RID: 2377
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000949")]
		internal int m_MaxCapacity;

		// Token: 0x0400094A RID: 2378
		[Token(Token = "0x400094A")]
		internal const int DefaultCapacity = 16;

		// Token: 0x0400094B RID: 2379
		[Token(Token = "0x400094B")]
		private const string CapacityField = "Capacity";

		// Token: 0x0400094C RID: 2380
		[Token(Token = "0x400094C")]
		private const string MaxCapacityField = "m_MaxCapacity";

		// Token: 0x0400094D RID: 2381
		[Token(Token = "0x400094D")]
		private const string StringValueField = "m_StringValue";

		// Token: 0x0400094E RID: 2382
		[Token(Token = "0x400094E")]
		private const string ThreadIDField = "m_currentThread";

		// Token: 0x0400094F RID: 2383
		[Token(Token = "0x400094F")]
		internal const int MaxChunkSize = 8000;
	}
}

using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a value type that can be assigned <see langword="null" />.</summary>
	/// <typeparam name="T">The underlying value type of the <see cref="T:System.Nullable`1" /> generic type.</typeparam>
	// Token: 0x02000180 RID: 384
	[Token(Token = "0x2000180")]
	[DebuggerStepThrough]
	[Serializable]
	public struct Nullable<T> where T : struct
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Nullable`1" /> structure to the specified value.</summary>
		/// <param name="value">A value type.</param>
		// Token: 0x06000E8F RID: 3727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E8F")]
		[Address(RVA = "0xAA8570", Offset = "0xAA7970", VA = "0x10AA8570")]
		public Nullable(T value)
		{
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Nullable`1" /> object has a valid value of its underlying type.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Nullable`1" /> object has a value; <see langword="false" /> if the current <see cref="T:System.Nullable`1" /> object has no value.</returns>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x0000C168 File Offset: 0x0000A368
		[Token(Token = "0x1700015D")]
		public bool HasValue
		{
			[Token(Token = "0x6000E90")]
			[Address(RVA = "0x4267C0", Offset = "0x425BC0", VA = "0x104267C0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Nullable`1" /> object if it has been assigned a valid underlying value.</summary>
		/// <returns>The value of the current <see cref="T:System.Nullable`1" /> object if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="true" />. An exception is thrown if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="false" />.</exception>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700015E")]
		public T Value
		{
			[Token(Token = "0x6000E91")]
			[Address(RVA = "0xAF5B80", Offset = "0xAF4F80", VA = "0x10AF5B80")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates whether the current <see cref="T:System.Nullable`1" /> object is equal to a specified object.</summary>
		/// <param name="other">An object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="other" /> parameter is equal to the current <see cref="T:System.Nullable`1" /> object; otherwise, <see langword="false" />.  
		/// This table describes how equality is defined for the compared values:  
		///  Return Value  
		///
		///  Description  
		///
		/// <see langword="true" /> The <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="false" />, and the <paramref name="other" /> parameter is <see langword="null" />. That is, two null values are equal by definition.  
		///
		/// -or-  
		///
		/// The <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="true" />, and the value returned by the <see cref="P:System.Nullable`1.Value" /> property is equal to the <paramref name="other" /> parameter.  
		///
		/// <see langword="false" /> The <see cref="P:System.Nullable`1.HasValue" /> property for the current <see cref="T:System.Nullable`1" /> structure is <see langword="true" />, and the <paramref name="other" /> parameter is <see langword="null" />.  
		///
		/// -or-  
		///
		/// The <see cref="P:System.Nullable`1.HasValue" /> property for the current <see cref="T:System.Nullable`1" /> structure is <see langword="false" />, and the <paramref name="other" /> parameter is not <see langword="null" />.  
		///
		/// -or-  
		///
		/// The <see cref="P:System.Nullable`1.HasValue" /> property for the current <see cref="T:System.Nullable`1" /> structure is <see langword="true" />, and the value returned by the <see cref="P:System.Nullable`1.Value" /> property is not equal to the <paramref name="other" /> parameter.</returns>
		// Token: 0x06000E92 RID: 3730 RVA: 0x0000C180 File Offset: 0x0000A380
		[Token(Token = "0x6000E92")]
		[Address(RVA = "0xAF3EB0", Offset = "0xAF32B0", VA = "0x10AF3EB0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0000C198 File Offset: 0x0000A398
		[Token(Token = "0x6000E93")]
		[Address(RVA = "0xAF40F0", Offset = "0xAF34F0", VA = "0x10AF40F0")]
		private bool Equals(T? other)
		{
			return default(bool);
		}

		/// <summary>Retrieves the hash code of the object returned by the <see cref="P:System.Nullable`1.Value" /> property.</summary>
		/// <returns>The hash code of the object returned by the <see cref="P:System.Nullable`1.Value" /> property if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="true" />, or zero if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="false" />.</returns>
		// Token: 0x06000E94 RID: 3732 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0xAF4DA0", Offset = "0xAF41A0", VA = "0x10AF4DA0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Retrieves the value of the current <see cref="T:System.Nullable`1" /> object, or the default value of the underlying type.</summary>
		/// <returns>The value of the <see cref="P:System.Nullable`1.Value" /> property if the  <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="true" />; otherwise, the default value of the underlying type.</returns>
		// Token: 0x06000E95 RID: 3733 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E95")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
		public T GetValueOrDefault()
		{
			return null;
		}

		/// <summary>Retrieves the value of the current <see cref="T:System.Nullable`1" /> object, or the specified default value.</summary>
		/// <param name="defaultValue">A value to return if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="false" />.</param>
		/// <returns>The value of the <see cref="P:System.Nullable`1.Value" /> property if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="true" />; otherwise, the <paramref name="defaultValue" /> parameter.</returns>
		// Token: 0x06000E96 RID: 3734 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E96")]
		[Address(RVA = "0xAA73E0", Offset = "0xAA67E0", VA = "0x10AA73E0")]
		public T GetValueOrDefault(T defaultValue)
		{
			return null;
		}

		/// <summary>Returns the text representation of the value of the current <see cref="T:System.Nullable`1" /> object.</summary>
		/// <returns>The text representation of the value of the current <see cref="T:System.Nullable`1" /> object if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="true" />, or an empty string ("") if the <see cref="P:System.Nullable`1.HasValue" /> property is <see langword="false" />.</returns>
		// Token: 0x06000E97 RID: 3735 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E97")]
		[Address(RVA = "0xAF51E0", Offset = "0xAF45E0", VA = "0x10AF51E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E98")]
		[Address(RVA = "0xAF3350", Offset = "0xAF2750", VA = "0x10AF3350")]
		private static object Box(T? o)
		{
			return null;
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		[Token(Token = "0x6000E99")]
		[Address(RVA = "0xAF5770", Offset = "0xAF4B70", VA = "0x10AF5770")]
		private static T? Unbox(object o)
		{
			return null;
		}

		// Token: 0x0400061D RID: 1565
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400061D")]
		internal T value;

		// Token: 0x0400061E RID: 1566
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400061E")]
		internal bool has_value;
	}
}

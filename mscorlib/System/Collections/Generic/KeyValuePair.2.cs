using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Defines a key/value pair that can be set or retrieved.</summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x0200058C RID: 1420
	[Token(Token = "0x200058C")]
	[Serializable]
	public struct KeyValuePair<TKey, TValue>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.KeyValuePair`2" /> structure with the specified key and value.</summary>
		/// <param name="key">The object defined in each key/value pair.</param>
		/// <param name="value">The definition associated with <paramref name="key" />.</param>
		// Token: 0x060029E3 RID: 10723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029E3")]
		[Address(RVA = "0x2B0510", Offset = "0x2AF910", VA = "0x102B0510")]
		public KeyValuePair(TKey key, TValue value)
		{
		}

		/// <summary>Gets the key in the key/value pair.</summary>
		/// <returns>A <typeparamref name="TKey" /> that is the key of the <see cref="T:System.Collections.Generic.KeyValuePair`2" />.</returns>
		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000665")]
		public TKey Key
		{
			[Token(Token = "0x60029E4")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value in the key/value pair.</summary>
		/// <returns>A <typeparamref name="TValue" /> that is the value of the <see cref="T:System.Collections.Generic.KeyValuePair`2" />.</returns>
		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060029E5 RID: 10725 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000666")]
		public TValue Value
		{
			[Token(Token = "0x60029E5")]
			[Address(RVA = "0x4267C0", Offset = "0x425BC0", VA = "0x104267C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a string representation of the <see cref="T:System.Collections.Generic.KeyValuePair`2" />, using the string representations of the key and value.</summary>
		/// <returns>A string representation of the <see cref="T:System.Collections.Generic.KeyValuePair`2" />, which includes the string representations of the key and value.</returns>
		// Token: 0x060029E6 RID: 10726 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029E6")]
		[Address(RVA = "0xD2BA80", Offset = "0xD2AE80", VA = "0x10D2BA80", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040017F8 RID: 6136
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017F8")]
		private TKey key;

		// Token: 0x040017F9 RID: 6137
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017F9")]
		private TValue value;
	}
}

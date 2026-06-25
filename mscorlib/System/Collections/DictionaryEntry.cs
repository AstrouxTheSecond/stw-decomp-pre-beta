using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Defines a dictionary key/value pair that can be set or retrieved.</summary>
	// Token: 0x02000544 RID: 1348
	[Token(Token = "0x2000544")]
	[Serializable]
	public struct DictionaryEntry
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Collections.DictionaryEntry" /> type with the specified key and value.</summary>
		/// <param name="key">The object defined in each key/value pair.</param>
		/// <param name="value">The definition associated with <paramref name="key" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" /> and the .NET Framework version is 1.0 or 1.1.</exception>
		// Token: 0x0600274C RID: 10060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600274C")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public DictionaryEntry(object key, object value)
		{
		}

		/// <summary>Gets or sets the key in the key/value pair.</summary>
		/// <returns>The key in the key/value pair.</returns>
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005B8")]
		public object Key
		{
			[Token(Token = "0x600274D")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value in the key/value pair.</summary>
		/// <returns>The value in the key/value pair.</returns>
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005B9")]
		public object Value
		{
			[Token(Token = "0x600274E")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400173B RID: 5947
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400173B")]
		private object _key;

		// Token: 0x0400173C RID: 5948
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400173C")]
		private object _value;
	}
}

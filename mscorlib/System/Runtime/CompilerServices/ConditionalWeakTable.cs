using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Enables compilers to dynamically attach object fields to managed objects.</summary>
	/// <typeparam name="TKey">The reference type to which the field is attached.</typeparam>
	/// <typeparam name="TValue">The field's type. This must be a reference type.</typeparam>
	// Token: 0x0200050F RID: 1295
	[Token(Token = "0x200050F")]
	public sealed class ConditionalWeakTable<TKey, TValue> where TKey : class where TValue : class
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.ConditionalWeakTable`2" /> class.</summary>
		// Token: 0x060026C2 RID: 9922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C2")]
		[Address(RVA = "0xB40D10", Offset = "0xB40110", VA = "0x10B40D10")]
		public ConditionalWeakTable()
		{
		}

		/// <summary>Ensures that resources are freed and other cleanup operations are performed when the garbage collector reclaims the <see cref="T:System.Runtime.CompilerServices.ConditionalWeakTable`2" /> object.</summary>
		// Token: 0x060026C3 RID: 9923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C3")]
		[Address(RVA = "0xB40190", Offset = "0xB3F590", VA = "0x10B40190", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C4")]
		[Address(RVA = "0xB403F0", Offset = "0xB3F7F0", VA = "0x10B403F0")]
		private void RehashWithoutResize()
		{
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C5")]
		[Address(RVA = "0xB40390", Offset = "0xB3F790", VA = "0x10B40390")]
		private void RecomputeSize()
		{
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C6")]
		[Address(RVA = "0xB405D0", Offset = "0xB3F9D0", VA = "0x10B405D0")]
		private void Rehash()
		{
		}

		/// <summary>Adds a key to the table.</summary>
		/// <param name="key">The key to add. <paramref name="key" /> represents the object to which the property is attached.</param>
		/// <param name="value">The key's property value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="key" /> already exists.</exception>
		// Token: 0x060026C7 RID: 9927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C7")]
		[Address(RVA = "0xB3FF00", Offset = "0xB3F300", VA = "0x10B3FF00")]
		public void Add(TKey key, TValue value)
		{
		}

		/// <summary>Removes a key and its value from the table.</summary>
		/// <param name="key">The key to remove.</param>
		/// <returns>
		///   <see langword="true" /> if the key is found and removed; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x060026C8 RID: 9928 RVA: 0x00015300 File Offset: 0x00013500
		[Token(Token = "0x60026C8")]
		[Address(RVA = "0xB40860", Offset = "0xB3FC60", VA = "0x10B40860")]
		public bool Remove(TKey key)
		{
			return default(bool);
		}

		/// <summary>Gets the value of the specified key.</summary>
		/// <param name="key">The key that represents an object with an attached property.</param>
		/// <param name="value">When this method returns, contains the attached property value. If <paramref name="key" /> is not found, <paramref name="value" /> contains the default value.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="key" /> is found; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x060026C9 RID: 9929 RVA: 0x00015318 File Offset: 0x00013518
		[Token(Token = "0x60026C9")]
		[Address(RVA = "0xB40AB0", Offset = "0xB3FEB0", VA = "0x10B40AB0")]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		/// <summary>Atomically searches for a specified key in the table and returns the corresponding value. If the key does not exist in the table, the method invokes a callback method to create a value that is bound to the specified key.</summary>
		/// <param name="key">The key to search for. <paramref name="key" /> represents the object to which the property is attached.</param>
		/// <param name="createValueCallback">A delegate to a method that can create a value for the given <paramref name="key" />. It has a single parameter of type TKey, and returns a value of type TValue.</param>
		/// <returns>The value attached to <paramref name="key" />, if <paramref name="key" /> already exists in the table; otherwise, the new value returned by the <paramref name="createValueCallback" /> delegate.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> or <paramref name="createValueCallback" /> is <see langword="null" />.</exception>
		// Token: 0x060026CA RID: 9930 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026CA")]
		[Address(RVA = "0xB401D0", Offset = "0xB3F5D0", VA = "0x10B401D0")]
		public TValue GetValue(TKey key, ConditionalWeakTable<TKey, TValue>.CreateValueCallback createValueCallback)
		{
			return null;
		}

		// Token: 0x04001690 RID: 5776
		[Token(Token = "0x4001690")]
		private const int INITIAL_SIZE = 13;

		// Token: 0x04001691 RID: 5777
		[Token(Token = "0x4001691")]
		private const float LOAD_FACTOR = 0.7f;

		// Token: 0x04001692 RID: 5778
		[Token(Token = "0x4001692")]
		private const float COMPACT_FACTOR = 0.5f;

		// Token: 0x04001693 RID: 5779
		[Token(Token = "0x4001693")]
		private const float EXPAND_FACTOR = 1.1f;

		// Token: 0x04001694 RID: 5780
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001694")]
		private Ephemeron[] data;

		// Token: 0x04001695 RID: 5781
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001695")]
		private object _lock;

		// Token: 0x04001696 RID: 5782
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001696")]
		private int size;

		/// <summary>Represents a method that creates a non-default value to add as part of a key/value pair to a <see cref="T:System.Runtime.CompilerServices.ConditionalWeakTable`2" /> object.</summary>
		/// <param name="key">The key that belongs to the value to create.</param>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		/// <returns>An instance of a reference type that represents the value to attach to the specified key.</returns>
		// Token: 0x02000510 RID: 1296
		// (Invoke) Token: 0x060026CC RID: 9932
		[Token(Token = "0x2000510")]
		public delegate TValue CreateValueCallback(TKey key);
	}
}

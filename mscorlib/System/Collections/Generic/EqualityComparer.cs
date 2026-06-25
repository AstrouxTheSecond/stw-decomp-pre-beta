using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Provides a base class for implementations of the <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> generic interface.</summary>
	/// <typeparam name="T">The type of objects to compare.</typeparam>
	// Token: 0x020005A5 RID: 1445
	[Token(Token = "0x20005A5")]
	[Attribute(Name = "TypeDependencyAttribute", RVA = "0x34EE0", Offset = "0x342E0")]
	[Serializable]
	public abstract class EqualityComparer<T> : IEqualityComparer, IEqualityComparer<T>
	{
		/// <summary>Returns a default equality comparer for the type specified by the generic argument.</summary>
		/// <returns>The default instance of the <see cref="T:System.Collections.Generic.EqualityComparer`1" /> class for type <typeparamref name="T" />.</returns>
		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002A7D RID: 10877 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000687")]
		public static EqualityComparer<T> Default
		{
			[Token(Token = "0x6002A7D")]
			[Address(RVA = "0x7DD350", Offset = "0x7DC750", VA = "0x107DD350")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002A7E")]
		[Address(RVA = "0xEB9CA0", Offset = "0xEB90A0", VA = "0x10EB9CA0")]
		private static EqualityComparer<T> CreateComparer()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, determines whether two objects of type <typeparamref name="T" /> are equal.</summary>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the specified objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002A7F RID: 10879
		[Token(Token = "0x6002A7F")]
		[Address(Slot = "8")]
		public abstract bool Equals(T x, T y);

		/// <summary>When overridden in a derived class, serves as a hash function for the specified object for hashing algorithms and data structures, such as a hash table.</summary>
		/// <param name="obj">The object for which to get a hash code.</param>
		/// <returns>A hash code for the specified object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The type of <paramref name="obj" /> is a reference type and <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x06002A80 RID: 10880
		[Token(Token = "0x6002A80")]
		[Address(Slot = "9")]
		public abstract int GetHashCode(T obj);

		// Token: 0x06002A81 RID: 10881 RVA: 0x00016A70 File Offset: 0x00014C70
		[Token(Token = "0x6002A81")]
		[Address(RVA = "0xEBA390", Offset = "0xEB9790", VA = "0x10EBA390", Slot = "10")]
		internal virtual int IndexOf(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x00016A88 File Offset: 0x00014C88
		[Token(Token = "0x6002A82")]
		[Address(RVA = "0xEBA4F0", Offset = "0xEB98F0", VA = "0x10EBA4F0", Slot = "11")]
		internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Returns a hash code for the specified object.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> for which a hash code is to be returned.</param>
		/// <returns>A hash code for the specified object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The type of <paramref name="obj" /> is a reference type and <paramref name="obj" /> is <see langword="null" />.  
		///  -or-  
		///  <paramref name="obj" /> is of a type that cannot be cast to type <typeparamref name="T" />.</exception>
		// Token: 0x06002A83 RID: 10883 RVA: 0x00016AA0 File Offset: 0x00014CA0
		[Token(Token = "0x6002A83")]
		[Address(RVA = "0xEBA920", Offset = "0xEB9D20", VA = "0x10EBA920", Slot = "5")]
		int IEqualityComparer.GetHashCode(object obj)
		{
			return 0;
		}

		/// <summary>Determines whether the specified objects are equal.</summary>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the specified objects are equal; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="x" /> or <paramref name="y" /> is of a type that cannot be cast to type <typeparamref name="T" />.</exception>
		// Token: 0x06002A84 RID: 10884 RVA: 0x00016AB8 File Offset: 0x00014CB8
		[Token(Token = "0x6002A84")]
		[Address(RVA = "0xEBA650", Offset = "0xEB9A50", VA = "0x10EBA650", Slot = "4")]
		bool IEqualityComparer.Equals(object x, object y)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.EqualityComparer`1" /> class.</summary>
		// Token: 0x06002A85 RID: 10885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A85")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected EqualityComparer()
		{
		}

		// Token: 0x04001823 RID: 6179
		[Token(Token = "0x4001823")]
		private static EqualityComparer<T> defaultComparer;
	}
}

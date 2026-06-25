using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents a collection of <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElement" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200014B RID: 331
	[Token(Token = "0x200014B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public sealed class X509ChainElementCollection : ICollection, IEnumerable
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000721")]
		[Address(RVA = "0x94C8D0", Offset = "0x94BCD0", VA = "0x1094C8D0")]
		internal X509ChainElementCollection()
		{
		}

		/// <summary>Gets the number of elements in the collection.</summary>
		/// <returns>An integer representing the number of elements in the collection.</returns>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00004938 File Offset: 0x00002B38
		[Token(Token = "0x17000128")]
		public int Count
		{
			[Token(Token = "0x6000722")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to an <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" /> object.</summary>
		/// <returns>A pointer reference to the current object.</returns>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000129")]
		public object SyncRoot
		{
			[Token(Token = "0x6000723")]
			[Address(RVA = "0x7421E0", Offset = "0x7415E0", VA = "0x107421E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies an <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" /> object into an array, starting at the specified index.</summary>
		/// <param name="array">An array to copy the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" /> object to.</param>
		/// <param name="index">The index of <paramref name="array" /> at which to start copying.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="index" /> is less than zero, or greater than or equal to the length of the array.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> plus the current count is greater than the length of the array.</exception>
		// Token: 0x06000724 RID: 1828 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000724")]
		[Address(RVA = "0x7B3A40", Offset = "0x7B2E40", VA = "0x107B3A40", Slot = "4")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> object that can be used to navigate a collection of chain elements.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object.</returns>
		// Token: 0x06000725 RID: 1829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000725")]
		[Address(RVA = "0x94C840", Offset = "0x94BC40", VA = "0x1094C840", Slot = "7")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x040004A7 RID: 1191
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A7")]
		private ArrayList _list;
	}
}

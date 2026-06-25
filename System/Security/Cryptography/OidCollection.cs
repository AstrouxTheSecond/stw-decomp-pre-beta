using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents a collection of <see cref="T:System.Security.Cryptography.Oid" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000133 RID: 307
	[Token(Token = "0x2000133")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public sealed class OidCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.OidCollection" /> class.</summary>
		// Token: 0x0600069F RID: 1695 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600069F")]
		[Address(RVA = "0x548050", Offset = "0x547450", VA = "0x10548050")]
		public OidCollection()
		{
		}

		/// <summary>Adds an <see cref="T:System.Security.Cryptography.Oid" /> object to the <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <param name="oid">The <see cref="T:System.Security.Cryptography.Oid" /> object to add to the collection.</param>
		/// <returns>The index of the added <see cref="T:System.Security.Cryptography.Oid" /> object.</returns>
		// Token: 0x060006A0 RID: 1696 RVA: 0x00004758 File Offset: 0x00002958
		[Token(Token = "0x60006A0")]
		[Address(RVA = "0x547DD0", Offset = "0x5471D0", VA = "0x10547DD0")]
		public int Add(Oid oid)
		{
			return 0;
		}

		/// <summary>Gets an <see cref="T:System.Security.Cryptography.Oid" /> object from the <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <param name="index">The location of the <see cref="T:System.Security.Cryptography.Oid" /> object in the collection.</param>
		/// <returns>An <see cref="T:System.Security.Cryptography.Oid" /> object.</returns>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000100")]
		public Oid Item
		{
			[Token(Token = "0x60006A1")]
			[Address(RVA = "0x5480A0", Offset = "0x5474A0", VA = "0x105480A0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of <see cref="T:System.Security.Cryptography.Oid" /> objects in a collection.</summary>
		/// <returns>The number of <see cref="T:System.Security.Cryptography.Oid" /> objects in a collection.</returns>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00004770 File Offset: 0x00002970
		[Token(Token = "0x17000101")]
		public int Count
		{
			[Token(Token = "0x60006A2")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns an <see cref="T:System.Security.Cryptography.OidEnumerator" /> object that can be used to navigate the <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.OidEnumerator" /> object that can be used to navigate the collection.</returns>
		// Token: 0x060006A3 RID: 1699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A3")]
		[Address(RVA = "0x548000", Offset = "0x547400", VA = "0x10548000", Slot = "7")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Copies the <see cref="T:System.Security.Cryptography.OidCollection" /> object into an array.</summary>
		/// <param name="array">The array to copy the <see cref="T:System.Security.Cryptography.OidCollection" /> object to.</param>
		/// <param name="index">The location where the copy operation starts.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> cannot be a multidimensional array.  
		/// -or-  
		/// The length of <paramref name="array" /> is an invalid offset length.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of <paramref name="index" /> is out range.</exception>
		// Token: 0x060006A4 RID: 1700 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006A4")]
		[Address(RVA = "0x547E00", Offset = "0x547200", VA = "0x10547E00", Slot = "4")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Security.Cryptography.OidCollection" /> object.</returns>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000102")]
		public object SyncRoot
		{
			[Token(Token = "0x60006A5")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400043A RID: 1082
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400043A")]
		private ArrayList m_list;
	}
}

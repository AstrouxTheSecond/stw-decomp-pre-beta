using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines a collection that stores <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> objects.</summary>
	// Token: 0x02000147 RID: 327
	[Token(Token = "0x2000147")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class X509CertificateCollection : CollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> class.</summary>
		// Token: 0x06000704 RID: 1796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000704")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public X509CertificateCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> class from another <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> with which to initialize the new object.</param>
		// Token: 0x06000705 RID: 1797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000705")]
		[Address(RVA = "0x94BF10", Offset = "0x94B310", VA = "0x1094BF10")]
		public X509CertificateCollection(X509CertificateCollection value)
		{
		}

		/// <summary>Gets or sets the entry at the specified index of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		/// <param name="index">The zero-based index of the entry to locate in the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</param>
		/// <returns>The <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> at the specified index of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="index" /> parameter is outside the valid range of indexes for the collection.</exception>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000121")]
		public X509Certificate Item
		{
			[Token(Token = "0x6000706")]
			[Address(RVA = "0x94C070", Offset = "0x94B470", VA = "0x1094C070")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> with the specified value to the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> to add to the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</param>
		/// <returns>The index into the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> at which the new <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> was inserted.</returns>
		// Token: 0x06000707 RID: 1799 RVA: 0x000048C0 File Offset: 0x00002AC0
		[Token(Token = "0x6000707")]
		[Address(RVA = "0x94BDF0", Offset = "0x94B1F0", VA = "0x1094BDF0")]
		public int Add(X509Certificate value)
		{
			return 0;
		}

		/// <summary>Copies the elements of the specified <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> to the end of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> containing the objects to add to the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000708 RID: 1800 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000708")]
		[Address(RVA = "0x94BCA0", Offset = "0x94B0A0", VA = "0x1094BCA0")]
		public void AddRange(X509CertificateCollection value)
		{
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		/// <returns>An enumerator of the subelements of <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> you can use to iterate through the collection.</returns>
		// Token: 0x06000709 RID: 1801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000709")]
		[Address(RVA = "0x94BE80", Offset = "0x94B280", VA = "0x1094BE80")]
		public new X509CertificateCollection.X509CertificateEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Builds a hash value based on all values contained in the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		/// <returns>A hash value based on all values contained in the current <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</returns>
		// Token: 0x0600070A RID: 1802 RVA: 0x000048D8 File Offset: 0x00002AD8
		[Token(Token = "0x600070A")]
		[Address(RVA = "0x933CB0", Offset = "0x9330B0", VA = "0x10933CB0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Enumerates the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> objects in an <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
		// Token: 0x02000148 RID: 328
		[Token(Token = "0x2000148")]
		public class X509CertificateEnumerator : IEnumerator
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection.X509CertificateEnumerator" /> class for the specified <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
			/// <param name="mappings">The <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> to enumerate.</param>
			// Token: 0x0600070B RID: 1803 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070B")]
			[Address(RVA = "0x94C240", Offset = "0x94B640", VA = "0x1094C240")]
			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
			}

			/// <summary>Gets the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> in the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</summary>
			/// <returns>The current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> in the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" />.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000122 RID: 290
			// (get) Token: 0x0600070C RID: 1804 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000122")]
			public X509Certificate Current
			{
				[Token(Token = "0x600070C")]
				[Address(RVA = "0x94C2A0", Offset = "0x94B6A0", VA = "0x1094C2A0")]
				get
				{
					return null;
				}
			}

			/// <summary>For a description of this member, see <see cref="P:System.Collections.IEnumerator.Current" />.</summary>
			/// <returns>The current X.509 certificate object in the <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> object.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000123 RID: 291
			// (get) Token: 0x0600070D RID: 1805 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000123")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600070D")]
				[Address(RVA = "0x94C1F0", Offset = "0x94B5F0", VA = "0x1094C1F0", Slot = "5")]
				get
				{
					return null;
				}
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerator.MoveNext" />.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was instantiated.</exception>
			// Token: 0x0600070E RID: 1806 RVA: 0x000048F0 File Offset: 0x00002AF0
			[Token(Token = "0x600070E")]
			[Address(RVA = "0x94C150", Offset = "0x94B550", VA = "0x1094C150", Slot = "4")]
			bool IEnumerator.MoveNext()
			{
				return default(bool);
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerator.Reset" />.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was instantiated.</exception>
			// Token: 0x0600070F RID: 1807 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070F")]
			[Address(RVA = "0x94C1A0", Offset = "0x94B5A0", VA = "0x1094C1A0", Slot = "6")]
			void IEnumerator.Reset()
			{
			}

			/// <summary>Advances the enumerator to the next element of the collection.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was instantiated.</exception>
			// Token: 0x06000710 RID: 1808 RVA: 0x00004908 File Offset: 0x00002B08
			[Token(Token = "0x6000710")]
			[Address(RVA = "0x94C100", Offset = "0x94B500", VA = "0x1094C100")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x040004A4 RID: 1188
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40004A4")]
			private IEnumerator enumerator;
		}
	}
}

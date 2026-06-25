using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Supports a simple iteration over an <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />. This class cannot be inherited.</summary>
	// Token: 0x0200014C RID: 332
	[Token(Token = "0x200014C")]
	public sealed class X509ChainElementEnumerator : IEnumerator
	{
		// Token: 0x06000726 RID: 1830 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000726")]
		[Address(RVA = "0x94CA10", Offset = "0x94BE10", VA = "0x1094CA10")]
		internal X509ChainElementEnumerator(IEnumerable enumerable)
		{
		}

		/// <summary>Gets the current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <returns>The current element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012A")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000727")]
			[Address(RVA = "0x94C9C0", Offset = "0x94BDC0", VA = "0x1094C9C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Advances the enumerator to the next element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06000728 RID: 1832 RVA: 0x00004950 File Offset: 0x00002B50
		[Token(Token = "0x6000728")]
		[Address(RVA = "0x94C920", Offset = "0x94BD20", VA = "0x1094C920", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainElementCollection" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06000729 RID: 1833 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000729")]
		[Address(RVA = "0x94C970", Offset = "0x94BD70", VA = "0x1094C970", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x040004A8 RID: 1192
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A8")]
		private IEnumerator enumerator;
	}
}

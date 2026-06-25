using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Provides the ability to navigate through an <see cref="T:System.Security.Cryptography.OidCollection" /> object. This class cannot be inherited.</summary>
	// Token: 0x02000134 RID: 308
	[Token(Token = "0x2000134")]
	public sealed class OidEnumerator : IEnumerator
	{
		// Token: 0x060006A6 RID: 1702 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006A6")]
		[Address(RVA = "0x548190", Offset = "0x547590", VA = "0x10548190")]
		internal OidEnumerator(OidCollection oids)
		{
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.Oid" /> object.</returns>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000103")]
		object IEnumerator.Current
		{
			[Token(Token = "0x60006A7")]
			[Address(RVA = "0x548160", Offset = "0x547560", VA = "0x10548160", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Advances to the next <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>
		///   <see langword="true" />, if the enumerator was successfully advanced to the next element; <see langword="false" />, if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x060006A8 RID: 1704 RVA: 0x00004788 File Offset: 0x00002988
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x548100", Offset = "0x547500", VA = "0x10548100", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		/// <summary>Sets an enumerator to its initial position.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x060006A9 RID: 1705 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x0400043B RID: 1083
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400043B")]
		private OidCollection m_oids;

		// Token: 0x0400043C RID: 1084
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400043C")]
		private int m_current;
	}
}

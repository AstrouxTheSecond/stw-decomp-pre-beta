using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides a collection container for instances of the <see cref="T:System.Net.Cookie" /> class.</summary>
	// Token: 0x020001A0 RID: 416
	[Token(Token = "0x20001A0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class CookieCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.CookieCollection" /> class.</summary>
		// Token: 0x060008EF RID: 2287 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008EF")]
		[Address(RVA = "0x5FFEE0", Offset = "0x5FF2E0", VA = "0x105FFEE0")]
		public CookieCollection()
		{
		}

		/// <summary>Gets the <see cref="T:System.Net.Cookie" /> with a specific index from a <see cref="T:System.Net.CookieCollection" />.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Net.Cookie" /> to be found.</param>
		/// <returns>A <see cref="T:System.Net.Cookie" /> with a specific index from a <see cref="T:System.Net.CookieCollection" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0 or <paramref name="index" /> is greater than or equal to <see cref="P:System.Net.CookieCollection.Count" />.</exception>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000194")]
		public Cookie Item
		{
			[Token(Token = "0x60008F0")]
			[Address(RVA = "0x5FFFA0", Offset = "0x5FF3A0", VA = "0x105FFFA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds a <see cref="T:System.Net.Cookie" /> to a <see cref="T:System.Net.CookieCollection" />.</summary>
		/// <param name="cookie">The <see cref="T:System.Net.Cookie" /> to be added to a <see cref="T:System.Net.CookieCollection" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="cookie" /> is <see langword="null" />.</exception>
		// Token: 0x060008F1 RID: 2289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F1")]
		[Address(RVA = "0x5FF760", Offset = "0x5FEB60", VA = "0x105FF760")]
		public void Add(Cookie cookie)
		{
		}

		/// <summary>Adds the contents of a <see cref="T:System.Net.CookieCollection" /> to the current instance.</summary>
		/// <param name="cookies">The <see cref="T:System.Net.CookieCollection" /> to be added.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="cookies" /> is <see langword="null" />.</exception>
		// Token: 0x060008F2 RID: 2290 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F2")]
		[Address(RVA = "0x5FF500", Offset = "0x5FE900", VA = "0x105FF500")]
		public void Add(CookieCollection cookies)
		{
		}

		/// <summary>Gets the number of cookies contained in a <see cref="T:System.Net.CookieCollection" />.</summary>
		/// <returns>The number of cookies contained in a <see cref="T:System.Net.CookieCollection" />.</returns>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00005268 File Offset: 0x00003468
		[Token(Token = "0x17000195")]
		public int Count
		{
			[Token(Token = "0x60008F3")]
			[Address(RVA = "0x5FFF70", Offset = "0x5FF370", VA = "0x105FFF70", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object to synchronize access to the <see cref="T:System.Net.CookieCollection" />.</summary>
		/// <returns>An object to synchronize access to the <see cref="T:System.Net.CookieCollection" />.</returns>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000196")]
		public object SyncRoot
		{
			[Token(Token = "0x60008F4")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the elements of a <see cref="T:System.Net.CookieCollection" /> to an instance of the <see cref="T:System.Array" /> class, starting at a particular index.</summary>
		/// <param name="array">The target <see cref="T:System.Array" /> to which the <see cref="T:System.Net.CookieCollection" /> will be copied.</param>
		/// <param name="index">The zero-based index in the target <see cref="T:System.Array" /> where copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in this <see cref="T:System.Net.CookieCollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The elements in this <see cref="T:System.Net.CookieCollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060008F5 RID: 2293 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F5")]
		[Address(RVA = "0x5FF820", Offset = "0x5FEC20", VA = "0x105FF820", Slot = "4")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00005280 File Offset: 0x00003480
		[Token(Token = "0x60008F6")]
		[Address(RVA = "0x5FFDF0", Offset = "0x5FF1F0", VA = "0x105FFDF0")]
		internal DateTime TimeStamp(CookieCollection.Stamp how)
		{
			return default(DateTime);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00005298 File Offset: 0x00003498
		[Token(Token = "0x17000197")]
		internal bool IsOtherVersionSeen
		{
			[Token(Token = "0x60008F7")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x000052B0 File Offset: 0x000034B0
		[Token(Token = "0x60008F8")]
		[Address(RVA = "0x5FFB00", Offset = "0x5FEF00", VA = "0x105FFB00")]
		internal int InternalAdd(Cookie cookie, bool isStrict)
		{
			return 0;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000052C8 File Offset: 0x000034C8
		[Token(Token = "0x60008F9")]
		[Address(RVA = "0x5FF8D0", Offset = "0x5FECD0", VA = "0x105FF8D0")]
		internal int IndexOf(Cookie cookie)
		{
			return 0;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008FA")]
		[Address(RVA = "0x5FFDC0", Offset = "0x5FF1C0", VA = "0x105FFDC0")]
		internal void RemoveAt(int idx)
		{
		}

		/// <summary>Gets an enumerator that can iterate through a <see cref="T:System.Net.CookieCollection" />.</summary>
		/// <returns>An instance of an implementation of an <see cref="T:System.Collections.IEnumerator" /> interface that can iterate through a <see cref="T:System.Net.CookieCollection" />.</returns>
		// Token: 0x060008FB RID: 2299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008FB")]
		[Address(RVA = "0x5FF850", Offset = "0x5FEC50", VA = "0x105FF850", Slot = "7")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x04000648 RID: 1608
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000648")]
		internal int m_version;

		// Token: 0x04000649 RID: 1609
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000649")]
		private ArrayList m_list;

		// Token: 0x0400064A RID: 1610
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400064A")]
		private DateTime m_TimeStamp;

		// Token: 0x0400064B RID: 1611
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400064B")]
		private bool m_has_other_versions;

		// Token: 0x0400064C RID: 1612
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x400064C")]
		[OptionalField]
		private bool m_IsReadOnly;

		// Token: 0x020001A1 RID: 417
		[Token(Token = "0x20001A1")]
		internal enum Stamp
		{
			// Token: 0x0400064E RID: 1614
			[Token(Token = "0x400064E")]
			Check,
			// Token: 0x0400064F RID: 1615
			[Token(Token = "0x400064F")]
			Set,
			// Token: 0x04000650 RID: 1616
			[Token(Token = "0x4000650")]
			SetToUnused,
			// Token: 0x04000651 RID: 1617
			[Token(Token = "0x4000651")]
			SetToMaxUsed
		}

		// Token: 0x020001A2 RID: 418
		[Token(Token = "0x20001A2")]
		private class CookieCollectionEnumerator : IEnumerator
		{
			// Token: 0x060008FC RID: 2300 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008FC")]
			[Address(RVA = "0x5FF4A0", Offset = "0x5FE8A0", VA = "0x105FF4A0")]
			internal CookieCollectionEnumerator(CookieCollection cookies)
			{
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x060008FD RID: 2301 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000198")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60008FD")]
				[Address(RVA = "0x5FF3E0", Offset = "0x5FE7E0", VA = "0x105FF3E0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x060008FE RID: 2302 RVA: 0x000052E0 File Offset: 0x000034E0
			[Token(Token = "0x60008FE")]
			[Address(RVA = "0x5FF340", Offset = "0x5FE740", VA = "0x105FF340", Slot = "4")]
			bool IEnumerator.MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060008FF RID: 2303 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008FF")]
			[Address(RVA = "0x5FF3D0", Offset = "0x5FE7D0", VA = "0x105FF3D0", Slot = "6")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x04000652 RID: 1618
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000652")]
			private CookieCollection m_cookies;

			// Token: 0x04000653 RID: 1619
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000653")]
			private int m_count;

			// Token: 0x04000654 RID: 1620
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000654")]
			private int m_index;

			// Token: 0x04000655 RID: 1621
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000655")]
			private int m_version;
		}
	}
}

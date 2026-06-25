using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Defines text properties and behaviors, such as casing, that are specific to a writing system.</summary>
	// Token: 0x020002D3 RID: 723
	[Token(Token = "0x20002D3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class TextInfo : ICloneable, IDeserializationCallback
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700035A")]
		internal static TextInfo Invariant
		{
			[Token(Token = "0x60019DB")]
			[Address(RVA = "0x866870", Offset = "0x865C70", VA = "0x10866870")]
			get
			{
				return null;
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019DC")]
		[Address(RVA = "0x866800", Offset = "0x865C00", VA = "0x10866800")]
		internal TextInfo(CultureData cultureData)
		{
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019DD")]
		[Address(RVA = "0x865840", Offset = "0x864C40", VA = "0x10865840")]
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019DE")]
		[Address(RVA = "0x865750", Offset = "0x864B50", VA = "0x10865750")]
		private void OnDeserialized()
		{
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019DF")]
		[Address(RVA = "0x865820", Offset = "0x864C20", VA = "0x10865820")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019E0")]
		[Address(RVA = "0x865860", Offset = "0x864C60", VA = "0x10865860")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x00011550 File Offset: 0x0000F750
		[Token(Token = "0x60019E1")]
		[Address(RVA = "0x865320", Offset = "0x864720", VA = "0x10865320")]
		internal static int GetHashCodeOrdinalIgnoreCase(string s)
		{
			return 0;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x00011568 File Offset: 0x0000F768
		[Token(Token = "0x60019E2")]
		[Address(RVA = "0x865270", Offset = "0x864670", VA = "0x10865270")]
		internal static int GetHashCodeOrdinalIgnoreCase(string s, bool forceRandomizedHashing, long additionalEntropy)
		{
			return 0;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00011580 File Offset: 0x0000F780
		[Token(Token = "0x60019E3")]
		[Address(RVA = "0x864FF0", Offset = "0x8643F0", VA = "0x10864FF0")]
		internal static int CompareOrdinalIgnoreCase(string str1, string str2)
		{
			return 0;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x00011598 File Offset: 0x0000F798
		[Token(Token = "0x60019E4")]
		[Address(RVA = "0x864FE0", Offset = "0x8643E0", VA = "0x10864FE0")]
		internal static int CompareOrdinalIgnoreCaseEx(string strA, int indexA, string strB, int indexB, int lengthA, int lengthB)
		{
			return 0;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000115B0 File Offset: 0x0000F7B0
		[Token(Token = "0x60019E5")]
		[Address(RVA = "0x8654D0", Offset = "0x8648D0", VA = "0x108654D0")]
		internal static int IndexOfStringOrdinalIgnoreCase(string source, string value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000115C8 File Offset: 0x0000F7C8
		[Token(Token = "0x60019E6")]
		[Address(RVA = "0x8656E0", Offset = "0x864AE0", VA = "0x108656E0")]
		internal static int LastIndexOfStringOrdinalIgnoreCase(string source, string value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Gets the name of the culture associated with the current <see cref="T:System.Globalization.TextInfo" /> object.</summary>
		/// <returns>The name of a culture.</returns>
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700035B")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public string CultureName
		{
			[Token(Token = "0x60019E7")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Globalization.TextInfo" /> object.</summary>
		/// <returns>A new instance of <see cref="T:System.Object" /> that is the memberwise clone of the current <see cref="T:System.Globalization.TextInfo" /> object.</returns>
		// Token: 0x060019E8 RID: 6632 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019E8")]
		[Address(RVA = "0x864F70", Offset = "0x864370", VA = "0x10864F70", Slot = "6")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual object Clone()
		{
			return null;
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019E9")]
		[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
		internal void SetReadOnlyState(bool readOnly)
		{
		}

		/// <summary>Converts the specified character to lowercase.</summary>
		/// <param name="c">The character to convert to lowercase.</param>
		/// <returns>The specified character converted to lowercase.</returns>
		// Token: 0x060019EA RID: 6634 RVA: 0x000115E0 File Offset: 0x0000F7E0
		[Token(Token = "0x60019EA")]
		[Address(RVA = "0x865EC0", Offset = "0x8652C0", VA = "0x10865EC0", Slot = "7")]
		public virtual char ToLower(char c)
		{
			return '\0';
		}

		/// <summary>Converts the specified string to lowercase.</summary>
		/// <param name="str">The string to convert to lowercase.</param>
		/// <returns>The specified string converted to lowercase.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="str" /> is null.</exception>
		// Token: 0x060019EB RID: 6635 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019EB")]
		[Address(RVA = "0x865F10", Offset = "0x865310", VA = "0x10865F10", Slot = "8")]
		public virtual string ToLower(string str)
		{
			return null;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000115F8 File Offset: 0x0000F7F8
		[Token(Token = "0x60019EC")]
		[Address(RVA = "0x8658E0", Offset = "0x864CE0", VA = "0x108658E0")]
		private static char ToLowerAsciiInvariant(char c)
		{
			return '\0';
		}

		/// <summary>Converts the specified character to uppercase.</summary>
		/// <param name="c">The character to convert to uppercase.</param>
		/// <returns>The specified character converted to uppercase.</returns>
		// Token: 0x060019ED RID: 6637 RVA: 0x00011610 File Offset: 0x0000F810
		[Token(Token = "0x60019ED")]
		[Address(RVA = "0x8667A0", Offset = "0x865BA0", VA = "0x108667A0", Slot = "9")]
		public virtual char ToUpper(char c)
		{
			return '\0';
		}

		/// <summary>Converts the specified string to uppercase.</summary>
		/// <param name="str">The string to convert to uppercase.</param>
		/// <returns>The specified string converted to uppercase.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="str" /> is null.</exception>
		// Token: 0x060019EE RID: 6638 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019EE")]
		[Address(RVA = "0x866690", Offset = "0x865A90", VA = "0x10866690", Slot = "10")]
		public virtual string ToUpper(string str)
		{
			return null;
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00011628 File Offset: 0x0000F828
		[Token(Token = "0x60019EF")]
		[Address(RVA = "0x866070", Offset = "0x865470", VA = "0x10866070")]
		private static char ToUpperAsciiInvariant(char c)
		{
			return '\0';
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00011640 File Offset: 0x0000F840
		[Token(Token = "0x60019F0")]
		[Address(RVA = "0x8656C0", Offset = "0x864AC0", VA = "0x108656C0")]
		private static bool IsAscii(char c)
		{
			return default(bool);
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x00011658 File Offset: 0x0000F858
		[Token(Token = "0x1700035C")]
		private bool IsAsciiCasingSameAsInvariant
		{
			[Token(Token = "0x60019F1")]
			[Address(RVA = "0x866900", Offset = "0x865D00", VA = "0x10866900")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Determines whether the specified object represents the same writing system as the current <see cref="T:System.Globalization.TextInfo" /> object.</summary>
		/// <param name="obj">The object to compare with the current <see cref="T:System.Globalization.TextInfo" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> represents the same writing system as the current <see cref="T:System.Globalization.TextInfo" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060019F2 RID: 6642 RVA: 0x00011670 File Offset: 0x0000F870
		[Token(Token = "0x60019F2")]
		[Address(RVA = "0x865020", Offset = "0x864420", VA = "0x10865020", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for the current <see cref="T:System.Globalization.TextInfo" />, suitable for hashing algorithms and data structures, such as a hash table.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Globalization.TextInfo" />.</returns>
		// Token: 0x060019F3 RID: 6643 RVA: 0x00011688 File Offset: 0x0000F888
		[Token(Token = "0x60019F3")]
		[Address(RVA = "0x3941C0", Offset = "0x3935C0", VA = "0x103941C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Globalization.TextInfo" />.</summary>
		/// <returns>A string that represents the current <see cref="T:System.Globalization.TextInfo" />.</returns>
		// Token: 0x060019F4 RID: 6644 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019F4")]
		[Address(RVA = "0x866020", Offset = "0x865420", VA = "0x10866020", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Raises the deserialization event when deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		// Token: 0x060019F5 RID: 6645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F5")]
		[Address(RVA = "0x865820", Offset = "0x864C20", VA = "0x10865820", Slot = "5")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x000116A0 File Offset: 0x0000F8A0
		[Token(Token = "0x60019F6")]
		[Address(RVA = "0x865250", Offset = "0x864650", VA = "0x10865250")]
		internal int GetCaseInsensitiveHashCode(string str)
		{
			return 0;
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x000116B8 File Offset: 0x0000F8B8
		[Token(Token = "0x60019F7")]
		[Address(RVA = "0x8650A0", Offset = "0x8644A0", VA = "0x108650A0")]
		internal int GetCaseInsensitiveHashCode(string str, bool forceRandomizedHashing, long additionalEntropy)
		{
			return 0;
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x000116D0 File Offset: 0x0000F8D0
		[Token(Token = "0x60019F8")]
		[Address(RVA = "0x8653D0", Offset = "0x8647D0", VA = "0x108653D0")]
		private int GetInvariantCaseInsensitiveHashCode(string str)
		{
			return 0;
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019F9")]
		[Address(RVA = "0x8665C0", Offset = "0x8659C0", VA = "0x108665C0")]
		private string ToUpperInternal(string str)
		{
			return null;
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019FA")]
		[Address(RVA = "0x865900", Offset = "0x864D00", VA = "0x10865900")]
		private string ToLowerInternal(string str)
		{
			return null;
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x000116E8 File Offset: 0x0000F8E8
		[Token(Token = "0x60019FB")]
		[Address(RVA = "0x866090", Offset = "0x865490", VA = "0x10866090")]
		private char ToUpperInternal(char c)
		{
			return '\0';
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00011700 File Offset: 0x0000F900
		[Token(Token = "0x60019FC")]
		[Address(RVA = "0x8659D0", Offset = "0x864DD0", VA = "0x108659D0")]
		private char ToLowerInternal(char c)
		{
			return '\0';
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00011718 File Offset: 0x0000F918
		[Token(Token = "0x60019FD")]
		[Address(RVA = "0x865540", Offset = "0x864940", VA = "0x10865540")]
		private static int InternalCompareStringOrdinalIgnoreCase(string strA, int indexA, string strB, int indexB, int lenA, int lenB)
		{
			return 0;
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019FE")]
		[Address(RVA = "0x866840", Offset = "0x865C40", VA = "0x10866840")]
		internal TextInfo()
		{
		}

		// Token: 0x04000E47 RID: 3655
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E47")]
		[OptionalField]
		private string m_listSeparator;

		// Token: 0x04000E48 RID: 3656
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000E48")]
		[OptionalField]
		private bool m_isReadOnly;

		// Token: 0x04000E49 RID: 3657
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E49")]
		[OptionalField]
		private string m_cultureName;

		// Token: 0x04000E4A RID: 3658
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E4A")]
		[NonSerialized]
		private CultureData m_cultureData;

		// Token: 0x04000E4B RID: 3659
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E4B")]
		[NonSerialized]
		private string m_textInfoName;

		// Token: 0x04000E4C RID: 3660
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000E4C")]
		[NonSerialized]
		private bool? m_IsAsciiCasingSameAsInvariant;

		// Token: 0x04000E4D RID: 3661
		[Token(Token = "0x4000E4D")]
		internal static TextInfo s_Invariant;

		// Token: 0x04000E4E RID: 3662
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000E4E")]
		[OptionalField]
		private string customCultureName;

		// Token: 0x04000E4F RID: 3663
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000E4F")]
		[OptionalField]
		internal int m_nDataItem;

		// Token: 0x04000E50 RID: 3664
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000E50")]
		[OptionalField]
		internal bool m_useUserOverride;

		// Token: 0x04000E51 RID: 3665
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000E51")]
		[OptionalField]
		internal int m_win32LangID;

		// Token: 0x04000E52 RID: 3666
		[Token(Token = "0x4000E52")]
		private const int wordSeparatorMask = 536672256;
	}
}

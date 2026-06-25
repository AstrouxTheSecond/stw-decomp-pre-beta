using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents the result of mapping a string to its sort key.</summary>
	// Token: 0x020002E4 RID: 740
	[Token(Token = "0x20002E4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	[StructLayout(0)]
	public class SortKey
	{
		/// <summary>Compares two sort keys.</summary>
		/// <param name="sortkey1">The first sort key to compare.</param>
		/// <param name="sortkey2">The second sort key to compare.</param>
		/// <returns>A signed integer that indicates the relationship between <paramref name="sortkey1" /> and <paramref name="sortkey2" />.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///  <paramref name="sortkey1" /> is less than <paramref name="sortkey2" />.  
		///
		///   Zero  
		///
		///  <paramref name="sortkey1" /> is equal to <paramref name="sortkey2" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="sortkey1" /> is greater than <paramref name="sortkey2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sortkey1" /> or <paramref name="sortkey2" /> is <see langword="null" />.</exception>
		// Token: 0x06001A64 RID: 6756 RVA: 0x00011D48 File Offset: 0x0000FF48
		[Token(Token = "0x6001A64")]
		[Address(RVA = "0x864100", Offset = "0x863500", VA = "0x10864100")]
		public static int Compare(SortKey sortkey1, SortKey sortkey2)
		{
			return 0;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A65")]
		[Address(RVA = "0x8646A0", Offset = "0x863AA0", VA = "0x108646A0")]
		internal SortKey(int lcid, string source, CompareOptions opt)
		{
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A66")]
		[Address(RVA = "0x864700", Offset = "0x863B00", VA = "0x10864700")]
		internal SortKey(int lcid, string source, byte[] buffer, CompareOptions opt, int lv1Length, int lv2Length, int lv3Length, int kanaSmallLength, int markTypeLength, int katakanaLength, int kanaWidthLength, int identLength)
		{
		}

		/// <summary>Gets the original string used to create the current <see cref="T:System.Globalization.SortKey" /> object.</summary>
		/// <returns>The original string used to create the current <see cref="T:System.Globalization.SortKey" /> object.</returns>
		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000375")]
		public virtual string OriginalString
		{
			[Token(Token = "0x6001A67")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the byte array representing the current <see cref="T:System.Globalization.SortKey" /> object.</summary>
		/// <returns>A byte array representing the current <see cref="T:System.Globalization.SortKey" /> object.</returns>
		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000376")]
		public virtual byte[] KeyData
		{
			[Token(Token = "0x6001A68")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether the specified object is equal to the current <see cref="T:System.Globalization.SortKey" /> object.</summary>
		/// <param name="value">The object to compare with the current <see cref="T:System.Globalization.SortKey" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter is equal to the current <see cref="T:System.Globalization.SortKey" /> object; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06001A69 RID: 6761 RVA: 0x00011D60 File Offset: 0x0000FF60
		[Token(Token = "0x6001A69")]
		[Address(RVA = "0x864280", Offset = "0x863680", VA = "0x10864280", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for the current <see cref="T:System.Globalization.SortKey" /> object that is suitable for hashing algorithms and data structures such as a hash table.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Globalization.SortKey" /> object.</returns>
		// Token: 0x06001A6A RID: 6762 RVA: 0x00011D78 File Offset: 0x0000FF78
		[Token(Token = "0x6001A6A")]
		[Address(RVA = "0x864400", Offset = "0x863800", VA = "0x10864400", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Globalization.SortKey" /> object.</summary>
		/// <returns>A string that represents the current <see cref="T:System.Globalization.SortKey" /> object.</returns>
		// Token: 0x06001A6B RID: 6763 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A6B")]
		[Address(RVA = "0x864460", Offset = "0x863860", VA = "0x10864460", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A6C")]
		[Address(RVA = "0x8646D0", Offset = "0x863AD0", VA = "0x108646D0")]
		internal SortKey()
		{
		}

		// Token: 0x04000EB4 RID: 3764
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000EB4")]
		private readonly string source;

		// Token: 0x04000EB5 RID: 3765
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000EB5")]
		private readonly byte[] key;

		// Token: 0x04000EB6 RID: 3766
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000EB6")]
		private readonly CompareOptions options;

		// Token: 0x04000EB7 RID: 3767
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000EB7")]
		private readonly int lcid;
	}
}

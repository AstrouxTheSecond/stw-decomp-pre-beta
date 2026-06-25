using System;
using System.Globalization;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Compares two objects for equivalence, where string comparisons are case-sensitive.</summary>
	// Token: 0x02000550 RID: 1360
	[Token(Token = "0x2000550")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class Comparer : IComparer, ISerializable
	{
		// Token: 0x060027E3 RID: 10211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E3")]
		[Address(RVA = "0x99BC50", Offset = "0x99B050", VA = "0x1099BC50")]
		private Comparer()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Comparer" /> class using the specified <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> to use for the new <see cref="T:System.Collections.Comparer" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x060027E4 RID: 10212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E4")]
		[Address(RVA = "0x99BAB0", Offset = "0x99AEB0", VA = "0x1099BAB0")]
		public Comparer(CultureInfo culture)
		{
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E5")]
		[Address(RVA = "0x99BB30", Offset = "0x99AF30", VA = "0x1099BB30")]
		private Comparer(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Performs a case-sensitive comparison of two objects of the same type and returns a value indicating whether one is less than, equal to, or greater than the other.</summary>
		/// <param name="a">The first object to compare.</param>
		/// <param name="b">The second object to compare.</param>
		/// <returns>A signed integer that indicates the relative values of <paramref name="a" /> and <paramref name="b" />, as shown in the following table.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="a" /> is less than <paramref name="b" />.  
		///
		///   Zero  
		///
		///  <paramref name="a" /> equals <paramref name="b" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="a" /> is greater than <paramref name="b" />.</returns>
		/// <exception cref="T:System.ArgumentException">Neither <paramref name="a" /> nor <paramref name="b" /> implements the <see cref="T:System.IComparable" /> interface.  
		///  -or-  
		///  <paramref name="a" /> and <paramref name="b" /> are of different types and neither one can handle comparisons with the other.</exception>
		// Token: 0x060027E6 RID: 10214 RVA: 0x00015A20 File Offset: 0x00013C20
		[Token(Token = "0x60027E6")]
		[Address(RVA = "0x99B7C0", Offset = "0x99ABC0", VA = "0x1099B7C0", Slot = "4")]
		public int Compare(object a, object b)
		{
			return 0;
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data required for serialization.</summary>
		/// <param name="info">The object to populate with data.</param>
		/// <param name="context">The context information about the source or destination of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060027E7 RID: 10215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E7")]
		[Address(RVA = "0x99B8F0", Offset = "0x99ACF0", VA = "0x1099B8F0", Slot = "5")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60027E8")]
		[Address(RVA = "0x99B970", Offset = "0x99AD70", VA = "0x1099B970")]
		static Comparer()
		{
		}

		// Token: 0x04001756 RID: 5974
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001756")]
		private CompareInfo m_compareInfo;

		/// <summary>Represents an instance of <see cref="T:System.Collections.Comparer" /> that is associated with the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread. This field is read-only.</summary>
		// Token: 0x04001757 RID: 5975
		[Token(Token = "0x4001757")]
		public static readonly Comparer Default;

		/// <summary>Represents an instance of <see cref="T:System.Collections.Comparer" /> that is associated with <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />. This field is read-only.</summary>
		// Token: 0x04001758 RID: 5976
		[Token(Token = "0x4001758")]
		public static readonly Comparer DefaultInvariant;
	}
}

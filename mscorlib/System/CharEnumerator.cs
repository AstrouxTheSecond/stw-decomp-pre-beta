using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Supports iterating over a <see cref="T:System.String" /> object and reading its individual characters. This class cannot be inherited.</summary>
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class CharEnumerator : IEnumerator, ICloneable, IEnumerator<char>, IDisposable
	{
		// Token: 0x0600058E RID: 1422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058E")]
		[Address(RVA = "0x548190", Offset = "0x547590", VA = "0x10548190")]
		internal CharEnumerator(string str)
		{
		}

		/// <summary>Creates a copy of the current <see cref="T:System.CharEnumerator" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that is a copy of the current <see cref="T:System.CharEnumerator" /> object.</returns>
		// Token: 0x0600058F RID: 1423 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "7")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Increments the internal index of the current <see cref="T:System.CharEnumerator" /> object to the next character of the enumerated string.</summary>
		/// <returns>
		///   <see langword="true" /> if the index is successfully incremented and within the enumerated string; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000590 RID: 1424 RVA: 0x00004C20 File Offset: 0x00002E20
		[Token(Token = "0x6000590")]
		[Address(RVA = "0x998350", Offset = "0x997750", VA = "0x10998350", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.CharEnumerator" /> class.</summary>
		// Token: 0x06000591 RID: 1425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x998330", Offset = "0x997730", VA = "0x10998330", Slot = "9")]
		public void Dispose()
		{
		}

		/// <summary>Gets the currently referenced character in the string enumerated by this <see cref="T:System.CharEnumerator" /> object. For a description of this member, see <see cref="P:System.Collections.IEnumerator.Current" />.</summary>
		/// <returns>The boxed Unicode character currently referenced by this <see cref="T:System.CharEnumerator" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">Enumeration has not started.  
		///  -or-  
		///  Enumeration has ended.</exception>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000091")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000592")]
			[Address(RVA = "0x9983C0", Offset = "0x9977C0", VA = "0x109983C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the currently referenced character in the string enumerated by this <see cref="T:System.CharEnumerator" /> object.</summary>
		/// <returns>The Unicode character currently referenced by this <see cref="T:System.CharEnumerator" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The index is invalid; that is, it is before the first or after the last character of the enumerated string.</exception>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00004C38 File Offset: 0x00002E38
		[Token(Token = "0x17000092")]
		public char Current
		{
			[Token(Token = "0x6000593")]
			[Address(RVA = "0x9984C0", Offset = "0x9978C0", VA = "0x109984C0", Slot = "8")]
			get
			{
				return '\0';
			}
		}

		/// <summary>Initializes the index to a position logically before the first character of the enumerated string.</summary>
		// Token: 0x06000594 RID: 1428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x9983A0", Offset = "0x9977A0", VA = "0x109983A0", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000595")]
		[Address(RVA = "0x998490", Offset = "0x997890", VA = "0x10998490")]
		internal CharEnumerator()
		{
		}

		// Token: 0x0400021C RID: 540
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400021C")]
		private string str;

		// Token: 0x0400021D RID: 541
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400021D")]
		private int index;

		// Token: 0x0400021E RID: 542
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400021E")]
		private char currentElement;
	}
}

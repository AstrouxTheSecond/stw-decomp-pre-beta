using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Provides a formatter-friendly mechanism for parsing the data in <see cref="T:System.Runtime.Serialization.SerializationInfo" />. This class cannot be inherited.</summary>
	// Token: 0x02000410 RID: 1040
	[Token(Token = "0x2000410")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class SerializationInfoEnumerator : IEnumerator
	{
		// Token: 0x060021B0 RID: 8624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021B0")]
		[Address(RVA = "0x35A5E0", Offset = "0x3599E0", VA = "0x1035A5E0")]
		internal SerializationInfoEnumerator(string[] members, object[] info, Type[] types, int numItems)
		{
		}

		/// <summary>Updates the enumerator to the next item.</summary>
		/// <returns>
		///   <see langword="true" /> if a new element is found; otherwise, <see langword="false" />.</returns>
		// Token: 0x060021B1 RID: 8625 RVA: 0x000145E0 File Offset: 0x000127E0
		[Token(Token = "0x60021B1")]
		[Address(RVA = "0x35A4A0", Offset = "0x3598A0", VA = "0x1035A4A0", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		/// <summary>Gets the current item in the collection.</summary>
		/// <returns>A <see cref="T:System.Runtime.Serialization.SerializationEntry" /> that contains the current serialization data.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumeration has not started or has already ended.</exception>
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060021B2 RID: 8626 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700049F")]
		object IEnumerator.Current
		{
			[Token(Token = "0x60021B2")]
			[Address(RVA = "0x35A4E0", Offset = "0x3598E0", VA = "0x1035A4E0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the item currently being examined.</summary>
		/// <returns>The item currently being examined.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration.</exception>
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x000145F8 File Offset: 0x000127F8
		[Token(Token = "0x170004A0")]
		public SerializationEntry Current
		{
			[Token(Token = "0x60021B3")]
			[Address(RVA = "0x35A620", Offset = "0x359A20", VA = "0x1035A620")]
			get
			{
				return default(SerializationEntry);
			}
		}

		/// <summary>Resets the enumerator to the first item.</summary>
		// Token: 0x060021B4 RID: 8628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021B4")]
		[Address(RVA = "0x35A4C0", Offset = "0x3598C0", VA = "0x1035A4C0", Slot = "6")]
		public void Reset()
		{
		}

		/// <summary>Gets the name for the item currently being examined.</summary>
		/// <returns>The item name.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration.</exception>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004A1")]
		public string Name
		{
			[Token(Token = "0x60021B5")]
			[Address(RVA = "0x35A700", Offset = "0x359B00", VA = "0x1035A700")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the item currently being examined.</summary>
		/// <returns>The value of the item currently being examined.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration.</exception>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004A2")]
		public object Value
		{
			[Token(Token = "0x60021B6")]
			[Address(RVA = "0x35A820", Offset = "0x359C20", VA = "0x1035A820")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the item currently being examined.</summary>
		/// <returns>The type of the item currently being examined.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration.</exception>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060021B7 RID: 8631 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004A3")]
		public Type ObjectType
		{
			[Token(Token = "0x60021B7")]
			[Address(RVA = "0x35A790", Offset = "0x359B90", VA = "0x1035A790")]
			get
			{
				return null;
			}
		}

		// Token: 0x040012DA RID: 4826
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012DA")]
		private string[] m_members;

		// Token: 0x040012DB RID: 4827
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012DB")]
		private object[] m_data;

		// Token: 0x040012DC RID: 4828
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012DC")]
		private Type[] m_types;

		// Token: 0x040012DD RID: 4829
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012DD")]
		private int m_numItems;

		// Token: 0x040012DE RID: 4830
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40012DE")]
		private int m_currItem;

		// Token: 0x040012DF RID: 4831
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40012DF")]
		private bool m_current;
	}
}

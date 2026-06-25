using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Holds the value, <see cref="T:System.Type" />, and name of a serialized object.</summary>
	// Token: 0x0200040F RID: 1039
	[Token(Token = "0x200040F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public struct SerializationEntry
	{
		/// <summary>Gets the value contained in the object.</summary>
		/// <returns>The value contained in the object.</returns>
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060021AD RID: 8621 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700049D")]
		public object Value
		{
			[Token(Token = "0x60021AD")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the object.</summary>
		/// <returns>The name of the object.</returns>
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700049E")]
		public string Name
		{
			[Token(Token = "0x60021AE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021AF")]
		[Address(RVA = "0x3589D0", Offset = "0x357DD0", VA = "0x103589D0")]
		internal SerializationEntry(string entryName, object entryValue, Type entryType)
		{
		}

		// Token: 0x040012D7 RID: 4823
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012D7")]
		private Type m_type;

		// Token: 0x040012D8 RID: 4824
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40012D8")]
		private object m_value;

		// Token: 0x040012D9 RID: 4825
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012D9")]
		private string m_name;
	}
}

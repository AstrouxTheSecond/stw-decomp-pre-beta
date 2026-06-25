using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies what type to use as a converter for the object this attribute is bound to.</summary>
	// Token: 0x0200010C RID: 268
	[Token(Token = "0x200010C")]
	public sealed class TypeConverterAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.TypeConverterAttribute" /> class with the default type converter, which is an empty string ("").</summary>
		// Token: 0x060005F7 RID: 1527 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0x84FF70", Offset = "0x84F370", VA = "0x1084FF70")]
		public TypeConverterAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.TypeConverterAttribute" /> class, using the specified type as the data converter for the object this attribute is bound to.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of the converter class to use for data conversion for the object this attribute is bound to.</param>
		// Token: 0x060005F8 RID: 1528 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x84FF30", Offset = "0x84F330", VA = "0x1084FF30")]
		public TypeConverterAttribute(Type type)
		{
		}

		/// <summary>Gets the fully qualified type name of the <see cref="T:System.Type" /> to use as a converter for the object this attribute is bound to.</summary>
		/// <returns>The fully qualified type name of the <see cref="T:System.Type" /> to use as a converter for the object this attribute is bound to, or an empty string ("") if none exists. The default value is an empty string ("").</returns>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F0")]
		public string ConverterTypeName
		{
			[Token(Token = "0x60005F9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.TypeConverterAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current <see cref="T:System.ComponentModel.TypeConverterAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005FA RID: 1530 RVA: 0x00004578 File Offset: 0x00002778
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0x84FE50", Offset = "0x84F250", VA = "0x1084FE50", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.TypeConverterAttribute" />.</returns>
		// Token: 0x060005FB RID: 1531 RVA: 0x00004590 File Offset: 0x00002790
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x84FEB0", Offset = "0x84F2B0", VA = "0x1084FEB0")]
		static TypeConverterAttribute()
		{
		}

		// Token: 0x040003EC RID: 1004
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003EC")]
		private string typeName;

		/// <summary>Specifies the type to use as a converter for the object this attribute is bound to.</summary>
		// Token: 0x040003ED RID: 1005
		[Token(Token = "0x40003ED")]
		public static readonly TypeConverterAttribute Default;
	}
}

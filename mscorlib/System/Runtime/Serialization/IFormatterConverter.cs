using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Provides the connection between an instance of <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and the formatter-provided class best suited to parse the data inside the <see cref="T:System.Runtime.Serialization.SerializationInfo" />.</summary>
	// Token: 0x020003F2 RID: 1010
	[Token(Token = "0x20003F2")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	public interface IFormatterConverter
	{
		/// <summary>Converts a value to the given <see cref="T:System.Type" />.</summary>
		/// <param name="value">The object to be converted.</param>
		/// <param name="type">The <see cref="T:System.Type" /> into which <paramref name="value" /> is to be converted.</param>
		/// <returns>The converted <paramref name="value" />.</returns>
		// Token: 0x060020E1 RID: 8417
		[Token(Token = "0x60020E1")]
		[Address(Slot = "0")]
		object Convert(object value, Type type);

		/// <summary>Converts a value to a <see cref="T:System.Boolean" />.</summary>
		/// <param name="value">The object to be converted.</param>
		/// <returns>The converted <paramref name="value" />.</returns>
		// Token: 0x060020E2 RID: 8418
		[Token(Token = "0x60020E2")]
		[Address(Slot = "1")]
		bool ToBoolean(object value);

		/// <summary>Converts a value to a 32-bit signed integer.</summary>
		/// <param name="value">The object to be converted.</param>
		/// <returns>The converted <paramref name="value" />.</returns>
		// Token: 0x060020E3 RID: 8419
		[Token(Token = "0x60020E3")]
		[Address(Slot = "2")]
		int ToInt32(object value);

		/// <summary>Converts a value to a 64-bit signed integer.</summary>
		/// <param name="value">The object to be converted.</param>
		/// <returns>The converted <paramref name="value" />.</returns>
		// Token: 0x060020E4 RID: 8420
		[Token(Token = "0x60020E4")]
		[Address(Slot = "3")]
		long ToInt64(object value);

		/// <summary>Converts a value to a single-precision floating-point number.</summary>
		/// <param name="value">The object to be converted.</param>
		/// <returns>The converted <paramref name="value" />.</returns>
		// Token: 0x060020E5 RID: 8421
		[Token(Token = "0x60020E5")]
		[Address(Slot = "4")]
		float ToSingle(object value);

		/// <summary>Converts a value to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The object to be converted.</param>
		/// <returns>The converted <paramref name="value" />.</returns>
		// Token: 0x060020E6 RID: 8422
		[Token(Token = "0x60020E6")]
		[Address(Slot = "5")]
		string ToString(object value);
	}
}

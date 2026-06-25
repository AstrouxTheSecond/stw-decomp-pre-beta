using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Represents a base implementation of the <see cref="T:System.Runtime.Serialization.IFormatterConverter" /> interface that uses the <see cref="T:System.Convert" /> class and the <see cref="T:System.IConvertible" /> interface.</summary>
	// Token: 0x020003ED RID: 1005
	[Token(Token = "0x20003ED")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class FormatterConverter : IFormatterConverter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.FormatterConverter" /> class.</summary>
		// Token: 0x060020C3 RID: 8387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020C3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public FormatterConverter()
		{
		}

		/// <summary>Converts a value to the given <see cref="T:System.Type" />.</summary>
		/// <param name="value">The object to convert.</param>
		/// <param name="type">The <see cref="T:System.Type" /> into which <paramref name="value" /> is converted.</param>
		/// <returns>The converted <paramref name="value" /> or <see langword="null" /> if the <paramref name="type" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020C4 RID: 8388 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020C4")]
		[Address(RVA = "0x662F30", Offset = "0x662330", VA = "0x10662F30", Slot = "4")]
		public object Convert(object value, Type type)
		{
			return null;
		}

		/// <summary>Converts a value to a <see cref="T:System.Boolean" />.</summary>
		/// <param name="value">The object to convert.</param>
		/// <returns>The converted <paramref name="value" /> or <see langword="null" /> if the <paramref name="type" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020C5 RID: 8389 RVA: 0x000140B8 File Offset: 0x000122B8
		[Token(Token = "0x60020C5")]
		[Address(RVA = "0x662FE0", Offset = "0x6623E0", VA = "0x10662FE0", Slot = "5")]
		public bool ToBoolean(object value)
		{
			return default(bool);
		}

		/// <summary>Converts a value to a 32-bit signed integer.</summary>
		/// <param name="value">The object to convert.</param>
		/// <returns>The converted <paramref name="value" /> or <see langword="null" /> if the <paramref name="type" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020C6 RID: 8390 RVA: 0x000140D0 File Offset: 0x000122D0
		[Token(Token = "0x60020C6")]
		[Address(RVA = "0x663090", Offset = "0x662490", VA = "0x10663090", Slot = "6")]
		public int ToInt32(object value)
		{
			return 0;
		}

		/// <summary>Converts a value to a 64-bit signed integer.</summary>
		/// <param name="value">The object to convert.</param>
		/// <returns>The converted <paramref name="value" /> or <see langword="null" /> if the <paramref name="type" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020C7 RID: 8391 RVA: 0x000140E8 File Offset: 0x000122E8
		[Token(Token = "0x60020C7")]
		[Address(RVA = "0x663140", Offset = "0x662540", VA = "0x10663140", Slot = "7")]
		public long ToInt64(object value)
		{
			return 0L;
		}

		/// <summary>Converts a value to a single-precision floating-point number.</summary>
		/// <param name="value">The object to convert.</param>
		/// <returns>The converted <paramref name="value" /> or <see langword="null" /> if the <paramref name="type" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020C8 RID: 8392 RVA: 0x00014100 File Offset: 0x00012300
		[Token(Token = "0x60020C8")]
		[Address(RVA = "0x6631F0", Offset = "0x6625F0", VA = "0x106631F0", Slot = "8")]
		public float ToSingle(object value)
		{
			return 0f;
		}

		/// <summary>Converts the specified object to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The object to convert.</param>
		/// <returns>The converted <paramref name="value" /> or <see langword="null" /> if the <paramref name="type" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020C9 RID: 8393 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020C9")]
		[Address(RVA = "0x6632A0", Offset = "0x6626A0", VA = "0x106632A0", Slot = "9")]
		public string ToString(object value)
		{
			return null;
		}
	}
}

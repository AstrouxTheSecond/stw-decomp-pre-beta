using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Defines a method that supports custom formatting of the value of an object.</summary>
	// Token: 0x02000100 RID: 256
	[Token(Token = "0x2000100")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ICustomFormatter
	{
		/// <summary>Converts the value of a specified object to an equivalent string representation using specified format and culture-specific formatting information.</summary>
		/// <param name="format">A format string containing formatting specifications.</param>
		/// <param name="arg">An object to format.</param>
		/// <param name="formatProvider">An object that supplies format information about the current instance.</param>
		/// <returns>The string representation of the value of <paramref name="arg" />, formatted as specified by <paramref name="format" /> and <paramref name="formatProvider" />.</returns>
		// Token: 0x06000904 RID: 2308
		[Token(Token = "0x6000904")]
		[Address(Slot = "0")]
		string Format(string format, object arg, IFormatProvider formatProvider);
	}
}

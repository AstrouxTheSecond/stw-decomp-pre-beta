using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides the base class for an encoding provider, which supplies encodings that are unavailable on a particular platform.</summary>
	// Token: 0x020001D1 RID: 465
	[Token(Token = "0x20001D1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class EncodingProvider
	{
		/// <summary>Returns the encoding with the specified name.</summary>
		/// <param name="name">The name of the requested encoding.</param>
		/// <returns>The encoding that is associated with the specified name, or <see langword="null" /> if this <see cref="T:System.Text.EncodingProvider" /> cannot return a valid encoding that corresponds to <paramref name="name" />.</returns>
		// Token: 0x0600110F RID: 4367
		[Token(Token = "0x600110F")]
		[Address(Slot = "4")]
		public abstract Encoding GetEncoding(string name);

		/// <summary>Returns the encoding associated with the specified code page identifier.</summary>
		/// <param name="codepage">The code page identifier of the requested encoding.</param>
		/// <returns>The encoding that is associated with the specified code page, or <see langword="null" /> if this <see cref="T:System.Text.EncodingProvider" /> cannot return a valid encoding that corresponds to <paramref name="codepage" />.</returns>
		// Token: 0x06001110 RID: 4368
		[Token(Token = "0x6001110")]
		[Address(Slot = "5")]
		public abstract Encoding GetEncoding(int codepage);

		// Token: 0x06001111 RID: 4369 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001111")]
		[Address(RVA = "0xB89930", Offset = "0xB88D30", VA = "0x10B89930")]
		internal static Encoding GetEncodingFromProvider(int codepage)
		{
			return null;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001112")]
		[Address(RVA = "0xB89850", Offset = "0xB88C50", VA = "0x10B89850")]
		internal static Encoding GetEncodingFromProvider(string encodingName)
		{
			return null;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001113")]
		[Address(RVA = "0xB89A10", Offset = "0xB88E10", VA = "0x10B89A10")]
		static EncodingProvider()
		{
		}

		// Token: 0x04000942 RID: 2370
		[Token(Token = "0x4000942")]
		private static object s_InternalSyncObject;

		// Token: 0x04000943 RID: 2371
		[Token(Token = "0x4000943")]
		private static EncodingProvider[] s_providers;
	}
}

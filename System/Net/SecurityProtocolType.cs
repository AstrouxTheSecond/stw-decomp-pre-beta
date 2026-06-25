using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Specifies the security protocols that are supported by the Schannel security package.</summary>
	// Token: 0x02000161 RID: 353
	[Token(Token = "0x2000161")]
	[Flags]
	public enum SecurityProtocolType
	{
		/// <summary>Allows the operating system to choose the best protocol to use, and to block protocols that are not secure. Unless your app has a specific reason not to, you should use this value.</summary>
		// Token: 0x040004D6 RID: 1238
		[Token(Token = "0x40004D6")]
		SystemDefault = 0,
		/// <summary>Specifies the Secure Socket Layer (SSL) 3.0 security protocol. SSL 3.0 has been superseded by the Transport Layer Security (TLS) protocol and is provided for backward compatibility only.</summary>
		// Token: 0x040004D7 RID: 1239
		[Token(Token = "0x40004D7")]
		Ssl3 = 48,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.0 security protocol. The TLS 1.0 protocol is defined in IETF RFC 2246.</summary>
		// Token: 0x040004D8 RID: 1240
		[Token(Token = "0x40004D8")]
		Tls = 192,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.1 security protocol. The TLS 1.1 protocol is defined in IETF RFC 4346. On Windows systems, this value is supported starting with Windows 7.</summary>
		// Token: 0x040004D9 RID: 1241
		[Token(Token = "0x40004D9")]
		Tls11 = 768,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.2 security protocol. The TLS 1.2 protocol is defined in IETF RFC 5246. On Windows systems, this value is supported starting with Windows 7.</summary>
		// Token: 0x040004DA RID: 1242
		[Token(Token = "0x40004DA")]
		Tls12 = 3072
	}
}

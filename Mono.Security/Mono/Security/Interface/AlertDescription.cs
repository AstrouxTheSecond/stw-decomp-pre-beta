using System;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	public enum AlertDescription : byte
	{
		// Token: 0x04000076 RID: 118
		[Token(Token = "0x4000076")]
		CloseNotify,
		// Token: 0x04000077 RID: 119
		[Token(Token = "0x4000077")]
		UnexpectedMessage = 10,
		// Token: 0x04000078 RID: 120
		[Token(Token = "0x4000078")]
		BadRecordMAC = 20,
		// Token: 0x04000079 RID: 121
		[Token(Token = "0x4000079")]
		DecryptionFailed_RESERVED,
		// Token: 0x0400007A RID: 122
		[Token(Token = "0x400007A")]
		RecordOverflow,
		// Token: 0x0400007B RID: 123
		[Token(Token = "0x400007B")]
		DecompressionFailure = 30,
		// Token: 0x0400007C RID: 124
		[Token(Token = "0x400007C")]
		HandshakeFailure = 40,
		// Token: 0x0400007D RID: 125
		[Token(Token = "0x400007D")]
		NoCertificate_RESERVED,
		// Token: 0x0400007E RID: 126
		[Token(Token = "0x400007E")]
		BadCertificate,
		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		UnsupportedCertificate,
		// Token: 0x04000080 RID: 128
		[Token(Token = "0x4000080")]
		CertificateRevoked,
		// Token: 0x04000081 RID: 129
		[Token(Token = "0x4000081")]
		CertificateExpired,
		// Token: 0x04000082 RID: 130
		[Token(Token = "0x4000082")]
		CertificateUnknown,
		// Token: 0x04000083 RID: 131
		[Token(Token = "0x4000083")]
		IlegalParameter,
		// Token: 0x04000084 RID: 132
		[Token(Token = "0x4000084")]
		UnknownCA,
		// Token: 0x04000085 RID: 133
		[Token(Token = "0x4000085")]
		AccessDenied,
		// Token: 0x04000086 RID: 134
		[Token(Token = "0x4000086")]
		DecodeError,
		// Token: 0x04000087 RID: 135
		[Token(Token = "0x4000087")]
		DecryptError,
		// Token: 0x04000088 RID: 136
		[Token(Token = "0x4000088")]
		ExportRestriction = 60,
		// Token: 0x04000089 RID: 137
		[Token(Token = "0x4000089")]
		ProtocolVersion = 70,
		// Token: 0x0400008A RID: 138
		[Token(Token = "0x400008A")]
		InsuficientSecurity,
		// Token: 0x0400008B RID: 139
		[Token(Token = "0x400008B")]
		InternalError = 80,
		// Token: 0x0400008C RID: 140
		[Token(Token = "0x400008C")]
		UserCancelled = 90,
		// Token: 0x0400008D RID: 141
		[Token(Token = "0x400008D")]
		NoRenegotiation = 100,
		// Token: 0x0400008E RID: 142
		[Token(Token = "0x400008E")]
		UnsupportedExtension = 110
	}
}

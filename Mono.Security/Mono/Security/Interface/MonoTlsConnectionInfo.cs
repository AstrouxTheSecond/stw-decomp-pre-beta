using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	public class MonoTlsConnectionInfo
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000044")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public CipherSuiteCode CipherSuiteCode
		{
			[Token(Token = "0x60000E3")]
			[Address(RVA = "0xC01950", Offset = "0xC00D50", VA = "0x10C01950")]
			[CompilerGenerated]
			get
			{
				return CipherSuiteCode.TLS_NULL_WITH_NULL_NULL;
			}
			[Token(Token = "0x60000E4")]
			[Address(RVA = "0xC01960", Offset = "0xC00D60", VA = "0x10C01960")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002340 File Offset: 0x00000540
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000045")]
		public TlsProtocols ProtocolVersion
		{
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return TlsProtocols.Zero;
			}
			[Token(Token = "0x60000E6")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000046 RID: 70
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000046")]
		public string PeerDomainName
		{
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0xC018E0", Offset = "0xC00CE0", VA = "0x10C018E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MonoTlsConnectionInfo()
		{
		}

		// Token: 0x040001A2 RID: 418
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A2")]
		[CompilerGenerated]
		private CipherSuiteCode <CipherSuiteCode>k__BackingField;

		// Token: 0x040001A3 RID: 419
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001A3")]
		[CompilerGenerated]
		private TlsProtocols <ProtocolVersion>k__BackingField;

		// Token: 0x040001A4 RID: 420
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A4")]
		[CompilerGenerated]
		private string <PeerDomainName>k__BackingField;
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200002A")]
	public sealed class MonoTlsSettings
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700004E")]
		public MonoRemoteCertificateValidationCallback RemoteCertificateValidationCallback
		{
			[Token(Token = "0x60000FE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60000FF")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700004F")]
		public MonoLocalCertificateSelectionCallback ClientCertificateSelectionCallback
		{
			[Token(Token = "0x6000100")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000101")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000050")]
		public bool? UseServicePointManagerCallback
		{
			[Token(Token = "0x6000102")]
			[Address(RVA = "0xC01D00", Offset = "0xC01100", VA = "0x10C01D00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000103")]
			[Address(RVA = "0xC01D10", Offset = "0xC01110", VA = "0x10C01D10")]
			set
			{
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x17000051")]
		public bool CallbackNeedsCertificateChain
		{
			[Token(Token = "0x6000104")]
			[Address(RVA = "0xC01C80", Offset = "0xC01080", VA = "0x10C01C80")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000052")]
		public DateTime? CertificateValidationTime
		{
			[Token(Token = "0x6000105")]
			[Address(RVA = "0x48FAC0", Offset = "0x48EEC0", VA = "0x1048FAC0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000106")]
			[Address(RVA = "0x48FC30", Offset = "0x48F030", VA = "0x1048FC30")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000053")]
		public X509CertificateCollection TrustAnchors
		{
			[Token(Token = "0x6000107")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000108")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000054")]
		public object UserSettings
		{
			[Token(Token = "0x6000109")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600010A")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000055")]
		internal string[] CertificateSearchPaths
		{
			[Token(Token = "0x600010B")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600010C")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000056")]
		internal bool SendCloseNotify
		{
			[Token(Token = "0x600010D")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600010E")]
			[Address(RVA = "0x2AFEF0", Offset = "0x2AF2F0", VA = "0x102AFEF0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000057")]
		public TlsProtocols? EnabledProtocols
		{
			[Token(Token = "0x600010F")]
			[Address(RVA = "0x442D40", Offset = "0x442140", VA = "0x10442D40")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000110")]
			[Address(RVA = "0x2F6A90", Offset = "0x2F5E90", VA = "0x102F6A90")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000058")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public CipherSuiteCode[] EnabledCiphers
		{
			[Token(Token = "0x6000111")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000112")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000113")]
		[Address(RVA = "0xC01B50", Offset = "0xC00F50", VA = "0x10C01B50")]
		public MonoTlsSettings()
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		public static MonoTlsSettings DefaultSettings
		{
			[Token(Token = "0x6000114")]
			[Address(RVA = "0xC01C90", Offset = "0xC01090", VA = "0x10C01C90")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000115")]
		[Address(RVA = "0xC01AA0", Offset = "0xC00EA0", VA = "0x10C01AA0")]
		public static MonoTlsSettings CopyDefaultSettings()
		{
			return null;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005A")]
		[Obsolete]
		public ICertificateValidator CertificateValidator
		{
			[Token(Token = "0x6000116")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000117")]
		[Address(RVA = "0xC019E0", Offset = "0xC00DE0", VA = "0x10C019E0")]
		[Obsolete]
		public MonoTlsSettings CloneWithValidator(ICertificateValidator validator)
		{
			return null;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000118")]
		[Address(RVA = "0xC01A50", Offset = "0xC00E50", VA = "0x10C01A50")]
		public MonoTlsSettings Clone()
		{
			return null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000119")]
		[Address(RVA = "0xC01B70", Offset = "0xC00F70", VA = "0x10C01B70")]
		private MonoTlsSettings(MonoTlsSettings other)
		{
		}

		// Token: 0x040001AA RID: 426
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001AA")]
		[CompilerGenerated]
		private MonoRemoteCertificateValidationCallback <RemoteCertificateValidationCallback>k__BackingField;

		// Token: 0x040001AB RID: 427
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001AB")]
		[CompilerGenerated]
		private MonoLocalCertificateSelectionCallback <ClientCertificateSelectionCallback>k__BackingField;

		// Token: 0x040001AC RID: 428
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001AC")]
		[CompilerGenerated]
		private DateTime? <CertificateValidationTime>k__BackingField;

		// Token: 0x040001AD RID: 429
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001AD")]
		[CompilerGenerated]
		private X509CertificateCollection <TrustAnchors>k__BackingField;

		// Token: 0x040001AE RID: 430
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001AE")]
		[CompilerGenerated]
		private object <UserSettings>k__BackingField;

		// Token: 0x040001AF RID: 431
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001AF")]
		[CompilerGenerated]
		private string[] <CertificateSearchPaths>k__BackingField;

		// Token: 0x040001B0 RID: 432
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40001B0")]
		[CompilerGenerated]
		private bool <SendCloseNotify>k__BackingField;

		// Token: 0x040001B1 RID: 433
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001B1")]
		[CompilerGenerated]
		private TlsProtocols? <EnabledProtocols>k__BackingField;

		// Token: 0x040001B2 RID: 434
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001B2")]
		[CompilerGenerated]
		private CipherSuiteCode[] <EnabledCiphers>k__BackingField;

		// Token: 0x040001B3 RID: 435
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40001B3")]
		private bool cloned;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x40001B4")]
		private bool checkCertName;

		// Token: 0x040001B5 RID: 437
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x40001B5")]
		private bool checkCertRevocationStatus;

		// Token: 0x040001B6 RID: 438
		[FieldOffset(Offset = "0x3F")]
		[Token(Token = "0x40001B6")]
		private bool? useServicePointManagerCallback;

		// Token: 0x040001B7 RID: 439
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x40001B7")]
		private bool skipSystemValidators;

		// Token: 0x040001B8 RID: 440
		[FieldOffset(Offset = "0x42")]
		[Token(Token = "0x40001B8")]
		private bool callbackNeedsChain;

		// Token: 0x040001B9 RID: 441
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40001B9")]
		private ICertificateValidator certificateValidator;

		// Token: 0x040001BA RID: 442
		[Token(Token = "0x40001BA")]
		private static MonoTlsSettings defaultSettings;
	}
}

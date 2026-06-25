using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents assembly binding information that can be added to an instance of <see cref="T:System.AppDomain" />.</summary>
	// Token: 0x0200015E RID: 350
	[Token(Token = "0x200015E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4EC60", Offset = "0x4E060")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x4EC60", Offset = "0x4E060")]
	[Serializable]
	[StructLayout(0)]
	public sealed class AppDomainSetup
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AppDomainSetup" /> class.</summary>
		// Token: 0x06000DF9 RID: 3577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DF9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public AppDomainSetup()
		{
		}

		// Token: 0x040005C4 RID: 1476
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005C4")]
		private string application_base;

		// Token: 0x040005C5 RID: 1477
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005C5")]
		private string application_name;

		// Token: 0x040005C6 RID: 1478
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005C6")]
		private string cache_path;

		// Token: 0x040005C7 RID: 1479
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005C7")]
		private string configuration_file;

		// Token: 0x040005C8 RID: 1480
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005C8")]
		private string dynamic_base;

		// Token: 0x040005C9 RID: 1481
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005C9")]
		private string license_file;

		// Token: 0x040005CA RID: 1482
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005CA")]
		private string private_bin_path;

		// Token: 0x040005CB RID: 1483
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40005CB")]
		private string private_bin_path_probe;

		// Token: 0x040005CC RID: 1484
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005CC")]
		private string shadow_copy_directories;

		// Token: 0x040005CD RID: 1485
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40005CD")]
		private string shadow_copy_files;

		// Token: 0x040005CE RID: 1486
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005CE")]
		private bool publisher_policy;

		// Token: 0x040005CF RID: 1487
		[Cpp2IlInjected.FieldOffset(Offset = "0x31")]
		[Token(Token = "0x40005CF")]
		private bool path_changed;

		// Token: 0x040005D0 RID: 1488
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40005D0")]
		private int loader_optimization;

		// Token: 0x040005D1 RID: 1489
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40005D1")]
		private bool disallow_binding_redirects;

		// Token: 0x040005D2 RID: 1490
		[Cpp2IlInjected.FieldOffset(Offset = "0x39")]
		[Token(Token = "0x40005D2")]
		private bool disallow_code_downloads;

		// Token: 0x040005D3 RID: 1491
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40005D3")]
		private object _activationArguments;

		// Token: 0x040005D4 RID: 1492
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40005D4")]
		private object domain_initializer;

		// Token: 0x040005D5 RID: 1493
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40005D5")]
		private object application_trust;

		// Token: 0x040005D6 RID: 1494
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40005D6")]
		private string[] domain_initializer_args;

		// Token: 0x040005D7 RID: 1495
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40005D7")]
		private bool disallow_appbase_probe;

		// Token: 0x040005D8 RID: 1496
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40005D8")]
		private byte[] configuration_bytes;

		// Token: 0x040005D9 RID: 1497
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40005D9")]
		private byte[] serialized_non_primitives;

		// Token: 0x040005DA RID: 1498
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40005DA")]
		[CompilerGenerated]
		private string <TargetFrameworkName>k__BackingField;
	}
}

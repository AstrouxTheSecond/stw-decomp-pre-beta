using System;
using System.Collections;
using System.Security;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x200006A")]
	internal class KeyHandler
	{
		// Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x8A0690", Offset = "0x89FA90", VA = "0x108A0690")]
		static KeyHandler()
		{
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027F")]
		[Address(RVA = "0x8A0900", Offset = "0x89FD00", VA = "0x108A0900")]
		private KeyHandler(RegistryKey rkey, string basedir)
		{
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000280")]
		[Address(RVA = "0x8A0750", Offset = "0x89FB50", VA = "0x108A0750")]
		private KeyHandler(RegistryKey rkey, string basedir, bool is_volatile)
		{
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000281")]
		[Address(RVA = "0x89EEA0", Offset = "0x89E2A0", VA = "0x1089EEA0")]
		public void Load()
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000282")]
		[Address(RVA = "0x89EA60", Offset = "0x89DE60", VA = "0x1089EA60")]
		private void LoadKey(SecurityElement se)
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000283")]
		[Address(RVA = "0x89D860", Offset = "0x89CC60", VA = "0x1089D860")]
		public RegistryKey Ensure(RegistryKey rkey, string extra, bool writable, bool is_volatile)
		{
			return null;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000284")]
		[Address(RVA = "0x89F720", Offset = "0x89EB20", VA = "0x1089F720")]
		public RegistryKey Probe(RegistryKey rkey, string extra, bool writable)
		{
			return null;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000285")]
		[Address(RVA = "0x89D450", Offset = "0x89C850", VA = "0x1089D450")]
		private static string CombineName(RegistryKey rkey, string extra)
		{
			return null;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x89E4C0", Offset = "0x89D8C0", VA = "0x1089E4C0")]
		private static long GetSystemBootTime()
		{
			return 0L;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x89DD00", Offset = "0x89D100", VA = "0x1089DD00")]
		private static long GetRegisteredBootTime(string path)
		{
			return 0L;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000288")]
		[Address(RVA = "0x89FB20", Offset = "0x89EF20", VA = "0x1089FB20")]
		private static void SaveRegisteredBootTime(string path, long btime)
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x89D220", Offset = "0x89C620", VA = "0x1089D220")]
		private static void CleanVolatileKeys()
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x8A0460", Offset = "0x89F860", VA = "0x108A0460")]
		public static bool VolatileKeyExists(string dir)
		{
			return default(bool);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600028B")]
		[Address(RVA = "0x89E8C0", Offset = "0x89DCC0", VA = "0x1089E8C0")]
		public static string GetVolatileDir(string dir)
		{
			return null;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x89F2A0", Offset = "0x89E6A0", VA = "0x1089F2A0")]
		public static KeyHandler Lookup(RegistryKey rkey, bool createNonExisting)
		{
			return null;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x89DF00", Offset = "0x89D300", VA = "0x1089DF00")]
		private static string GetRootFromDir(string dir)
		{
			return null;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x89D4C0", Offset = "0x89C8C0", VA = "0x1089D4C0")]
		public static void Drop(RegistryKey rkey)
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x89E700", Offset = "0x89DB00", VA = "0x1089E700")]
		public object GetValue(string name, RegistryValueOptions options)
		{
			return null;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x89E030", Offset = "0x89D430", VA = "0x1089E030")]
		public string[] GetSubKeyNames()
		{
			return null;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x89DBF0", Offset = "0x89CFF0", VA = "0x1089DBF0")]
		public void Flush()
		{
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x8A0350", Offset = "0x89F750", VA = "0x108A0350")]
		public bool ValueExists(string name)
		{
			return default(bool);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000293 RID: 659 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x1700005A")]
		public bool IsMarkedForDeletion
		{
			[Token(Token = "0x6000293")]
			[Address(RVA = "0x8A0920", Offset = "0x89FD20", VA = "0x108A0920")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x89DB40", Offset = "0x89CF40", VA = "0x1089DB40", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x89FC70", Offset = "0x89F070", VA = "0x1089FC70")]
		private void Save()
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700005B")]
		private static string UserStore
		{
			[Token(Token = "0x6000296")]
			[Address(RVA = "0x8A0B10", Offset = "0x89FF10", VA = "0x108A0B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700005C")]
		private static string MachineStore
		{
			[Token(Token = "0x6000297")]
			[Address(RVA = "0x8A09A0", Offset = "0x89FDA0", VA = "0x108A09A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040001A4 RID: 420
		[Token(Token = "0x40001A4")]
		private static Hashtable key_to_handler;

		// Token: 0x040001A5 RID: 421
		[Token(Token = "0x40001A5")]
		private static Hashtable dir_to_handler;

		// Token: 0x040001A6 RID: 422
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A6")]
		public string Dir;

		// Token: 0x040001A7 RID: 423
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001A7")]
		private string ActualDir;

		// Token: 0x040001A8 RID: 424
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A8")]
		public bool IsVolatile;

		// Token: 0x040001A9 RID: 425
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001A9")]
		private Hashtable values;

		// Token: 0x040001AA RID: 426
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001AA")]
		private string file;

		// Token: 0x040001AB RID: 427
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001AB")]
		private bool dirty;

		// Token: 0x040001AC RID: 428
		[Token(Token = "0x40001AC")]
		private static string user_store;

		// Token: 0x040001AD RID: 429
		[Token(Token = "0x40001AD")]
		private static string machine_store;
	}
}

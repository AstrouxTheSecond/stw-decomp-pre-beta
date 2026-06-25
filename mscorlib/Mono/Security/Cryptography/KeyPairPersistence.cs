using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	internal class KeyPairPersistence
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x925690", Offset = "0x924A90", VA = "0x10925690")]
		public KeyPairPersistence(CspParameters parameters)
		{
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x925770", Offset = "0x924B70", VA = "0x10925770")]
		public KeyPairPersistence(CspParameters parameters, string keyPair)
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700003A")]
		public string Filename
		{
			[Token(Token = "0x600016C")]
			[Address(RVA = "0x925990", Offset = "0x924D90", VA = "0x10925990")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003B")]
		public string KeyValue
		{
			[Token(Token = "0x600016D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600016E")]
			[Address(RVA = "0x926540", Offset = "0x925940", VA = "0x10926540")]
			set
			{
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x9250C0", Offset = "0x9244C0", VA = "0x109250C0")]
		public bool Load()
		{
			return default(bool);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x925310", Offset = "0x924710", VA = "0x10925310")]
		public void Save()
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x9252F0", Offset = "0x9246F0", VA = "0x109252F0")]
		public void Remove()
		{
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700003C")]
		private static string UserPath
		{
			[Token(Token = "0x6000172")]
			[Address(RVA = "0x926040", Offset = "0x925440", VA = "0x10926040")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700003D")]
		private static string MachinePath
		{
			[Token(Token = "0x6000173")]
			[Address(RVA = "0x925B00", Offset = "0x924F00", VA = "0x10925B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x6000174")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		internal static bool _CanSecure(string root)
		{
			return default(bool);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		internal static bool _ProtectUser(string path)
		{
			return default(bool);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		internal static bool _ProtectMachine(string path)
		{
			return default(bool);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		internal static bool _IsUserProtected(string path)
		{
			return default(bool);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		internal static bool _IsMachineProtected(string path)
		{
			return default(bool);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x924C20", Offset = "0x924020", VA = "0x10924C20")]
		private static bool CanSecure(string path)
		{
			return default(bool);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x925270", Offset = "0x924670", VA = "0x10925270")]
		private static bool ProtectUser(string path)
		{
			return default(bool);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x9251F0", Offset = "0x9245F0", VA = "0x109251F0")]
		private static bool ProtectMachine(string path)
		{
			return default(bool);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x925040", Offset = "0x924440", VA = "0x10925040")]
		private static bool IsUserProtected(string path)
		{
			return default(bool);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x924FC0", Offset = "0x9243C0", VA = "0x10924FC0")]
		private static bool IsMachineProtected(string path)
		{
			return default(bool);
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x1700003E")]
		private bool CanChange
		{
			[Token(Token = "0x600017E")]
			[Address(RVA = "0x5EE1E0", Offset = "0x5ED5E0", VA = "0x105EE1E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x1700003F")]
		private bool UseDefaultKeyContainer
		{
			[Token(Token = "0x600017F")]
			[Address(RVA = "0x926000", Offset = "0x925400", VA = "0x10926000")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x17000040")]
		private bool UseMachineKeyStore
		{
			[Token(Token = "0x6000180")]
			[Address(RVA = "0x926020", Offset = "0x925420", VA = "0x10926020")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000041")]
		private string ContainerName
		{
			[Token(Token = "0x6000181")]
			[Address(RVA = "0x925850", Offset = "0x924C50", VA = "0x10925850")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x924CD0", Offset = "0x9240D0", VA = "0x10924CD0")]
		private CspParameters Copy(CspParameters p)
		{
			return null;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x924D50", Offset = "0x924150", VA = "0x10924D50")]
		private void FromXml(string xml)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x9254D0", Offset = "0x9248D0", VA = "0x109254D0")]
		private string ToXml()
		{
			return null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x925640", Offset = "0x924A40", VA = "0x10925640")]
		static KeyPairPersistence()
		{
		}

		// Token: 0x04000107 RID: 263
		[Token(Token = "0x4000107")]
		private static bool _userPathExists;

		// Token: 0x04000108 RID: 264
		[Token(Token = "0x4000108")]
		private static string _userPath;

		// Token: 0x04000109 RID: 265
		[Token(Token = "0x4000109")]
		private static bool _machinePathExists;

		// Token: 0x0400010A RID: 266
		[Token(Token = "0x400010A")]
		private static string _machinePath;

		// Token: 0x0400010B RID: 267
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400010B")]
		private CspParameters _params;

		// Token: 0x0400010C RID: 268
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400010C")]
		private string _keyvalue;

		// Token: 0x0400010D RID: 269
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400010D")]
		private string _filename;

		// Token: 0x0400010E RID: 270
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400010E")]
		private string _container;

		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		private static object lockobj;
	}
}

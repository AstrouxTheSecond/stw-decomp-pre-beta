using System;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x0200006B RID: 107
	[Token(Token = "0x200006B")]
	internal class UnixRegistryApi : IRegistryApi
	{
		// Token: 0x06000298 RID: 664 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x8ACEA0", Offset = "0x8AC2A0", VA = "0x108ACEA0")]
		private static string ToUnix(string keyname)
		{
			return null;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x8ACAB0", Offset = "0x8ABEB0", VA = "0x108ACAB0")]
		private static bool IsWellKnownKey(string parentKeyName, string keyname)
		{
			return default(bool);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x8ACBA0", Offset = "0x8ABFA0", VA = "0x108ACBA0", Slot = "4")]
		public RegistryKey OpenSubKey(RegistryKey rkey, string keyname, bool writable)
		{
			return null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x8AC910", Offset = "0x8ABD10", VA = "0x108AC910", Slot = "5")]
		public void Flush(RegistryKey rkey)
		{
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x8AC650", Offset = "0x8ABA50", VA = "0x108AC650", Slot = "6")]
		public void Close(RegistryKey rkey)
		{
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x8ACA30", Offset = "0x8ABE30", VA = "0x108ACA30", Slot = "7")]
		public object GetValue(RegistryKey rkey, string name, object default_value, RegistryValueOptions options)
		{
			return null;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x8AC9C0", Offset = "0x8ABDC0", VA = "0x108AC9C0", Slot = "8")]
		public string[] GetSubKeyNames(RegistryKey rkey)
		{
			return null;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x8ACE80", Offset = "0x8AC280", VA = "0x108ACE80", Slot = "9")]
		public string ToString(RegistryKey rkey)
		{
			return null;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x8AC7E0", Offset = "0x8ABBE0", VA = "0x108AC7E0")]
		private RegistryKey CreateSubKey(RegistryKey rkey, string keyname, bool writable)
		{
			return null;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x8AC6A0", Offset = "0x8ABAA0", VA = "0x108AC6A0")]
		private RegistryKey CreateSubKey(RegistryKey rkey, string keyname, bool writable, bool is_volatile)
		{
			return null;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x8AC970", Offset = "0x8ABD70", VA = "0x108AC970", Slot = "10")]
		public IntPtr GetHandle(RegistryKey key)
		{
			return 0;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public UnixRegistryApi()
		{
		}
	}
}

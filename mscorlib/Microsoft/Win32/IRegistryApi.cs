using System;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x02000062 RID: 98
	[Token(Token = "0x2000062")]
	internal interface IRegistryApi
	{
		// Token: 0x06000258 RID: 600
		[Token(Token = "0x6000258")]
		[Address(Slot = "0")]
		RegistryKey OpenSubKey(RegistryKey rkey, string keyname, bool writtable);

		// Token: 0x06000259 RID: 601
		[Token(Token = "0x6000259")]
		[Address(Slot = "1")]
		void Flush(RegistryKey rkey);

		// Token: 0x0600025A RID: 602
		[Token(Token = "0x600025A")]
		[Address(Slot = "2")]
		void Close(RegistryKey rkey);

		// Token: 0x0600025B RID: 603
		[Token(Token = "0x600025B")]
		[Address(Slot = "3")]
		object GetValue(RegistryKey rkey, string name, object default_value, RegistryValueOptions options);

		// Token: 0x0600025C RID: 604
		[Token(Token = "0x600025C")]
		[Address(Slot = "4")]
		string[] GetSubKeyNames(RegistryKey rkey);

		// Token: 0x0600025D RID: 605
		[Token(Token = "0x600025D")]
		[Address(Slot = "5")]
		string ToString(RegistryKey rkey);

		// Token: 0x0600025E RID: 606
		[Token(Token = "0x600025E")]
		[Address(Slot = "6")]
		IntPtr GetHandle(RegistryKey key);
	}
}

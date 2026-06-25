using System;
using System.Runtime.InteropServices;
using System.Text;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x0200006C RID: 108
	[Token(Token = "0x200006C")]
	internal class Win32RegistryApi : IRegistryApi
	{
		// Token: 0x060002A4 RID: 676
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x8ADF10", Offset = "0x8AD310", VA = "0x108ADF10")]
		private static extern int RegCloseKey(IntPtr keyHandle);

		// Token: 0x060002A5 RID: 677
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x8AE030", Offset = "0x8AD430", VA = "0x108AE030")]
		private static extern int RegFlushKey(IntPtr keyHandle);

		// Token: 0x060002A6 RID: 678
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x8AE090", Offset = "0x8AD490", VA = "0x108AE090")]
		private static extern int RegOpenKeyEx(IntPtr keyBase, string keyName, IntPtr reserved, int access, out IntPtr keyHandle);

		// Token: 0x060002A7 RID: 679
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x8ADF70", Offset = "0x8AD370", VA = "0x108ADF70")]
		internal unsafe static extern int RegEnumKeyEx(IntPtr keyHandle, int dwIndex, char* lpName, ref int lpcbName, int[] lpReserved, [Out] StringBuilder lpClass, int[] lpcbClass, long[] lpftLastWriteTime);

		// Token: 0x060002A8 RID: 680
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x8AE3D0", Offset = "0x8AD7D0", VA = "0x108AE3D0")]
		private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, IntPtr zero, ref int dataSize);

		// Token: 0x060002A9 RID: 681
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x8AE200", Offset = "0x8AD600", VA = "0x108AE200")]
		private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, [Out] byte[] data, ref int dataSize);

		// Token: 0x060002AA RID: 682
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x8AE2D0", Offset = "0x8AD6D0", VA = "0x108AE2D0")]
		private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, ref int data, ref int dataSize);

		// Token: 0x060002AB RID: 683
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x8AE350", Offset = "0x8AD750", VA = "0x108AE350")]
		private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, ref long data, ref int dataSize);

		// Token: 0x060002AC RID: 684
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x8AE110", Offset = "0x8AD510", VA = "0x108AE110")]
		internal static extern int RegQueryInfoKey(IntPtr hKey, [Out] StringBuilder lpClass, int[] lpcbClass, IntPtr lpReserved_MustBeZero, ref int lpcSubKeys, int[] lpcbMaxSubKeyLen, int[] lpcbMaxClassLen, ref int lpcValues, int[] lpcbMaxValueNameLen, int[] lpcbMaxValueLen, int[] lpcbSecurityDescriptor, int[] lpftLastWriteTime);

		// Token: 0x060002AD RID: 685 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x8AD5B0", Offset = "0x8AC9B0", VA = "0x108AD5B0", Slot = "10")]
		public IntPtr GetHandle(RegistryKey key)
		{
			return 0;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0x8ADD30", Offset = "0x8AD130", VA = "0x108ADD30")]
		private static bool IsHandleValid(RegistryKey key)
		{
			return default(bool);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x8AD910", Offset = "0x8ACD10", VA = "0x108AD910", Slot = "7")]
		public object GetValue(RegistryKey rkey, string name, object defaultValue, RegistryValueOptions options)
		{
			return null;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0x8AD450", Offset = "0x8AC850", VA = "0x108AD450")]
		private int GetBinaryValue(RegistryKey rkey, string name, RegistryValueKind type, out byte[] data, int size)
		{
			return 0;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x8AE450", Offset = "0x8AD850", VA = "0x108AE450", Slot = "11")]
		public int SubKeyCount(RegistryKey rkey)
		{
			return 0;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0x8ADD50", Offset = "0x8AD150", VA = "0x108ADD50", Slot = "4")]
		public RegistryKey OpenSubKey(RegistryKey rkey, string keyName, bool writable)
		{
			return null;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x8AD240", Offset = "0x8AC640", VA = "0x108AD240", Slot = "5")]
		public void Flush(RegistryKey rkey)
		{
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0x8ACFB0", Offset = "0x8AC3B0", VA = "0x108ACFB0", Slot = "6")]
		public void Close(RegistryKey rkey)
		{
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x8AD610", Offset = "0x8ACA10", VA = "0x108AD610", Slot = "8")]
		public string[] GetSubKeyNames(RegistryKey rkey)
		{
			return null;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x8AD300", Offset = "0x8AC700", VA = "0x108AD300")]
		private void GenerateException(int errorCode)
		{
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x8ACE80", Offset = "0x8AC280", VA = "0x108ACE80", Slot = "9")]
		public string ToString(RegistryKey rkey)
		{
			return null;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x8AD1F0", Offset = "0x8AC5F0", VA = "0x108AD1F0")]
		internal static string CombineName(RegistryKey rkey, string localName)
		{
			return null;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x8AE590", Offset = "0x8AD990", VA = "0x108AE590")]
		public Win32RegistryApi()
		{
		}

		// Token: 0x040001AE RID: 430
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001AE")]
		private readonly int NativeBytesPerCharacter;
	}
}

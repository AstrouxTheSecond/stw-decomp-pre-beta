using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	internal class CFObject : IDisposable
	{
		// Token: 0x060000C5 RID: 197
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x5D4610", Offset = "0x5D3A10", VA = "0x105D4610")]
		public static extern IntPtr dlopen(string path, int mode);

		// Token: 0x060000C6 RID: 198
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x5D46A0", Offset = "0x5D3AA0", VA = "0x105D46A0")]
		private static extern IntPtr dlsym(IntPtr handle, string symbol);

		// Token: 0x060000C7 RID: 199
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x5D45B0", Offset = "0x5D39B0", VA = "0x105D45B0")]
		public static extern void dlclose(IntPtr handle);

		// Token: 0x060000C8 RID: 200 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x5D4460", Offset = "0x5D3860", VA = "0x105D4460")]
		public static IntPtr GetIndirect(IntPtr handle, string symbol)
		{
			return 0;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x5D43E0", Offset = "0x5D37E0", VA = "0x105D43E0")]
		public static IntPtr GetCFObjectHandle(IntPtr handle, string symbol)
		{
			return 0;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x5D4530", Offset = "0x5D3930", VA = "0x105D4530")]
		public CFObject(IntPtr handle, bool own)
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x42E820", Offset = "0x42DC20", VA = "0x1042E820", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000022C8 File Offset: 0x000004C8
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000C")]
		public IntPtr Handle
		{
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000CD")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x060000CE RID: 206
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x5D4270", Offset = "0x5D3670", VA = "0x105D4270")]
		internal static extern IntPtr CFRetain(IntPtr handle);

		// Token: 0x060000CF RID: 207 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x5D44D0", Offset = "0x5D38D0", VA = "0x105D44D0")]
		private void Retain()
		{
		}

		// Token: 0x060000D0 RID: 208
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x5D4210", Offset = "0x5D3610", VA = "0x105D4210")]
		internal static extern void CFRelease(IntPtr handle);

		// Token: 0x060000D1 RID: 209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x5D4470", Offset = "0x5D3870", VA = "0x105D4470")]
		private void Release()
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x5D4340", Offset = "0x5D3740", VA = "0x105D4340", Slot = "6")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x5D42D0", Offset = "0x5D36D0", VA = "0x105D42D0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000069")]
		[CompilerGenerated]
		private IntPtr <Handle>k__BackingField;
	}
}

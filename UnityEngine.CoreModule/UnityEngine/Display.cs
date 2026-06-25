using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000045 RID: 69
	[Token(Token = "0x2000045")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x488D0", Offset = "0x47CD0")]
	public class Display
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000165")]
		[Address(RVA = "0xA92830", Offset = "0xA91C30", VA = "0x10A92830")]
		internal Display()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal Display(IntPtr nativeDisplay)
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x17000059")]
		public int renderingWidth
		{
			[Token(Token = "0x6000167")]
			[Address(RVA = "0xA92940", Offset = "0xA91D40", VA = "0x10A92940")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[Token(Token = "0x1700005A")]
		public int renderingHeight
		{
			[Token(Token = "0x6000168")]
			[Address(RVA = "0xA928B0", Offset = "0xA91CB0", VA = "0x10A928B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x1700005B")]
		public int systemWidth
		{
			[Token(Token = "0x6000169")]
			[Address(RVA = "0xA92A60", Offset = "0xA91E60", VA = "0x10A92A60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x1700005C")]
		public int systemHeight
		{
			[Token(Token = "0x600016A")]
			[Address(RVA = "0xA929D0", Offset = "0xA91DD0", VA = "0x10A929D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x600016B")]
		[Address(RVA = "0xA92660", Offset = "0xA91A60", VA = "0x10A92660")]
		public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates)
		{
			return default(Vector3);
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700005D")]
		public static Display main
		{
			[Token(Token = "0x600016C")]
			[Address(RVA = "0xA92860", Offset = "0xA91C60", VA = "0x10A92860")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016D")]
		[Address(RVA = "0xA924C0", Offset = "0xA918C0", VA = "0x10A924C0")]
		[RequiredByNativeCode]
		private static void RecreateDisplayList(IntPtr[] nativeDisplay)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016E")]
		[Address(RVA = "0xA92280", Offset = "0xA91680", VA = "0x10A92280")]
		[RequiredByNativeCode]
		private static void FireDisplaysUpdated()
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016F")]
		[Address(RVA = "0xA92490", Offset = "0xA91890", VA = "0x10A92490")]
		[FreeFunction]
		private static void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h)
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000170")]
		[Address(RVA = "0xA92460", Offset = "0xA91860", VA = "0x10A92460")]
		[FreeFunction]
		private static void GetRenderingExtImpl(IntPtr nativeDisplay, out int w, out int h)
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x6000171")]
		[Address(RVA = "0xA92620", Offset = "0xA91A20", VA = "0x10A92620")]
		[FreeFunction]
		private static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry)
		{
			return 0;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000172")]
		[Address(RVA = "0xA92740", Offset = "0xA91B40", VA = "0x10A92740")]
		static Display()
		{
		}

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000095")]
		internal IntPtr nativeDisplay;

		// Token: 0x04000096 RID: 150
		[Token(Token = "0x4000096")]
		public static Display[] displays;

		// Token: 0x04000097 RID: 151
		[Token(Token = "0x4000097")]
		private static Display _mainDisplay;

		// Token: 0x04000098 RID: 152
		[Token(Token = "0x4000098")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Display.DisplaysUpdatedDelegate onDisplaysUpdated;

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000174 RID: 372
		[Token(Token = "0x2000046")]
		public delegate void DisplaysUpdatedDelegate();
	}
}

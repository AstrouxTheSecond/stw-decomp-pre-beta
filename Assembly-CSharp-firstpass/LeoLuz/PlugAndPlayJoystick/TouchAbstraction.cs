using System;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000004")]
	public class TouchAbstraction
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000248C File Offset: 0x0000068C
		[Token(Token = "0x1700001D")]
		public static int TouchCont
		{
			[Token(Token = "0x6000049")]
			[Address(RVA = "0x1041090", Offset = "0x1040490", VA = "0x11041090")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x1040F30", Offset = "0x1040330", VA = "0x11040F30")]
		public static Touch GetTouch(int id)
		{
			return default(Touch);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000024BC File Offset: 0x000006BC
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x1040F30", Offset = "0x1040330", VA = "0x11040F30")]
		public static Touch GetTouchByFingerID(int fingerID)
		{
			return default(Touch);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000024D4 File Offset: 0x000006D4
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x1040F80", Offset = "0x1040380", VA = "0x11040F80")]
		public static Touch MakefakeTouchOnPc()
		{
			return default(Touch);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TouchAbstraction()
		{
		}
	}
}

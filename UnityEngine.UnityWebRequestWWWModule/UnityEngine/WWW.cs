using System;
using Cpp2IlInjected;
using UnityEngine.Networking;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Obsolete]
	public class WWW : CustomYieldInstruction, IDisposable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1072810", Offset = "0x1071C10", VA = "0x11072810")]
		public WWW(string url)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x17000001")]
		public bool isDone
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1072850", Offset = "0x1071C50", VA = "0x11072850")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000002")]
		public string text
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x10728B0", Offset = "0x1071CB0", VA = "0x110728B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1072640", Offset = "0x1071A40", VA = "0x11072640")]
		private Texture2D CreateTextureFromDownloadedData(bool markNonReadable)
		{
			return null;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000003")]
		public Texture2D texture
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1072930", Offset = "0x1071D30", VA = "0x11072930")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000004")]
		public string url
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1072A00", Offset = "0x1071E00", VA = "0x11072A00")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x17000005")]
		public override bool keepWaiting
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x1072880", Offset = "0x1071C80", VA = "0x11072880", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1072710", Offset = "0x1071B10", VA = "0x11072710", Slot = "8")]
		public void Dispose()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1072740", Offset = "0x1071B40", VA = "0x11072740")]
		private bool WaitUntilDoneIfPossible()
		{
			return default(bool);
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		private UnityWebRequest _uwr;
	}
}

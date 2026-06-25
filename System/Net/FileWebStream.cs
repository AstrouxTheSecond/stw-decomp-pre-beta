using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001AA RID: 426
	[Token(Token = "0x20001AA")]
	internal sealed class FileWebStream : FileStream, ICloseEx
	{
		// Token: 0x0600093A RID: 2362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093A")]
		[Address(RVA = "0x608F40", Offset = "0x608340", VA = "0x10608F40")]
		public FileWebStream(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing)
		{
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093B")]
		[Address(RVA = "0x608ED0", Offset = "0x6082D0", VA = "0x10608ED0")]
		public FileWebStream(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing, int length, bool async)
		{
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093C")]
		[Address(RVA = "0x608A20", Offset = "0x607E20", VA = "0x10608A20", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093D")]
		[Address(RVA = "0x608D90", Offset = "0x608190", VA = "0x10608D90", Slot = "32")]
		void ICloseEx.CloseEx(CloseExState closeState)
		{
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000053E8 File Offset: 0x000035E8
		[Token(Token = "0x600093E")]
		[Address(RVA = "0x608CA0", Offset = "0x6080A0", VA = "0x10608CA0", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093F")]
		[Address(RVA = "0x608DE0", Offset = "0x6081E0", VA = "0x10608DE0", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000940")]
		[Address(RVA = "0x6087C0", Offset = "0x607BC0", VA = "0x106087C0", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00005400 File Offset: 0x00003600
		[Token(Token = "0x6000941")]
		[Address(RVA = "0x608AE0", Offset = "0x607EE0", VA = "0x10608AE0", Slot = "20")]
		public override int EndRead(IAsyncResult ar)
		{
			return 0;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000942")]
		[Address(RVA = "0x6088B0", Offset = "0x607CB0", VA = "0x106088B0", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000943")]
		[Address(RVA = "0x608BC0", Offset = "0x607FC0", VA = "0x10608BC0", Slot = "23")]
		public override void EndWrite(IAsyncResult ar)
		{
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000944")]
		[Address(RVA = "0x6089A0", Offset = "0x607DA0", VA = "0x106089A0")]
		private void CheckError()
		{
		}

		// Token: 0x04000676 RID: 1654
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000676")]
		private FileWebRequest m_request;
	}
}

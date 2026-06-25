using System;
using System.Runtime.InteropServices;
using System.Text;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Networking
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C8A0", Offset = "0x3BCA0")]
	[StructLayout(0)]
	public class DownloadHandler : IDisposable
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x104F4F0", Offset = "0x104E8F0", VA = "0x1104F4F0")]
		[NativeMethod]
		private void Release()
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		[VisibleToOtherModules]
		internal DownloadHandler()
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x104F0B0", Offset = "0x104E4B0", VA = "0x1104F0B0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x104F040", Offset = "0x104E440", VA = "0x1104F040", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		public byte[] data
		{
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x37F3E0", Offset = "0x37E7E0", VA = "0x1037F3E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000016")]
		public string text
		{
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		protected virtual byte[] GetData()
		{
			return null;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x104F460", Offset = "0x104E860", VA = "0x1104F460", Slot = "6")]
		protected virtual string GetText()
		{
			return null;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x104F190", Offset = "0x104E590", VA = "0x1104F190")]
		private Encoding GetTextEncoder()
		{
			return null;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x104F160", Offset = "0x104E560", VA = "0x1104F160")]
		private string GetContentType()
		{
			return null;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x385990", Offset = "0x384D90", VA = "0x10385990", Slot = "7")]
		[RequiredByNativeCode]
		protected virtual void ReceiveContentLengthHeader(ulong contentLength)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		[Obsolete]
		protected virtual void ReceiveContentLength(int contentLength)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x104EFA0", Offset = "0x104E3A0", VA = "0x1104EFA0")]
		[VisibleToOtherModules]
		[NativeThrows]
		internal static byte[] InternalGetByteArray(DownloadHandler dh)
		{
			return null;
		}

		// Token: 0x04000039 RID: 57
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000039")]
		[VisibleToOtherModules]
		[NonSerialized]
		internal IntPtr m_Ptr;
	}
}

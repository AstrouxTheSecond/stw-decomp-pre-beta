using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x02000114 RID: 276
	[Token(Token = "0x2000114")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x23760", Offset = "0x22B60")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x23760", Offset = "0x22B60")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x23760", Offset = "0x22B60")]
	public sealed class PhotoCaptureFrame : IDisposable
	{
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00005FB8 File Offset: 0x000041B8
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000189")]
		public int dataLength
		{
			[Token(Token = "0x600072F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000730")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700018A RID: 394
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018A")]
		private bool hasLocationData
		{
			[Token(Token = "0x6000731")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700018B RID: 395
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018B")]
		private CapturePixelFormat pixelFormat
		{
			[Token(Token = "0x6000732")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00005FD0 File Offset: 0x000041D0
		[Token(Token = "0x6000733")]
		[Address(RVA = "0xCA13A0", Offset = "0xCA07A0", VA = "0x10CA13A0")]
		[ThreadAndSerializationSafe]
		private int GetDataLength()
		{
			return 0;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00005FE8 File Offset: 0x000041E8
		[Token(Token = "0x6000734")]
		[Address(RVA = "0xCA13D0", Offset = "0xCA07D0", VA = "0x10CA13D0")]
		[ThreadAndSerializationSafe]
		private bool GetHasLocationData()
		{
			return default(bool);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00006000 File Offset: 0x00004200
		[Token(Token = "0x6000735")]
		[Address(RVA = "0xCA1370", Offset = "0xCA0770", VA = "0x10CA1370")]
		[ThreadAndSerializationSafe]
		private CapturePixelFormat GetCapturePixelFormat()
		{
			return CapturePixelFormat.BGRA32;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000736")]
		[Address(RVA = "0xCA1400", Offset = "0xCA0800", VA = "0x10CA1400")]
		internal PhotoCaptureFrame(IntPtr nativePtr)
		{
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000737")]
		[Address(RVA = "0xCA1190", Offset = "0xCA0590", VA = "0x10CA1190")]
		private void Cleanup()
		{
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000738")]
		[Address(RVA = "0xCA1230", Offset = "0xCA0630", VA = "0x10CA1230")]
		[ThreadAndSerializationSafe]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x23A20", Offset = "0x22E20")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x23A20", Offset = "0x22E20")]
		private void Dispose_Internal()
		{
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000739")]
		[Address(RVA = "0xCA1260", Offset = "0xCA0660", VA = "0x10CA1260", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073A")]
		[Address(RVA = "0xCA12C0", Offset = "0xCA06C0", VA = "0x10CA12C0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x04000429 RID: 1065
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000429")]
		private IntPtr m_NativePtr;

		// Token: 0x0400042A RID: 1066
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400042A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <dataLength>k__BackingField;

		// Token: 0x0400042B RID: 1067
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400042B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <hasLocationData>k__BackingField;

		// Token: 0x0400042C RID: 1068
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400042C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private CapturePixelFormat <pixelFormat>k__BackingField;
	}
}

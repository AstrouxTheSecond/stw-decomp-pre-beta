using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.CountersData
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[Serializable]
	public class DeviceInfoCounterData : StaticCounterData
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x06000094 RID: 148 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001E")]
		public bool Platform
		{
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000094")]
			[Address(RVA = "0xE97B60", Offset = "0xE96F60", VA = "0x10E97B60")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002354 File Offset: 0x00000554
		// (set) Token: 0x06000096 RID: 150 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001F")]
		public bool CpuModel
		{
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x773310", Offset = "0x772710", VA = "0x10773310")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000096")]
			[Address(RVA = "0xE97920", Offset = "0xE96D20", VA = "0x10E97920")]
			set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000236C File Offset: 0x0000056C
		// (set) Token: 0x06000098 RID: 152 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000020")]
		public bool CpuModelNewLine
		{
			[Token(Token = "0x6000097")]
			[Address(RVA = "0x394060", Offset = "0x393460", VA = "0x10394060")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000098")]
			[Address(RVA = "0xE978E0", Offset = "0xE96CE0", VA = "0x10E978E0")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002384 File Offset: 0x00000584
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000021")]
		public bool GpuModel
		{
			[Token(Token = "0x6000099")]
			[Address(RVA = "0x394050", Offset = "0x393450", VA = "0x10394050")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600009A")]
			[Address(RVA = "0xE97AA0", Offset = "0xE96EA0", VA = "0x10E97AA0")]
			set
			{
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000022")]
		public bool GpuModelNewLine
		{
			[Token(Token = "0x600009B")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600009C")]
			[Address(RVA = "0xE97A60", Offset = "0xE96E60", VA = "0x10E97A60")]
			set
			{
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000023")]
		public bool GpuApi
		{
			[Token(Token = "0x600009D")]
			[Address(RVA = "0x1EF4C0", Offset = "0x1EE8C0", VA = "0x101EF4C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600009E")]
			[Address(RVA = "0xE97A20", Offset = "0xE96E20", VA = "0x10E97A20")]
			set
			{
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000023CC File Offset: 0x000005CC
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000024")]
		public bool GpuApiNewLine
		{
			[Token(Token = "0x600009F")]
			[Address(RVA = "0x1F1F10", Offset = "0x1F1310", VA = "0x101F1F10")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A0")]
			[Address(RVA = "0xE979E0", Offset = "0xE96DE0", VA = "0x10E979E0")]
			set
			{
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000025")]
		public bool GpuSpec
		{
			[Token(Token = "0x60000A1")]
			[Address(RVA = "0x91F440", Offset = "0x91E840", VA = "0x1091F440")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A2")]
			[Address(RVA = "0xE97B20", Offset = "0xE96F20", VA = "0x10E97B20")]
			set
			{
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000023FC File Offset: 0x000005FC
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000026")]
		public bool GpuSpecNewLine
		{
			[Token(Token = "0x60000A3")]
			[Address(RVA = "0x37B3A0", Offset = "0x37A7A0", VA = "0x1037B3A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A4")]
			[Address(RVA = "0xE97AE0", Offset = "0xE96EE0", VA = "0x10E97AE0")]
			set
			{
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002414 File Offset: 0x00000614
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000027")]
		public bool RamSize
		{
			[Token(Token = "0x60000A5")]
			[Address(RVA = "0x689170", Offset = "0x688570", VA = "0x10689170")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A6")]
			[Address(RVA = "0xE97BE0", Offset = "0xE96FE0", VA = "0x10E97BE0")]
			set
			{
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000242C File Offset: 0x0000062C
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000028")]
		public bool RamSizeNewLine
		{
			[Token(Token = "0x60000A7")]
			[Address(RVA = "0x802A50", Offset = "0x801E50", VA = "0x10802A50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A8")]
			[Address(RVA = "0xE97BA0", Offset = "0xE96FA0", VA = "0x10E97BA0")]
			set
			{
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002444 File Offset: 0x00000644
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000029")]
		public bool ScreenData
		{
			[Token(Token = "0x60000A9")]
			[Address(RVA = "0x802A40", Offset = "0x801E40", VA = "0x10802A40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000AA")]
			[Address(RVA = "0xE97C60", Offset = "0xE97060", VA = "0x10E97C60")]
			set
			{
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000245C File Offset: 0x0000065C
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002A")]
		public bool ScreenDataNewLine
		{
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000AC")]
			[Address(RVA = "0xE97C20", Offset = "0xE97020", VA = "0x10E97C20")]
			set
			{
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002474 File Offset: 0x00000674
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002B")]
		public bool DeviceModel
		{
			[Token(Token = "0x60000AD")]
			[Address(RVA = "0x802A60", Offset = "0x801E60", VA = "0x10802A60")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000AE")]
			[Address(RVA = "0xE979A0", Offset = "0xE96DA0", VA = "0x10E979A0")]
			set
			{
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000248C File Offset: 0x0000068C
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002C")]
		public bool DeviceModelNewLine
		{
			[Token(Token = "0x60000AF")]
			[Address(RVA = "0xC01C80", Offset = "0xC01080", VA = "0x10C01C80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000B0")]
			[Address(RVA = "0xE97960", Offset = "0xE96D60", VA = "0x10E97960")]
			set
			{
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000021B6 File Offset: 0x000003B6
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002D")]
		public string LastValue
		{
			[Token(Token = "0x60000B1")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60000B2")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0xE97860", Offset = "0xE96C60", VA = "0x10E97860")]
		internal DeviceInfoCounterData()
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0xE96FB0", Offset = "0xE963B0", VA = "0x10E96FB0", Slot = "5")]
		internal override void UpdateValue(bool force)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0xE96F80", Offset = "0xE96380", VA = "0x10E96F80", Slot = "11")]
		protected override bool HasData()
		{
			return default(bool);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0xE96F20", Offset = "0xE96320", VA = "0x10E96F20", Slot = "12")]
		protected override void CacheCurrentColor()
		{
		}

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x3DDD3DBE")]
		[Token(Token = "0x400006B")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42170", Offset = "0x41570")]
		private bool platform;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x3E1B3DFC")]
		[Token(Token = "0x400006C")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42270", Offset = "0x41670")]
		private bool cpuModel;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x3E593E3A")]
		[Token(Token = "0x400006D")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x423D0", Offset = "0x417D0")]
		private bool cpuModelNewLine;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x3E973E78")]
		[Token(Token = "0x400006E")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42510", Offset = "0x41910")]
		private bool gpuModel;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x3ED53EB6")]
		[Token(Token = "0x400006F")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x425E0", Offset = "0x419E0")]
		private bool gpuModelNewLine;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x3F133EF4")]
		[Token(Token = "0x4000070")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42680", Offset = "0x41A80")]
		private bool gpuApi;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x3F513F32")]
		[Token(Token = "0x4000071")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x426F0", Offset = "0x41AF0")]
		private bool gpuApiNewLine;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x3F8F3F70")]
		[Token(Token = "0x4000072")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x427F0", Offset = "0x41BF0")]
		private bool gpuSpec;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0x3FCD3FAE")]
		[Token(Token = "0x4000073")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42890", Offset = "0x41C90")]
		private bool gpuSpecNewLine;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0x3FEC")]
		[Token(Token = "0x4000074")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42BA0", Offset = "0x41FA0")]
		private bool ramSize;

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x3000")]
		[Token(Token = "0x4000075")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42D20", Offset = "0x42120")]
		private bool ramSizeNewLine;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x4000076")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x42E20", Offset = "0x42220")]
		private bool screenData;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0x302A300B")]
		[Token(Token = "0x4000077")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x430A0", Offset = "0x424A0")]
		private bool screenDataNewLine;

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0x30653049")]
		[Token(Token = "0x4000078")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43150", Offset = "0x42550")]
		private bool deviceModel;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0x30A63087")]
		[Token(Token = "0x4000079")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43190", Offset = "0x42590")]
		private bool deviceModelNewLine;

		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x30E430C5")]
		[Token(Token = "0x400007A")]
		[CompilerGenerated]
		private string <LastValue>k__BackingField;
	}
}

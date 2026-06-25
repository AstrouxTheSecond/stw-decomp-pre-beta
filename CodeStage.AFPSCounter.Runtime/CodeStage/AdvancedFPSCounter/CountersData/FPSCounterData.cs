using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.CountersData
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	[Serializable]
	public class FPSCounterData : UpdatableCounterData
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000B7 RID: 183 RVA: 0x0000207E File Offset: 0x0000027E
		// (remove) Token: 0x060000B8 RID: 184 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x14000001")]
		public event Action<FPSLevel> OnFPSLevelChange
		{
			[Token(Token = "0x60000B7")]
			[Address(RVA = "0xE9A890", Offset = "0xE99C90", VA = "0x10E9A890")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60000B8")]
			[Address(RVA = "0xE9A9F0", Offset = "0xE99DF0", VA = "0x10E9A9F0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000024BC File Offset: 0x000006BC
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002E")]
		public bool RealtimeFPS
		{
			[Token(Token = "0x60000B9")]
			[Address(RVA = "0x8EDA50", Offset = "0x8ECE50", VA = "0x108EDA50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000BA")]
			[Address(RVA = "0xE9AFC0", Offset = "0xE9A3C0", VA = "0x10E9AFC0")]
			set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000024D4 File Offset: 0x000006D4
		// (set) Token: 0x060000BC RID: 188 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002F")]
		public bool Milliseconds
		{
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0x8EDA40", Offset = "0x8ECE40", VA = "0x108EDA40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0xE9AE10", Offset = "0xE9A210", VA = "0x10E9AE10")]
			set
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000024EC File Offset: 0x000006EC
		// (set) Token: 0x060000BE RID: 190 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000030")]
		public bool Average
		{
			[Token(Token = "0x60000BD")]
			[Address(RVA = "0x8ED9C0", Offset = "0x8ECDC0", VA = "0x108ED9C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000BE")]
			[Address(RVA = "0xE9AB50", Offset = "0xE99F50", VA = "0x10E9AB50")]
			set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00002504 File Offset: 0x00000704
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000031")]
		public bool AverageMilliseconds
		{
			[Token(Token = "0x60000BF")]
			[Address(RVA = "0xE9A910", Offset = "0xE99D10", VA = "0x10E9A910")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000C0")]
			[Address(RVA = "0xE9AA70", Offset = "0xE99E70", VA = "0x10E9AA70")]
			set
			{
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x0000251C File Offset: 0x0000071C
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000032")]
		public bool AverageNewLine
		{
			[Token(Token = "0x60000C1")]
			[Address(RVA = "0x1A24D0", Offset = "0x1A18D0", VA = "0x101A24D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000C2")]
			[Address(RVA = "0xE9AAC0", Offset = "0xE99EC0", VA = "0x10E9AAC0")]
			set
			{
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002534 File Offset: 0x00000734
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000033")]
		public int AverageSamples
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000C4")]
			[Address(RVA = "0xE9AB00", Offset = "0xE99F00", VA = "0x10E9AB00")]
			set
			{
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000254C File Offset: 0x0000074C
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000034")]
		public bool MinMax
		{
			[Token(Token = "0x60000C5")]
			[Address(RVA = "0xE9A9C0", Offset = "0xE99DC0", VA = "0x10E9A9C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000C6")]
			[Address(RVA = "0xE9AF70", Offset = "0xE9A370", VA = "0x10E9AF70")]
			set
			{
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002564 File Offset: 0x00000764
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000035")]
		public bool MinMaxMilliseconds
		{
			[Token(Token = "0x60000C7")]
			[Address(RVA = "0xE9A990", Offset = "0xE99D90", VA = "0x10E9A990")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000C8")]
			[Address(RVA = "0xE9AE60", Offset = "0xE9A260", VA = "0x10E9AE60")]
			set
			{
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000257C File Offset: 0x0000077C
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000036")]
		public bool MinMaxNewLine
		{
			[Token(Token = "0x60000C9")]
			[Address(RVA = "0xE9A9A0", Offset = "0xE99DA0", VA = "0x10E9A9A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000CA")]
			[Address(RVA = "0xE9AEF0", Offset = "0xE9A2F0", VA = "0x10E9AEF0")]
			set
			{
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002594 File Offset: 0x00000794
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000037")]
		public bool MinMaxTwoLines
		{
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0xE9A9B0", Offset = "0xE99DB0", VA = "0x10E9A9B0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0xE9AF30", Offset = "0xE9A330", VA = "0x10E9AF30")]
			set
			{
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000025AC File Offset: 0x000007AC
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000038")]
		public bool Render
		{
			[Token(Token = "0x60000CD")]
			[Address(RVA = "0x1A2500", Offset = "0x1A1900", VA = "0x101A2500")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000CE")]
			[Address(RVA = "0xE9B0A0", Offset = "0xE9A4A0", VA = "0x10E9B0A0")]
			set
			{
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000025C4 File Offset: 0x000007C4
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000039")]
		public bool RenderNewLine
		{
			[Token(Token = "0x60000CF")]
			[Address(RVA = "0xE9A9E0", Offset = "0xE99DE0", VA = "0x10E9A9E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000D0")]
			[Address(RVA = "0xE9B060", Offset = "0xE9A460", VA = "0x10E9B060")]
			set
			{
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000025DC File Offset: 0x000007DC
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700003A")]
		public bool RenderAutoAdd
		{
			[Token(Token = "0x60000D1")]
			[Address(RVA = "0xE9A9D0", Offset = "0xE99DD0", VA = "0x10E9A9D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000D2")]
			[Address(RVA = "0xE9B010", Offset = "0xE9A410", VA = "0x10E9B010")]
			set
			{
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000025F4 File Offset: 0x000007F4
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700003B")]
		public Color ColorWarning
		{
			[Token(Token = "0x60000D3")]
			[Address(RVA = "0x1A24E0", Offset = "0x1A18E0", VA = "0x101A24E0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60000D4")]
			[Address(RVA = "0xE9AC80", Offset = "0xE9A080", VA = "0x10E9AC80")]
			set
			{
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000260C File Offset: 0x0000080C
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700003C")]
		public Color ColorCritical
		{
			[Token(Token = "0x60000D5")]
			[Address(RVA = "0xE9A920", Offset = "0xE99D20", VA = "0x10E9A920")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60000D6")]
			[Address(RVA = "0xE9ABA0", Offset = "0xE99FA0", VA = "0x10E9ABA0")]
			set
			{
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00002624 File Offset: 0x00000824
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700003D")]
		public Color ColorRender
		{
			[Token(Token = "0x60000D7")]
			[Address(RVA = "0xE9A940", Offset = "0xE99D40", VA = "0x10E9A940")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60000D8")]
			[Address(RVA = "0xE9AC10", Offset = "0xE9A010", VA = "0x10E9AC10")]
			set
			{
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000263C File Offset: 0x0000083C
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700003E")]
		public int LastValue
		{
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x1A2480", Offset = "0x1A1880", VA = "0x101A2480")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000DA")]
			[Address(RVA = "0xE9ADF0", Offset = "0xE9A1F0", VA = "0x10E9ADF0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00002654 File Offset: 0x00000854
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700003F")]
		public float LastMillisecondsValue
		{
			[Token(Token = "0x60000DB")]
			[Address(RVA = "0xE9A970", Offset = "0xE99D70", VA = "0x10E9A970")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60000DC")]
			[Address(RVA = "0xE9AD70", Offset = "0xE9A170", VA = "0x10E9AD70")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000266C File Offset: 0x0000086C
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000040")]
		public float LastRenderValue
		{
			[Token(Token = "0x60000DD")]
			[Address(RVA = "0xE9A980", Offset = "0xE99D80", VA = "0x10E9A980")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60000DE")]
			[Address(RVA = "0xE9ADD0", Offset = "0xE9A1D0", VA = "0x10E9ADD0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00002684 File Offset: 0x00000884
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000041")]
		public int LastAverageValue
		{
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0x210AF0", Offset = "0x20FEF0", VA = "0x10210AF0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000E0")]
			[Address(RVA = "0x49BE40", Offset = "0x49B240", VA = "0x1049BE40")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000269C File Offset: 0x0000089C
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000042")]
		public float LastAverageMillisecondsValue
		{
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0x1A1FD0", Offset = "0x1A13D0", VA = "0x101A1FD0")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60000E2")]
			[Address(RVA = "0xE9AD10", Offset = "0xE9A110", VA = "0x10E9AD10")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000026B4 File Offset: 0x000008B4
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000043")]
		public int LastMinimumValue
		{
			[Token(Token = "0x60000E3")]
			[Address(RVA = "0x342430", Offset = "0x341830", VA = "0x10342430")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000E4")]
			[Address(RVA = "0xE9ADB0", Offset = "0xE9A1B0", VA = "0x10E9ADB0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000026CC File Offset: 0x000008CC
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000044")]
		public int LastMaximumValue
		{
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0x37B4C0", Offset = "0x37A8C0", VA = "0x1037B4C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000E6")]
			[Address(RVA = "0xE9AD50", Offset = "0xE9A150", VA = "0x10E9AD50")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000026E4 File Offset: 0x000008E4
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000045")]
		public float LastMinMillisecondsValue
		{
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x1A1F40", Offset = "0x1A1340", VA = "0x101A1F40")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60000E8")]
			[Address(RVA = "0xE9AD90", Offset = "0xE9A190", VA = "0x10E9AD90")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000026FC File Offset: 0x000008FC
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000046")]
		public float LastMaxMillisecondsValue
		{
			[Token(Token = "0x60000E9")]
			[Address(RVA = "0x1A1F50", Offset = "0x1A1350", VA = "0x101A1F50")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60000EA")]
			[Address(RVA = "0xE9AD30", Offset = "0xE9A130", VA = "0x10E9AD30")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00002714 File Offset: 0x00000914
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000047")]
		public FPSLevel CurrentFpsLevel
		{
			[Token(Token = "0x60000EB")]
			[Address(RVA = "0xE9A960", Offset = "0xE99D60", VA = "0x10E9A960")]
			[CompilerGenerated]
			get
			{
				return FPSLevel.Normal;
			}
			[Token(Token = "0x60000EC")]
			[Address(RVA = "0xE9ACF0", Offset = "0xE9A0F0", VA = "0x10E9ACF0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0xE9A720", Offset = "0xE99B20", VA = "0x10E9A720")]
		internal FPSCounterData()
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0xE99A70", Offset = "0xE98E70", VA = "0x10E99A70")]
		public void ResetAverage()
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0xE99AC0", Offset = "0xE98EC0", VA = "0x10E99AC0")]
		public void ResetMinMax()
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0xE99860", Offset = "0xE98C60", VA = "0x10E99860")]
		internal void OnLevelLoadedCallback()
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0xE995E0", Offset = "0xE989E0", VA = "0x10E995E0")]
		internal void AddRenderTime(float time)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0xE99D00", Offset = "0xE99100", VA = "0x10E99D00", Slot = "5")]
		internal override void UpdateValue(bool force)
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0xE998F0", Offset = "0xE98CF0", VA = "0x10E998F0", Slot = "9")]
		protected override void PerformActivationActions()
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0xE999B0", Offset = "0xE98DB0", VA = "0x10E999B0", Slot = "10")]
		protected override void PerformDeActivationActions()
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0xE99CB0", Offset = "0xE990B0", VA = "0x10E99CB0", Slot = "13")]
		protected override IEnumerator UpdateCounter()
		{
			return null;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000272C File Offset: 0x0000092C
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
		protected override bool HasData()
		{
			return default(bool);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0xE996D0", Offset = "0xE98AD0", VA = "0x10E996D0", Slot = "12")]
		protected override void CacheCurrentColor()
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0xE997B0", Offset = "0xE98BB0", VA = "0x10E997B0")]
		protected void CacheWarningColor()
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0xE99610", Offset = "0xE98A10", VA = "0x10E99610")]
		protected void CacheCriticalColor()
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0xE99B10", Offset = "0xE98F10", VA = "0x10E99B10")]
		private static void TryToAddRenderRecorder()
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0xE99BE0", Offset = "0xE98FE0", VA = "0x10E99BE0")]
		private static void TryToRemoveRenderRecorder()
		{
		}

		// Token: 0x0400007B RID: 123
		[Token(Token = "0x400007B")]
		private const string ColorTextStart = "<color=#{0}>";

		// Token: 0x0400007C RID: 124
		[Token(Token = "0x400007C")]
		private const string ColorTextEnd = "</color>";

		// Token: 0x0400007D RID: 125
		[Token(Token = "0x400007D")]
		private const string FPSTextStart = "<color=#{0}>FPS: ";

		// Token: 0x0400007E RID: 126
		[Token(Token = "0x400007E")]
		private const string MsTextStart = " <color=#{0}>[";

		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		private const string MsTextEnd = " MS]</color>";

		// Token: 0x04000080 RID: 128
		[Token(Token = "0x4000080")]
		private const string MinTextStart = "<color=#{0}>MIN: ";

		// Token: 0x04000081 RID: 129
		[Token(Token = "0x4000081")]
		private const string MaxTextStart = "<color=#{0}>MAX: ";

		// Token: 0x04000082 RID: 130
		[Token(Token = "0x4000082")]
		private const string AvgTextStart = "<color=#{0}>AVG: ";

		// Token: 0x04000083 RID: 131
		[Token(Token = "0x4000083")]
		private const string RenderTextStart = "<color=#{0}>REN: ";

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000084")]
		public int warningLevelValue;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000085")]
		public int criticalLevelValue;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000086")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43290", Offset = "0x42690")]
		public bool resetAverageOnNewScene;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x45")]
		[Token(Token = "0x4000087")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43320", Offset = "0x42720")]
		public bool resetMinMaxOnNewScene;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000088")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x433B0", Offset = "0x427B0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x433B0", Offset = "0x427B0")]
		public int minMaxIntervalsToSkip;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000089")]
		[CompilerGenerated]
		private Action<FPSLevel> OnFPSLevelChange;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400008A")]
		internal float newValue;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400008B")]
		private string colorCachedMs;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400008C")]
		private string colorCachedMin;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400008D")]
		private string colorCachedMax;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400008E")]
		private string colorCachedAvg;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400008F")]
		private string colorCachedRender;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000090")]
		private string colorWarningCached;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000091")]
		private string colorWarningCachedMs;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000092")]
		private string colorWarningCachedMin;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000093")]
		private string colorWarningCachedMax;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000094")]
		private string colorWarningCachedAvg;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000095")]
		private string colorCriticalCached;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000096")]
		private string colorCriticalCachedMs;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000097")]
		private string colorCriticalCachedMin;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000098")]
		private string colorCriticalCachedMax;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000099")]
		private string colorCriticalCachedAvg;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400009A")]
		private int currentAverageSamples;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x400009B")]
		private float currentAverageRaw;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400009C")]
		private int minMaxIntervalsSkipped;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400009D")]
		private float renderTimeBank;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400009E")]
		private int previousFrameCount;

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400009F")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43520", Offset = "0x42920")]
		private bool realtimeFPS;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A0")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x436A0", Offset = "0x42AA0")]
		private bool milliseconds;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A1")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43880", Offset = "0x42C80")]
		private bool average;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A2")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43990", Offset = "0x42D90")]
		private bool averageMilliseconds;

		// Token: 0x040000A3 RID: 163
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A3")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43AB0", Offset = "0x42EB0")]
		private bool averageNewLine;

		// Token: 0x040000A4 RID: 164
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40000A4")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43B20", Offset = "0x42F20")]
		[Attribute(Name = "RangeAttribute", RVA = "0x43B20", Offset = "0x42F20")]
		private int averageSamples;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40000A5")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43DD0", Offset = "0x431D0")]
		private bool minMax;

		// Token: 0x040000A6 RID: 166
		[FieldOffset(Offset = "0xB1")]
		[Token(Token = "0x40000A6")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43EA0", Offset = "0x432A0")]
		private bool minMaxMilliseconds;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(Offset = "0xB2")]
		[Token(Token = "0x40000A7")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x44060", Offset = "0x43460")]
		private bool minMaxNewLine;

		// Token: 0x040000A8 RID: 168
		[FieldOffset(Offset = "0xB3")]
		[Token(Token = "0x40000A8")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x442E0", Offset = "0x436E0")]
		private bool minMaxTwoLines;

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40000A9")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x443A0", Offset = "0x437A0")]
		private bool render;

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0xB5")]
		[Token(Token = "0x40000AA")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x45590", Offset = "0x44990")]
		private bool renderNewLine;

		// Token: 0x040000AB RID: 171
		[FieldOffset(Offset = "0xB6")]
		[Token(Token = "0x40000AB")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x455D0", Offset = "0x449D0")]
		private bool renderAutoAdd;

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40000AC")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x45870", Offset = "0x44C70")]
		private Color colorWarning;

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40000AD")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x458E0", Offset = "0x44CE0")]
		private Color colorCritical;

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x40000AE")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x45980", Offset = "0x44D80")]
		protected Color colorRender;

		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x40000AF")]
		[CompilerGenerated]
		private int <LastValue>k__BackingField;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x40000B0")]
		[CompilerGenerated]
		private float <LastMillisecondsValue>k__BackingField;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x40000B1")]
		[CompilerGenerated]
		private float <LastRenderValue>k__BackingField;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40000B2")]
		[CompilerGenerated]
		private int <LastAverageValue>k__BackingField;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x40000B3")]
		[CompilerGenerated]
		private float <LastAverageMillisecondsValue>k__BackingField;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x40000B4")]
		[CompilerGenerated]
		private int <LastMinimumValue>k__BackingField;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x40000B5")]
		[CompilerGenerated]
		private int <LastMaximumValue>k__BackingField;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x40000B6")]
		[CompilerGenerated]
		private float <LastMinMillisecondsValue>k__BackingField;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40000B7")]
		[CompilerGenerated]
		private float <LastMaxMillisecondsValue>k__BackingField;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x40000B8")]
		[CompilerGenerated]
		private FPSLevel <CurrentFpsLevel>k__BackingField;

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000012")]
		[CompilerGenerated]
		private sealed class <UpdateCounter>d__150 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060000FC RID: 252 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x6000115")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <UpdateCounter>d__150(int <>1__state)
			{
			}

			// Token: 0x060000FD RID: 253 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x6000116")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00002744 File Offset: 0x00000944
			[Token(Token = "0x6000117")]
			[Address(RVA = "0xE9BF50", Offset = "0xE9B350", VA = "0x10E9BF50", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000FF RID: 255 RVA: 0x000021B6 File Offset: 0x000003B6
			[Token(Token = "0x17000051")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000118")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000100 RID: 256 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x6000119")]
			[Address(RVA = "0xE9C050", Offset = "0xE9B450", VA = "0x10E9C050", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000101 RID: 257 RVA: 0x000021B6 File Offset: 0x000003B6
			[Token(Token = "0x17000052")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600011A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040000B9 RID: 185
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000C9")]
			private int <>1__state;

			// Token: 0x040000BA RID: 186
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000CA")]
			private object <>2__current;

			// Token: 0x040000BB RID: 187
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000CB")]
			public FPSCounterData <>4__this;

			// Token: 0x040000BC RID: 188
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000CC")]
			private float <previousUpdateTime>5__2;

			// Token: 0x040000BD RID: 189
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000CD")]
			private int <previousUpdateFrames>5__3;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CodeStage.AdvancedFPSCounter.CountersData;
using CodeStage.AdvancedFPSCounter.Labels;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CodeStage.AdvancedFPSCounter
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x3FC30", Offset = "0x3F030")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x3FC30", Offset = "0x3F030")]
	public class AFPSCounter : MonoBehaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public bool KeepAlive
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000002")]
		public OperationMode OperationMode
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x301A20", Offset = "0x300E20", VA = "0x10301A20")]
			get
			{
				return OperationMode.Disabled;
			}
			[Token(Token = "0x6000003")]
			[Address(RVA = "0xE8A1B0", Offset = "0xE895B0", VA = "0x10E8A1B0")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002080 File Offset: 0x00000280
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000003")]
		public bool ForceFrameRate
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x39EB00", Offset = "0x39DF00", VA = "0x1039EB00")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000005")]
			[Address(RVA = "0xE89E60", Offset = "0xE89260", VA = "0x10E89E60")]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002098 File Offset: 0x00000298
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000004")]
		public int ForcedFrameRate
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000007")]
			[Address(RVA = "0xE89EA0", Offset = "0xE892A0", VA = "0x10E89EA0")]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000005")]
		public bool Background
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000009")]
			[Address(RVA = "0xE89C20", Offset = "0xE89020", VA = "0x10E89C20")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020C8 File Offset: 0x000002C8
		// (set) Token: 0x0600000B RID: 11 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000006")]
		public Color BackgroundColor
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0xE898F0", Offset = "0xE88CF0", VA = "0x10E898F0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600000B")]
			[Address(RVA = "0xE89AE0", Offset = "0xE88EE0", VA = "0x10E89AE0")]
			set
			{
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020E0 File Offset: 0x000002E0
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000007")]
		public int BackgroundPadding
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600000D")]
			[Address(RVA = "0xE89B90", Offset = "0xE88F90", VA = "0x10E89B90")]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020F8 File Offset: 0x000002F8
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000008")]
		public bool Shadow
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x2FA760", Offset = "0x2F9B60", VA = "0x102FA760")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600000F")]
			[Address(RVA = "0xE8AB50", Offset = "0xE89F50", VA = "0x10E8AB50")]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002110 File Offset: 0x00000310
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000009")]
		public Color ShadowColor
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0xE899E0", Offset = "0xE88DE0", VA = "0x10E899E0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000011")]
			[Address(RVA = "0xE8A980", Offset = "0xE89D80", VA = "0x10E8A980")]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x06000013 RID: 19 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000A")]
		public Vector2 ShadowDistance
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0xE89A00", Offset = "0xE88E00", VA = "0x10E89A00")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000013")]
			[Address(RVA = "0xE8AA30", Offset = "0xE89E30", VA = "0x10E8AA30")]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000B")]
		public bool Outline
		{
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x1AAB50", Offset = "0x1A9F50", VA = "0x101AAB50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000015")]
			[Address(RVA = "0xE8A560", Offset = "0xE89960", VA = "0x10E8A560")]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002158 File Offset: 0x00000358
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000C")]
		public Color OutlineColor
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0xE89950", Offset = "0xE88D50", VA = "0x10E89950")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000017")]
			[Address(RVA = "0xE8A380", Offset = "0xE89780", VA = "0x10E8A380")]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000D")]
		public Vector2 OutlineDistance
		{
			[Token(Token = "0x6000018")]
			[Address(RVA = "0xE89970", Offset = "0xE88D70", VA = "0x10E89970")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000019")]
			[Address(RVA = "0xE8A440", Offset = "0xE89840", VA = "0x10E8A440")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002188 File Offset: 0x00000388
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000E")]
		public bool AutoScale
		{
			[Token(Token = "0x600001A")]
			[Address(RVA = "0x8EDA50", Offset = "0x8ECE50", VA = "0x108EDA50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600001B")]
			[Address(RVA = "0xE89A30", Offset = "0xE88E30", VA = "0x10E89A30")]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000021A0 File Offset: 0x000003A0
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000F")]
		public float ScaleFactor
		{
			[Token(Token = "0x600001C")]
			[Address(RVA = "0xE899D0", Offset = "0xE88DD0", VA = "0x10E899D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600001D")]
			[Address(RVA = "0xE8A890", Offset = "0xE89C90", VA = "0x10E8A890")]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000021B6 File Offset: 0x000003B6
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000010")]
		public Font LabelsFont
		{
			[Token(Token = "0x600001E")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600001F")]
			[Address(RVA = "0xE89F10", Offset = "0xE89310", VA = "0x10E89F10")]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000011")]
		public int FontSize
		{
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000021")]
			[Address(RVA = "0xE89D30", Offset = "0xE89130", VA = "0x10E89D30")]
			set
			{
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000021D4 File Offset: 0x000003D4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000012")]
		public float LineSpacing
		{
			[Token(Token = "0x6000022")]
			[Address(RVA = "0xE89940", Offset = "0xE88D40", VA = "0x10E89940")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000023")]
			[Address(RVA = "0xE8A000", Offset = "0xE89400", VA = "0x10E8A000")]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000021EC File Offset: 0x000003EC
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000013")]
		public int CountersSpacing
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000025")]
			[Address(RVA = "0xE89CB0", Offset = "0xE890B0", VA = "0x10E89CB0")]
			set
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002204 File Offset: 0x00000404
		// (set) Token: 0x06000027 RID: 39 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000014")]
		public Vector2 PaddingOffset
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0xE899A0", Offset = "0xE88DA0", VA = "0x10E899A0")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000027")]
			[Address(RVA = "0xE8A5F0", Offset = "0xE899F0", VA = "0x10E8A5F0")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000221C File Offset: 0x0000041C
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000015")]
		public bool PixelPerfect
		{
			[Token(Token = "0x6000028")]
			[Address(RVA = "0x1C64E0", Offset = "0x1C58E0", VA = "0x101C64E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000029")]
			[Address(RVA = "0xE8A840", Offset = "0xE89C40", VA = "0x10E8A840")]
			set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x0600002B RID: 43 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000016")]
		public int SortingOrder
		{
			[Token(Token = "0x600002A")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600002B")]
			[Address(RVA = "0xE8ABE0", Offset = "0xE89FE0", VA = "0x10E8ABE0")]
			set
			{
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600002C")]
		[Address(RVA = "0xE89490", Offset = "0xE88890", VA = "0x10E89490")]
		private AFPSCounter()
		{
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000021B6 File Offset: 0x000003B6
		// (set) Token: 0x0600002E RID: 46 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000017")]
		public static AFPSCounter Instance
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0xE89910", Offset = "0xE88D10", VA = "0x10E89910")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600002E")]
			[Address(RVA = "0xE89EE0", Offset = "0xE892E0", VA = "0x10E89EE0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x600002F")]
		[Address(RVA = "0xE88540", Offset = "0xE87940", VA = "0x10E88540")]
		private static AFPSCounter GetOrCreateInstance(bool keepAlive)
		{
			return null;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000030")]
		[Address(RVA = "0xE874A0", Offset = "0xE868A0", VA = "0x10E874A0")]
		public static AFPSCounter AddToScene()
		{
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xE87490", Offset = "0xE86890", VA = "0x10E87490")]
		public static AFPSCounter AddToScene(bool keepAlive)
		{
			return null;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000032")]
		[Address(RVA = "0xE883E0", Offset = "0xE877E0", VA = "0x10E883E0")]
		[Obsolete]
		public static void Dispose()
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000033")]
		[Address(RVA = "0xE883E0", Offset = "0xE877E0", VA = "0x10E883E0")]
		public static void SelfDestroy()
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xE87A00", Offset = "0xE86E00", VA = "0x10E87A00")]
		internal static string Color32ToHex(Color32 color)
		{
			return null;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xE88160", Offset = "0xE87560", VA = "0x10E88160")]
		private static AFPSCounter CreateInScene(bool lookForExistingContainer = true)
		{
			return null;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xE874B0", Offset = "0xE868B0", VA = "0x10E874B0")]
		private void Awake()
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000037")]
		[Address(RVA = "0xE88F20", Offset = "0xE88320", VA = "0x10E88F20")]
		private void Start()
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000038")]
		[Address(RVA = "0xE89370", Offset = "0xE88770", VA = "0x10E89370")]
		private void Update()
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000039")]
		[Address(RVA = "0xE88C90", Offset = "0xE88090", VA = "0x10E88C90")]
		private void OnLevelWasLoadedNew(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600003A")]
		[Address(RVA = "0xE88C90", Offset = "0xE88090", VA = "0x10E88C90")]
		private void OnLevelLoadedCallback()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600003B")]
		[Address(RVA = "0xE88BA0", Offset = "0xE87FA0", VA = "0x10E88BA0")]
		private void OnEnable()
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600003C")]
		[Address(RVA = "0xE88A00", Offset = "0xE87E00", VA = "0x10E88A00")]
		private void OnDisable()
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600003D")]
		[Address(RVA = "0xE88740", Offset = "0xE87B40", VA = "0x10E88740")]
		private void OnDestroy()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600003E")]
		[Address(RVA = "0xE88700", Offset = "0xE87B00", VA = "0x10E88700")]
		internal void MakeDrawableLabelDirty(LabelAnchor anchor)
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600003F")]
		[Address(RVA = "0xE89050", Offset = "0xE88450", VA = "0x10E89050")]
		internal void UpdateTexts()
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xE87A90", Offset = "0xE86E90", VA = "0x10E87A90")]
		private void ConfigureCanvas()
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xE87D70", Offset = "0xE87170", VA = "0x10E87D70")]
		private void ConfigureLabels()
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xE88320", Offset = "0xE87720", VA = "0x10E88320")]
		private void DisposeInternal()
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000043")]
		[Address(RVA = "0xE88D50", Offset = "0xE88150", VA = "0x10E88D50")]
		private void ProcessHotKey()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xE87600", Offset = "0xE86A00", VA = "0x10E87600")]
		private bool CircleGestureMade()
		{
			return default(bool);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xE89000", Offset = "0xE88400", VA = "0x10E89000")]
		private void SwitchCounter()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xE873F0", Offset = "0xE867F0", VA = "0x10E873F0")]
		private void ActivateCounters()
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xE88240", Offset = "0xE87640", VA = "0x10E88240")]
		private void DeactivateCounters()
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xE88EB0", Offset = "0xE882B0", VA = "0x10E88EB0")]
		private void RefreshForcedFrameRate()
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xE88E40", Offset = "0xE88240", VA = "0x10E88E40")]
		private void RefreshForcedFrameRate(bool disabling)
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		private const string MenuPath = "Code Stage/\ud83d\ude80 Advanced FPS Count";

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private const string ComponentName = "Advanced FPS Counter";

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		internal const string LogPrefix = "[AFPSCounter]: ";

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		internal const char NewLine = '\n';

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		internal const char Space = ' ';

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000006")]
		public FPSCounterData fpsCounter;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000007")]
		public MemoryCounterData memoryCounter;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000008")]
		public DeviceInfoCounterData deviceInfoCounter;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000009")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x3FCF0", Offset = "0x3F0F0")]
		public KeyCode hotKey;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400000A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x3FDB0", Offset = "0x3F1B0")]
		public bool circleGesture;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000B")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x3FE10", Offset = "0x3F210")]
		public bool hotKeyCtrl;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000C")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x3FE70", Offset = "0x3F270")]
		public bool hotKeyShift;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x3FF00", Offset = "0x3F300")]
		public bool hotKeyAlt;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000E")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x3FFD0", Offset = "0x3F3D0")]
		private bool keepAlive;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400000F")]
		private Canvas canvas;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000010")]
		private CanvasScaler canvasScaler;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000011")]
		private bool externalCanvas;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000012")]
		private DrawableLabel[] labels;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000013")]
		private int anchorsCount;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000014")]
		private int cachedVSync;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000015")]
		private int cachedFrameRate;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000016")]
		private bool inited;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000017")]
		private readonly List<Vector2> gesturePoints;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000018")]
		private int gestureCount;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000019")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x401E0", Offset = "0x3F5E0")]
		private OperationMode operationMode;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x4D")]
		[Token(Token = "0x400001A")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40250", Offset = "0x3F650")]
		private bool forceFrameRate;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400001B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x402F0", Offset = "0x3F6F0")]
		private int forcedFrameRate;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400001C")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40360", Offset = "0x3F760")]
		private bool background;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400001D")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40460", Offset = "0x3F860")]
		private Color backgroundColor;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400001E")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40560", Offset = "0x3F960")]
		[Attribute(Name = "RangeAttribute", RVA = "0x40560", Offset = "0x3F960")]
		private int backgroundPadding;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400001F")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40710", Offset = "0x3FB10")]
		private bool shadow;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000020")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40820", Offset = "0x3FC20")]
		private Color shadowColor;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000021")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x408F0", Offset = "0x3FCF0")]
		private Vector2 shadowDistance;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000022")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40A40", Offset = "0x3FE40")]
		private bool outline;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000023")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40B00", Offset = "0x3FF00")]
		private Color outlineColor;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000024")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40C20", Offset = "0x40020")]
		private Vector2 outlineDistance;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000025")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40D70", Offset = "0x40170")]
		private bool autoScale;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000026")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x40EB0", Offset = "0x402B0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x40EB0", Offset = "0x402B0")]
		private float scaleFactor;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000027")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41010", Offset = "0x40410")]
		private Font labelsFont;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000028")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x411B0", Offset = "0x405B0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x411B0", Offset = "0x405B0")]
		private int fontSize;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000029")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41210", Offset = "0x40610")]
		[Attribute(Name = "RangeAttribute", RVA = "0x41210", Offset = "0x40610")]
		private float lineSpacing;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400002A")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41560", Offset = "0x40960")]
		[Attribute(Name = "RangeAttribute", RVA = "0x41560", Offset = "0x40960")]
		private int countersSpacing;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x400002B")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41780", Offset = "0x40B80")]
		private Vector2 paddingOffset;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x400002C")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x417C0", Offset = "0x40BC0")]
		private bool pixelPerfect;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400002D")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41800", Offset = "0x40C00")]
		private int sortingOrder;

		// Token: 0x0400002E RID: 46
		[Token(Token = "0x400002E")]
		[CompilerGenerated]
		private static AFPSCounter <Instance>k__BackingField;
	}
}

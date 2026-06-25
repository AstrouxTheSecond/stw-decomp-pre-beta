using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000047 RID: 71
	[Token(Token = "0x200002D")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x549D0", Offset = "0x53DD0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x549D0", Offset = "0x53DD0")]
	public class WallHackDetector : ACTkDetectorBase<WallHackDetector>
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x000052DC File Offset: 0x000034DC
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000032")]
		public bool CheckRigidbody
		{
			[Token(Token = "0x60003C1")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003C2")]
			[Address(RVA = "0x91F570", Offset = "0x91E970", VA = "0x1091F570")]
			set
			{
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000052F4 File Offset: 0x000034F4
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000033")]
		public bool CheckController
		{
			[Token(Token = "0x60003C3")]
			[Address(RVA = "0x1EF4C0", Offset = "0x1EE8C0", VA = "0x101EF4C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003C4")]
			[Address(RVA = "0x91F450", Offset = "0x91E850", VA = "0x1091F450")]
			set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000530C File Offset: 0x0000350C
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000034")]
		public bool CheckWireframe
		{
			[Token(Token = "0x60003C5")]
			[Address(RVA = "0x1F1F10", Offset = "0x1F1310", VA = "0x101F1F10")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003C6")]
			[Address(RVA = "0x91F600", Offset = "0x91EA00", VA = "0x1091F600")]
			set
			{
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00005324 File Offset: 0x00003524
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000035")]
		public bool CheckRaycast
		{
			[Token(Token = "0x60003C7")]
			[Address(RVA = "0x91F440", Offset = "0x91E840", VA = "0x1091F440")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003C8")]
			[Address(RVA = "0x91F4E0", Offset = "0x91E8E0", VA = "0x1091F4E0")]
			set
			{
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x91BDF0", Offset = "0x91B1F0", VA = "0x1091BDF0")]
		public static WallHackDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x91D020", Offset = "0x91C420", VA = "0x1091D020")]
		public static WallHackDetector StartDetection()
		{
			return null;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x91D240", Offset = "0x91C640", VA = "0x1091D240")]
		public static WallHackDetector StartDetection(Action callback)
		{
			return null;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x91D320", Offset = "0x91C720", VA = "0x1091D320")]
		public static WallHackDetector StartDetection(Action callback, Vector3 spawnPosition)
		{
			return null;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x91D1D0", Offset = "0x91C5D0", VA = "0x1091D1D0")]
		public static WallHackDetector StartDetection(Action callback, Vector3 spawnPosition, byte maxFalsePositives)
		{
			return null;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x91D9F0", Offset = "0x91CDF0", VA = "0x1091D9F0")]
		public static void StopDetection()
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x91C0B0", Offset = "0x91B4B0", VA = "0x1091C0B0")]
		public static void Dispose()
		{
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x91F340", Offset = "0x91E740", VA = "0x1091F340")]
		private WallHackDetector()
		{
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x91C5F0", Offset = "0x91B9F0", VA = "0x1091C5F0", Slot = "6")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x91C190", Offset = "0x91B590", VA = "0x1091C190")]
		private void FixedUpdate()
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x91F1B0", Offset = "0x91E5B0", VA = "0x1091F1B0")]
		private void Update()
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x91CE60", Offset = "0x91C260", VA = "0x1091CE60")]
		private WallHackDetector StartDetectionInternal(Action callback, Vector3 servicePosition, byte falsePositivesInRow)
		{
			return null;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D5")]
		[Address(RVA = "0x91CE30", Offset = "0x91C230", VA = "0x1091CE30", Slot = "16")]
		protected override void StartDetectionAutomatically()
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0x91C760", Offset = "0x91BB60", VA = "0x1091C760", Slot = "14")]
		protected override void PauseDetector()
		{
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000533C File Offset: 0x0000353C
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x91C810", Offset = "0x91BC10", VA = "0x1091C810", Slot = "15")]
		protected override bool ResumeDetector()
		{
			return default(bool);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0x91D990", Offset = "0x91CD90", VA = "0x1091D990", Slot = "13")]
		protected override void StopDetectionInternal()
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0x91C2E0", Offset = "0x91B6E0", VA = "0x1091C2E0", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0x91DD80", Offset = "0x91D180", VA = "0x1091DD80")]
		private void UpdateServiceContainer()
		{
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003DB")]
		[Address(RVA = "0x91C450", Offset = "0x91B850", VA = "0x1091C450")]
		private IEnumerator InitDetector()
		{
			return null;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0x91D450", Offset = "0x91C850", VA = "0x1091D450")]
		private void StartRigidModule()
		{
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0x91CAE0", Offset = "0x91BEE0", VA = "0x1091CAE0")]
		private void StartControllerModule()
		{
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0x91D880", Offset = "0x91CC80", VA = "0x1091D880")]
		private void StartWireframeModule()
		{
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0x91CA40", Offset = "0x91BE40", VA = "0x1091CA40")]
		private void ShootWireframeModule()
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x91BE20", Offset = "0x91B220", VA = "0x1091BE20")]
		private IEnumerator CaptureFrame()
		{
			return null;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00005354 File Offset: 0x00003554
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x91BE70", Offset = "0x91B270", VA = "0x1091BE70")]
		private bool ColorsDiffer(Color a, Color b)
		{
			return default(bool);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x91D3C0", Offset = "0x91C7C0", VA = "0x1091D3C0")]
		private void StartRaycastModule()
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x91C8A0", Offset = "0x91BCA0", VA = "0x1091C8A0")]
		private void ShootRaycastModule()
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x91DB10", Offset = "0x91CF10", VA = "0x1091DB10")]
		private void StopRigidModule()
		{
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x91D910", Offset = "0x91CD10", VA = "0x1091D910")]
		private void StopControllerModule()
		{
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x91DBE0", Offset = "0x91CFE0", VA = "0x1091DBE0")]
		private void StopWireframeModule()
		{
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x91DAD0", Offset = "0x91CED0", VA = "0x1091DAD0")]
		private void StopRaycastModule()
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x91C4A0", Offset = "0x91B8A0", VA = "0x1091C4A0")]
		private void InitRigidModule()
		{
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x91C310", Offset = "0x91B710", VA = "0x1091C310")]
		private void InitControllerModule()
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x91DCD0", Offset = "0x91D0D0", VA = "0x1091DCD0")]
		private void UninitRigidModule()
		{
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x91DC20", Offset = "0x91D020", VA = "0x1091DC20")]
		private void UninitControllerModule()
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000536C File Offset: 0x0000356C
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x91C060", Offset = "0x91B460", VA = "0x1091C060")]
		private bool Detect()
		{
			return default(bool);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00005384 File Offset: 0x00003584
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x91C280", Offset = "0x91B680", VA = "0x1091C280")]
		private static Color32 GenerateColor()
		{
			return default(Color32);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000539C File Offset: 0x0000359C
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x91BF60", Offset = "0x91B360", VA = "0x1091BF60")]
		private static bool ColorsSimilar(Color32 c1, Color32 c2, int tolerance)
		{
			return default(bool);
		}

		// Token: 0x04000150 RID: 336
		[Token(Token = "0x40000E6")]
		public const string ComponentName = "WallHack Detector";

		// Token: 0x04000151 RID: 337
		[Token(Token = "0x40000E7")]
		internal const string FinalLogPrefix = "[ACTk] WallHack Detector: ";

		// Token: 0x04000152 RID: 338
		[Token(Token = "0x40000E8")]
		internal const string WireframeShaderName = "Hidden/ACTk/WallHackTexture";

		// Token: 0x04000153 RID: 339
		[Token(Token = "0x40000E9")]
		private const string ServiceContainerName = "[WH Detector Service]";

		// Token: 0x04000154 RID: 340
		[Token(Token = "0x40000EA")]
		private const int ShaderTextureSize = 4;

		// Token: 0x04000155 RID: 341
		[Token(Token = "0x40000EB")]
		private const int RenderTextureSize = 4;

		// Token: 0x04000156 RID: 342
		[Token(Token = "0x40000EC")]
		private const int ColorsDifferenceThreshold = 5;

		// Token: 0x04000157 RID: 343
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000ED")]
		private readonly Vector3 rigidPlayerVelocity;

		// Token: 0x04000158 RID: 344
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000EE")]
		private readonly WaitForEndOfFrame waitForEndOfFrame;

		// Token: 0x04000159 RID: 345
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000EF")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x54D80", Offset = "0x54180")]
		private bool checkRigidbody;

		// Token: 0x0400015A RID: 346
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F0")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x54DF0", Offset = "0x541F0")]
		private bool checkController;

		// Token: 0x0400015B RID: 347
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F1")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x54E30", Offset = "0x54230")]
		private bool checkWireframe;

		// Token: 0x0400015C RID: 348
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F2")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x54EF0", Offset = "0x542F0")]
		private bool checkRaycast;

		// Token: 0x0400015D RID: 349
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F3")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x54F30", Offset = "0x54330")]
		[Attribute(Name = "RangeAttribute", RVA = "0x54F30", Offset = "0x54330")]
		public int wireframeDelay;

		// Token: 0x0400015E RID: 350
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000F4")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x55060", Offset = "0x54460")]
		[Attribute(Name = "RangeAttribute", RVA = "0x55060", Offset = "0x54460")]
		public int raycastDelay;

		// Token: 0x0400015F RID: 351
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000F5")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x55130", Offset = "0x54530")]
		public Vector3 spawnPosition;

		// Token: 0x04000160 RID: 352
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000F6")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x551A0", Offset = "0x545A0")]
		public byte maxFalsePositives;

		// Token: 0x04000161 RID: 353
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000F7")]
		private GameObject serviceContainer;

		// Token: 0x04000162 RID: 354
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000F8")]
		private GameObject solidWall;

		// Token: 0x04000163 RID: 355
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000F9")]
		private GameObject thinWall;

		// Token: 0x04000164 RID: 356
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000FA")]
		private Camera wfCamera;

		// Token: 0x04000165 RID: 357
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40000FB")]
		private MeshRenderer foregroundRenderer;

		// Token: 0x04000166 RID: 358
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40000FC")]
		private MeshRenderer backgroundRenderer;

		// Token: 0x04000167 RID: 359
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40000FD")]
		private Color wfColor1;

		// Token: 0x04000168 RID: 360
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40000FE")]
		private Color wfColor2;

		// Token: 0x04000169 RID: 361
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40000FF")]
		private Shader wfShader;

		// Token: 0x0400016A RID: 362
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000100")]
		private Material wfMaterial;

		// Token: 0x0400016B RID: 363
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000101")]
		private Texture2D shaderTexture;

		// Token: 0x0400016C RID: 364
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000102")]
		private Texture2D targetTexture;

		// Token: 0x0400016D RID: 365
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000103")]
		private RenderTexture renderTexture;

		// Token: 0x0400016E RID: 366
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000104")]
		private int whLayer;

		// Token: 0x0400016F RID: 367
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000105")]
		private int raycastMask;

		// Token: 0x04000170 RID: 368
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000106")]
		private Rigidbody rigidPlayer;

		// Token: 0x04000171 RID: 369
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000107")]
		private CharacterController charControllerPlayer;

		// Token: 0x04000172 RID: 370
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000108")]
		private float charControllerVelocity;

		// Token: 0x04000173 RID: 371
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000109")]
		private byte rigidbodyDetections;

		// Token: 0x04000174 RID: 372
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010A")]
		private byte controllerDetections;

		// Token: 0x04000175 RID: 373
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010B")]
		private byte wireframeDetections;

		// Token: 0x04000176 RID: 374
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010C")]
		private byte raycastDetections;

		// Token: 0x04000177 RID: 375
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010D")]
		private bool wireframeDetected;

		// Token: 0x04000178 RID: 376
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x400010E")]
		private readonly RaycastHit[] rayHits;

		// Token: 0x02000048 RID: 72
		[Token(Token = "0x200004F")]
		[CompilerGenerated]
		private sealed class <InitDetector>d__71 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000441 RID: 1089 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000452")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <InitDetector>d__71(int <>1__state)
			{
			}

			// Token: 0x06000442 RID: 1090 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000453")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x000053B4 File Offset: 0x000035B4
			[Token(Token = "0x6000454")]
			[Address(RVA = "0x91BC80", Offset = "0x91B080", VA = "0x1091BC80", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000444 RID: 1092 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000047")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000455")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000445 RID: 1093 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000456")]
			[Address(RVA = "0x91BD20", Offset = "0x91B120", VA = "0x1091BD20", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x06000446 RID: 1094 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000048")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000457")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000179 RID: 377
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001A0")]
			private int <>1__state;

			// Token: 0x0400017A RID: 378
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001A1")]
			private object <>2__current;

			// Token: 0x0400017B RID: 379
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40001A2")]
			public WallHackDetector <>4__this;
		}

		// Token: 0x02000049 RID: 73
		[Token(Token = "0x2000050")]
		[CompilerGenerated]
		private sealed class <CaptureFrame>d__76 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000447 RID: 1095 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000458")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <CaptureFrame>d__76(int <>1__state)
			{
			}

			// Token: 0x06000448 RID: 1096 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000459")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x000053CC File Offset: 0x000035CC
			[Token(Token = "0x600045A")]
			[Address(RVA = "0x91A290", Offset = "0x919690", VA = "0x1091A290", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x0600044A RID: 1098 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000049")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600045B")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600044B RID: 1099 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600045C")]
			[Address(RVA = "0x91A7B0", Offset = "0x919BB0", VA = "0x1091A7B0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x0600044C RID: 1100 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700004A")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600045D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400017C RID: 380
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001A3")]
			private int <>1__state;

			// Token: 0x0400017D RID: 381
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001A4")]
			private object <>2__current;

			// Token: 0x0400017E RID: 382
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40001A5")]
			public WallHackDetector <>4__this;

			// Token: 0x0400017F RID: 383
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40001A6")]
			private RenderTexture <previousActive>5__2;
		}
	}
}

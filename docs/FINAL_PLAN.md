# The Silent Pavilion — 기말 현황 및 구현 계획

기준일: 2026-12-04 (Asia/Seoul). 이번 단계는 분석·정리·계획 수립이다. 새로운 장면, 메시, 셰이더, 이펙트는 구현하지 않았다.

최우선 근거: [CG_기말안내.pdf](../Assets/Mid/Documentation/CG_기말안내.pdf), **전체 21쪽 확인**. 기존 중간 지침 1·2와 Mid README도 대조했다. 기말 안내 PDF와 그 .meta는 사용자가 추가한 미추적 파일로 유지했다.

판정 원칙: 충족 / 부분 충족 / 미충족 / 확인 필요. 코드와 직렬화된 장면 참조를 확인했으나 이번 작업에서 Unity Editor를 실행하거나 Play·새 렌더링 검증을 하지 않았다. 분석 당시 확인했던 과거 스크린샷은 현재 실행의 증거가 아니다. 해당 이미지는 이후 사용자 요청으로 삭제했다. 정적 근거만 있는 항목은 확인 필요로 남긴다. 최종 채점 인정 여부도 구분한다.

## 1. 환경과 기존 프로젝트

### 구조 및 설정

- 저장소·Unity 루트: `CG_2371068/`. 작업 디렉터리는 그 아래 `Assets/`이다. 일반 문서는 저장소 `docs/`에 두고, 작업 지침 `AGENTS.md`는 저장소 루트에 둔다.
- `Assets/Mid/`: 중간 완성 장면, 직접 구현 코드, 생성 메시, 재질·셰이더, 원본 구현 보존. 과거 Submission 제출물과 Preview 이미지는 사용자 요청으로 삭제했다.
- `Assets/S02_CoordinateSystem`부터 `S27`, `S03`, `S04` 등: 회차별 실습·과제와 원본 패키지. `S23/References`의 복제 에셋도 다른 회차 장면에서 참조하므로 일괄 이동·삭제하지 않는다.
- `Assets/My_Project`, `Scenes`, `Settings`, `Samples`, `TutorialInfo`, `Tree.prefab`, `Tree_Textures`: 기존 장면·템플릿·설정·예제 에셋으로 보존.
- `Assets/ThirdParty/`: 기존 Pavilion 모델·프리팹·텍스처와 암석 등의 외부 텍스처. `Assets/Final`은 아직 없다. 본격 구현 시 필요한 파일과 함께 생성한다.
- `Packages/`, `ProjectSettings/`: 프로젝트 설정. `Library/`, `Logs/`, `Build/`, `UserSettings/`는 로컬 생성 폴더이며 현재 Git 추적 대상이 아니다.
- Unity **6000.3.23f1**, URP **17.3.0** (`ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`). Input System 1.20.0, ProBuilder 6.1.4, Splines 2.9.2, VFX Graph 17.3.0, Recorder 5.1.7, Timeline 1.8.13, Test Framework 1.6.0. 추가 설치 불필요.
- `GraphicsSettings` 기본 파이프라인은 `Assets/Settings/PC_RPAsset.asset` → `PC_Renderer.asset`. PC Quality도 동일하며 Mobile은 `Mobile_RPAsset.asset` → `Mobile_Renderer.asset`를 쓴다. PC는 Depth/Opaque Texture가 켜져 있고 Renderer에 Decal과 SSAO가 있다. Mobile Renderer에는 Feature가 없다. 실제 활성 Quality는 Editor에서 확인한다.
- Build 설정에는 `Assets/Scenes/SampleScene.unity`만 등록되어 있다. Mid 장면과 기말 장면이 자동으로 빌드된다고 판단하지 않는다. 기말 장면 확정 후 Build Profiles의 Scene List를 점검한다.

### 장면과 보존할 컨셉

장면: [Assets/Mid/Scenes/TheSilentPavilion.unity](../Assets/Mid/Scenes/TheSilentPavilion.unity). 제목은 **침묵의 정자**. 차가운 밤 숲의 정자에 1인칭으로 접근하면 왼쪽 기존 벤치의 뒤틀린 나무형 크리처가 서서히 드러난다. 호흡·흔들림, 독립된 청록 불빛, 낮은 안개, 따뜻한 고장 난 랜턴, 짧은 접근 잡음과 발소리가 중심이다. 과거 외부·내부 렌더 이미지에서도 이 컨셉을 확인했다.

현재 Scene YAML에는 GameObject 164개, `Twisted tree` 76개와 별도의 쓰러진 나무, `Wisp 0..3` 4개가 있다. 인스턴스 수를 새로운 요구 항목 수로 세지 않는다. 기존 정자·벤치·램프는 외부 모델 재사용이며 직접 제작한 코드 메시와 구별한다.

| 장면 대상 | 구현과 적용 근거 | 보존할 기능 |
|---|---|---|
| `Creature / seated procedural anatomy`의 상체·하체·눈 | `Mid/Scripts/Geometry/MidCreatureMesh.cs` → `MidMeshBuilder.cs` → `Mid/Prefabs/GeneratedMeshes/Mid_Creature_*.asset`; Scene의 MeshFilter가 생성 메시를 참조 | 갈라진 줄기 몸통, 분기형 머리와 손가락, 기존 벤치 착석. 별도 의자를 추가하지 않음 |
| 크리처 호흡 | `Mid/Scripts/Transforms/MidCreatureBreathing.cs`가 Scene에서 상체 MeshFilter와 Eyes를 참조; `MidMatrixMath.cs` 호출 | `T(pivot)·Rz·Rx·S·T(-pivot)`를 원본 정점에 매 프레임 적용. 하체 고정, 런타임 복제본 사용·원본 복원 |
| 숲과 쓰러진 나무 | `MidTwistedTree.Build`의 줄기·분기·뿌리 반복 생성; Scene → `Mid_TwistedTree_2371068..2371076.asset`, `Mid_TwistedTree_520.asset` | 고정 seed의 숲, 정자 접근 통로와 외부 실루엣 |
| 떠다니는 불빛 | Scene의 Wisp 4개에 `MidWispMotion.cs`; `Mid_WispMesh.asset`, `Mat_Mid_WispGlow.mat` | `x=r cosθ`, `z=.55r sinθ`, `y=.18 sin(1.7θ)`의 독립 localPosition 운동 |
| 보행·시점 | `Mid/Scripts/Player/MidFirstPersonController.cs` → Player camera, CharacterController | WASD·마우스, 가감속, 실제 이동 거리 기반 시점 움직임·합성 발소리 |
| 접근 연출 | `Mid/Scripts/Effects/MidAtmosphere.cs`가 Player·Creature·revealLight·Lantern·Eyes 참조 | 거리 기반 크리처 보조광, 랜턴 깜빡임, 눈 발광 |
| 짧은 화면 잡음 | `MidProximityStatic.cs` → RawImage → `Mat_Mid_ScreenStatic.mat` → `Mid/Shaders/Mid_ScreenStatic.shader` | 5.5m 안쪽에서 약 .16초의 간헐적 투명 오버레이. 화면 색을 샘플링하는 포스트프로세싱은 아님 |
| 낮은 안개·먼지 | `Mat_Mid_GroundMist.mat` → `Mid_GroundMist.shader`, `Mid_MistPlane.asset`; Scene의 ParticleSystem | 월드 좌표 노이즈를 이동시키는 투명 평면. VFX Graph·볼류메트릭 레이마칭과 구별 |
| 야간 색감 | Scene의 Volume → `Mid/Materials/Mid_NightVolume.asset`; 카메라 Post Processing=1, Volume layer=1, Volume weight=1 | ColorAdjustments(노출 .95, 대비 7, 채도 -22), Vignette(.24), ACES, Bloom(.48). Final 전용 Profile은 아직 없음 |

### 실제 의존 관계와 제작 경로

- Scene은 `Mid_SeatedCreature.prefab` 인스턴스가 아니라 개별 오브젝트와 생성 메시를 직접 참조한다. 프리팹은 제작용 원본으로 보존한다.
- `MidSceneBuilder.cs`는 원본 `ThirdParty/Pavilion/Prefabs/Pavilion.prefab`, `Lamp.prefab`를 읽고, Pavilion을 unpack하고 Mid 재질로 대체한다. 현재 Scene의 정자 MeshFilter는 `ThirdParty/Pavilion/Models/Pavilion.FBX`를 직접 참조한다.
- Scene → `Mat_Mid_Pavilion_Wood_a/b/c.mat`, `Mat_Mid_Pavilion_Roof.mat` → `ThirdParty/Pavilion/Textures/Wood_a/b/c.png`, `Roof.png`.
- 크리처 → `Mat_Mid_CreatureBark.mat` → `Mid_CreatureBark.shader` → `Wood_c.png`. 수피 명도·절차적 홈은 직접 구성하지만 최종 조명은 **UniversalFragmentPBR** 호출이므로 직접 조명 셰이더 1개로 세지 않는다.
- 숲 → `Mat_Mid_TwistedBark.mat` → Wood_c; 젖은 지면 → `Mat_Mid_WetEarth.mat` → `ThirdParty/Textures/rough-igneous-rock-albedo.png`, `rough-igneous-rock-normal-ogl.png`.
- 버려진 목재 → `Mat_Mid_OldChairWood.mat` → `Table_Wood.png`. 이름에 OldChair가 있어도 현재 쓰이는 재질이므로 삭제하지 않는다.
- 물웅덩이 → `Mid_PuddleEllipse.asset`, `Mat_Mid_Puddles.mat`의 URP Lit. Scene에 ReflectionProbe가 없고 별도 반사 구현도 없다. 높은 Smoothness만으로 반사 항목을 충족하지 않는다.
- 랜턴 → `Mid_LanternShade.asset`, `Mid_LanternHanger.asset`, `Mid_LanternGlow.asset`과 금속·발광 재질. `MidLanternPlacement.cs`는 복사 메시 정규화·월드 위치 정렬로 원본 FBX를 보존한다. 매달림 줄은 조명 그룹 자식이며 전구와 Point Light는 같은 위치를 사용한다.
- `MidSceneBuilder`, `MidSceneRevision`, `MidScenePolish`, `MidLanternPlacement`, `MidSceneValidation`, `MidPlayModeValidation`, `MidFinalSubmission`, `MidSubmissionRecorder`는 Editor 도구다. Scene에 붙은 런타임 기능과 구별한다. `MidSubmissionTour`도 녹화 시 임시 생성되어 저장 Scene에는 연결되어 있지 않다.
- Mid의 재생성·검사·녹화 메뉴는 생성 에셋이나 과거 검증 파일을 다시 쓴다. 이번에는 실행하지 않았다. 이후 필요하면 검증 산출물을 사용 직후 정리한다.

### 중간 요구와 중간 이후 수업 실습

기말 PDF p.4–5는 중간 기준 유지 + 추가 요소 1개이다. 기존 `중간과제설명2.pdf` p.1은 당시 추가 요소 2개를 요구했고, Mid는 뒤틀린 나무와 독립 불빛으로 제출했다. 기말에는 현재 기말 PDF를 우선한다.

`MidMeshBuilder.AddTube`는 Catmull–Rom 경로 샘플 × 단면 각도의 이중 반복, 비틀림·능선·분기를 사용한다. 정점·인덱스·UV를 생성하고 Normals/Tangents를 계산한다. 단순 수업 다이아몬드와 다른 형태다. 다만 면별 hard-edge 분할과 Inspector 기반 형태 변경을 갖춘 기말용 새 코드 메시는 아니다.

과거 2026-11-08 검증 기록 요약: 당시 122개 Mid mesh instance·509,598 triangles의 유효성, 기존 벤치 착석, 정자 진입, 호흡과 보행을 검사했다고 기록되어 있었다. Play 기록은 머리 변위 약 .140m, 시점 변화 .0276m, 발걸음 19회·잡음 4회였다. 이는 이번 실행 결과가 아니며 사람의 조작·청감 검사는 별도였다. 과거 검증 산출물은 정리하고 이 정도의 근거만 남긴다.

| 위치 | 실제 연결·계산 확인 | 기말 장면과의 관계 |
|---|---|---|
| `S02`–`S19`, `S03_Mesh2D`, `S04_Mesh3D`, `S09`, `S10`, `S13_Pavilion`, `S17_Texture`, `S18_WrappingAndFiltering`, `S19_Phong` | 정점·삼각형, 래스터·GL, 직접 행렬, Hierarchy·카메라, URP, UV·텍스처, Phong의 기초 | Mid의 참고 원리와 기존 환경. 원본 보존 |
| `S20_Blinn_Phong` | Phong 단계, Blinn-Phong, 툰·림·물 등 재질의 셰이더를 실습 Scene이 참조 | 수업 셰이더의 존재만으로 Mid 조명 요구를 충족하지 않음 |
| `S22_Curve` | `S22_Curve_Finish.cs`, `S22_Line_Finish.cs`, `S22_LookAtTarget.cs`; Spline Scene의 카메라 관련 연결 | 장면에 맞춘 새 카메라 경로의 참고. 기존 경로 복사 불가 |
| `S23/Scenes` | `S23_BilinearPatch_Finish.cs`의 4코너 bilinear 보간·UV·삼각형 생성, Spline Extrude 줄기; 비교 Scene → `S20_ToonOutlineVertexColor_Finish.shader`의 툰+정점색/외곽선 2-pass | `S23/과제6_수행과정.txt`와 일치. 과제 구현이며 Mid에 미연결. 그대로 신규 요구로 세지 않음 |
| `S24_AlphaBlending/S24_Shield_Finish.unity` | Shield Shader Graph와 클릭 이벤트 → `Actor_SetImpactProperty` → 충격 위치·시간 전달 | 별도 실습; Mid에 미적용 |
| `S25_Reflection_Decal_Raymarching` | Decal Scene → SpawnDecal·SG_Decal; Raymarch Scene → SDF 셰이더; `S25/S25_PavilionPuddles.unity` → 물웅덩이 데칼·베이크 반사 및 기존 패치 | 해당 실습 장면에서는 사용. Mid 물웅덩이와 다름. 그대로 복사해 요구 충족 처리하지 않음 |
| `S26_ProBuilder` | ProBuilder 실습 Scene의 도형과 조형 결과 | Final용 신규 단일 메시 사물 필요 |
| `S27/S27.unity` | Scene이 `S27_Dust.vfx`, `S27_Firefly.vfx`를 실제 참조 | Mid의 ParticleSystem 먼지와 별개. 먼지·반딧불 그대로는 신규 VFX 아님 |

## 2. 요구사항 체크리스트

현재 **기말 충족을 확정한 항목은 없다**. 다음 표는 Mid의 실제 연결과 Final의 부재를 함께 판정한다. Final 장면 완성 후 그 장면을 기준으로 갱신한다.

| 항목·PDF 페이지 | 세부 인정 기준 | 현재 대응·상태·근거 | 남은 작업 |
|---|---|---|---|
| 중간 오브젝트 3개 이상, p.4 | 3개 이상 장면 배치 | **확인 필요**. Mid에 크리처·나무·불빛과 환경이 연결됨. 과거 이미지 확인 후 정리 완료, 현재 Play 미검증 | Final에서도 고유 대상 3종과 기능 유지·실행 확인 |
| 중간 반복문 메시, p.5 | 정점 일부 이상 반복문 생성; 수업 도형과 다른 형태 | **확인 필요**. Creature·MidMeshBuilder·생성 asset·Scene 연결 있음. 분기·꼬임 결과가 수업 기본 도형과 다름 | Final 연결과 현재 시각적 결과 확인 |
| 중간 복합 변환, p.5 | Matrix4x4로 이동·회전·크기 중 2종 이상 합성한 움직임, 또는 2단계 이상 부모-자식 Hierarchy | **확인 필요**. MidCreatureBreathing은 이동·회전·크기를 합성하지만 **Unity Matrix4x4 대신 float[4,4] 직접 계산**. README의 직접 행렬 구현과 PDF의 타입 표기를 구별 | 직접 행렬 방식의 인정 여부 확인. 필요 시 Final 전용에서 동등한 Matrix4x4 구현 검토. 정적 부모 구조만으로 대체 충족 주장 금지 |
| 중간 추가 요소, p.4–5 | 래스터: 삼각형 2개 이상·정점별 색; GL: 정점 6개 이상; 또는 필수와 다른 반복문 형태/변환 | **확인 필요**. MidTwistedTree의 별도 분기형 나무가 가장 명확한 대응. Wisp 독립 운동도 제출했으나 위치 이동만이므로 현재 변환 상세 기준 충족을 단정하지 않음. 래스터·GL은 Mid 미적용 | 별도 나무 형태·코드와 필수 Creature의 차이 제시, Final 실행 확인 |
| 오브젝트 2개 추가·총 5개, p.6 | 기존 3개 + 새 코드 메시 1개 + ProBuilder 메시 1개. 곡면은 이 5개와 별도 | **미충족**. Mid의 복제 인스턴스 수가 많아도 지정된 새 2종 없음 | 봉인석 + 공양함 추가. 기존 직접 제작 3종과 함께 5종을 명확히 제시 |
| 기말 코드 메시, p.7 | 정점·삼각형 목록·UV 모두 코드 생성, 면마다 정점 분할로 각진 모서리, Base/Normal/Occlusion Map 표시, 개수·형태 변수 Inspector 노출 및 값 변경 시 형태 변화, 기본 삼각형 24개 이상, 중간 반복문 메시·수업 다이아몬드와 다른 형태; RecalculateNormals/Tangents 호출 | **미충족**. MidTube는 UV와 접선이 있으나 새 사물·면별 분할·Inspector 형태 제어·3종 맵 전체 조건을 갖추지 않음 | Final 봉인석 생성기, 분리 정점/UV/접선, 3종 맵과 파라미터 변화 검증 |
| ProBuilder 메시, p.7 | 기본 도형에서 Extrude 2회 이상 + 정점/모서리 조형, ProBuilder 오브젝트 1개·메시 1개; 도형 겹치기 불가. 피라미드·다이아몬드·집·컵·꽃병·구멍 뚫린 구·화로 제외 | **미충족**. Mid에 ProBuilder 사물 없음; S26 실습은 별도 | 낡은 공양함을 하나의 메시로 제작, Extrude 과정과 최종 topology 기록 |
| 직접 조명 셰이더 2개, p.6·8 | Phong/Blinn-Phong/툰/림을 바탕으로 계산 변경·추가, 서로 다른 계산 2종을 적절한 오브젝트에 적용; 같은 계산의 값 차이는 1종. 코드 또는 Unlit Shader Graph 직접 조명 노드 가능 | **미충족**. Mid bark는 PBR 함수 호출, mist/static은 unlit. S20/S23 실습 셰이더는 Mid 미연결 | Half Lambert+림의 수피 조명과 젖은 석재 Blinn-Phong 조명을 별개 계산으로 구현·적용 |
| 곡선 카메라, p.8 | 장면용 새 제어점으로 요구 대상을 순서대로 보여 주는 Spline 등 곡선 경로; 수업 경로 이동·복사 불가 | **미충족**. Mid는 수동 1인칭. MidSubmissionTour는 임시 녹화용 구간 이동이며 저장 장면에 없고 요구용 곡선 경로도 아님 | Final 경로와 별도 관람 카메라, 입력 충돌 없는 관람 모드 |
| 별도 곡면 메시, p.6–7 | 코드 생성 + 수업과 다른 형태 계산. 두 곡선 연결·회전 곡면·다중 패치·움직이는 제어점 등; 5개 기본 오브젝트와 별도 집계 | **확인 필요**. Mid AddTube 자체는 곡선 기반 곡면이나 기본 Creature/Tree와 같은 대상을 별도 곡면으로 중복 계산하지 않음. S23 잎·캐노피 그대로는 제외 | 별도 봉인천 곡면으로 독립시켜 평가 근거 확보 |
| 데칼, p.9 | 장면에 맞춘 텍스처·위치·크기의 데칼 1개 이상; 수업 데칼 재질 그대로 불가 | **미충족**. PC Renderer Feature만 존재, Mid에는 Decal Projector/재질 연결 없음 | 입구 바닥의 봉인 흔적용 새 Final 재질과 Projector |
| Bloom 외 포스트프로세싱, p.9 | Assets/Final 전용 Volume Profile, Bloom 외 1개 이상을 장면에 맞게 조정. 수업 Profile 그대로 연결 금지 | **부분 충족**. Mid_NightVolume의 색보정·Vignette와 카메라 연결은 있음. Final Profile·장면은 없고 현재 효과 미검증 | Final_Profile로 독립 복제·연결, 장면에서 조정·효과 켬/끔 비교. S28_Profile이 들어와도 그대로 연결하지 않음 |
| 반사 또는 VFX, p.9 | 반사: 자기 장면에 새 Reflection Probe를 두고 범위 조절, 매끄럽거나 금속인 표면에 주변 반사 표시. VFX: VFX Graph 1개, 실습 먼지/반딧불 기반이면 블록을 바꿔 불티·비·낙엽 등 다른 현상 | **미충족**. Mid에는 ReflectionProbe·VFX Graph 없음. ParticleSystem 먼지·Smoothness는 대체 근거 아님 | 우선 Reflection Probe를 새로 배치·베이크하고 기존 젖은 표면에서 확인. VFX 추가는 필수 아님 |
| 폴더·출처·이름표, p.2·10–12·14·16–17 | Final 작업물은 Assets/Final, 외부는 ThirdParty; 수업과 다른 계산 기록; 이름표와 보고서 항목명 일치; AI 사용 위치·방법 기록 | **부분 충족**. ThirdParty 경로와 Mid 이력은 보존. Final·이름표는 없음. S30 이름표 스크립트도 현재 저장소에 없음 | Final 제작 후 이름표 부착, 외부 텍스처 원출처 확인, 보고서 양식 확보 |

p.10–12 공통 규칙: 수업·과제의 스크립트/그래프/메시/설정 그대로 사용은 해당 요구 무효. 이름·색·숫자만 바꾸거나 결과가 같은 리팩터링도 무효. **계산이나 결과의 실질적인 변화** 또는 자기 장면에 맞춰 새로 제작·설정한 도구 결과가 필요하다. 외부 텍스처는 가능하나 외부 모델·셰이더·스크립트·VFX는 그대로 요구 항목으로 세지 않는다. 외부 에셋을 자기 제작처럼 표시하면 전체 30점이 0점이다.

## 3. 기말 구현 계획

기존 밤 숲·벤치 크리처와 접근 연출을 유지한다. 기본 추가 사물은 **봉인석과 공양함 2개**, 별도 곡면은 **봉인천 1개**로 제한한다. 퀘스트·추가 UI·공간 음향·과도한 VFX는 필수 계획에서 제외한다. 아래 이름은 계획이며 구현 완료 표시가 아니다.

| 순서·의존성 | 구현 내용과 수업 대비 변화 | 코드 작업 / Editor 작업 및 완료 조건 |
|---|---|---|
| 1. 기준 장면 마련 | Mid를 보존하고 Final Scene을 별도로 저장. 기존 크리처·나무·불빛·보행·조명을 유지 | Editor: Mid Scene을 열어 `File > Save As`로 `Assets/Final/TheSilentPavilion_Final.unity`. Mid의 재생성 메뉴 사용 금지. 우선 현재 Play·참조·벤치 착석 확인. 새 Final용 자산만 Final에 배치하고 기존 Mid 원본 참조는 보존 |
| 2. 새 코드 메시 | 입구 옆 **층이 줄어드는 봉인석**. n각 단면의 층별 반경·수평 돌출·엇갈림으로 Creature의 연속 유기적 튜브와 다른 각진 사물 | 코드: `FinalSealStone.cs`에서 n·tierCount·높이·폭·단차를 노출. 예: n=8, tierCount=3일 때 측면만 48 triangles 이상, 덮개 포함 24 초과를 실제 검사. 면마다 별도 정점과 UV, Normals/Tangents. Editor: 암석 Base/Normal/AO 연결, n/층 수 변경으로 실루엣 변화 확인 |
| 3. ProBuilder 사물 | 정자 안 벤치 옆 **낡은 공양함**. 상자에서 바닥 받침·상부 테두리 등을 연속 Extrude하고 앞면과 모서리 조형 | Editor: `Tools > ProBuilder > ProBuilder Window`에서 단일 오브젝트로 제작. Extrude 2회 이상과 정점/edge 조작, 분리 도형 겹치기 금지. Scene/Prefab은 Final에 저장. 삼각형·Extrude 근거를 이 문서에 짧게 기록 |
| 4. 직접 조명 2종; 2번 메시 이후 | 수피: `D=(.5·N·L+.5)^2`의 Half Lambert와 `R=(1−N·V)^p`의 림을 따로 계산해 어두운 가지 실루엣을 보완. 석재: Lambert + `H=normalize(L+V)`의 Blinn-Phong, 월드 높이/표면 기울기 기반 젖음 마스크로 specular 세기·지수 변경 | 코드: `Final_BarkLighting.shader`, `Final_WetStoneLighting.shader`에 서로 다른 빛 계산, 감쇠·그림자·안개와 필요한 추가광 처리. 석재는 tangent-space Normal Map을 실제 조명 법선에 반영하고 AO도 사용. Editor: Final 전용 재질을 크리처/봉인석 등에 할당. 값 차이만인 두 셰이더가 되지 않도록 식과 결과 기록 |
| 5. 별도 곡면; 사물 위치 확정 후 | 공양함 옆 **처진 봉인천**. 서로 다른 두 cubic Bézier 곡선 C0(u), C1(u) 사이를 연결하고 `P=(1−v)C0+vC1−up·s·sin(πu)sin(πv)`로 내부 처짐을 추가 | 코드: `FinalSealCloth.cs`에서 제어점·처짐·분할 수·UV·인덱스 생성. S23의 4코너 bilinear 잎/캐노피와 다른 계산·실루엣. Editor: 양면 재질과 배치. 기본 5종과 별도 집계하고 지나친 천 시뮬레이션 추가 금지 |
| 6. 데칼·색보정·반사; 재질 완성 후 | 입구 바닥의 희미한 봉인 흔적 데칼. Mid 색감에서 조정한 Final Profile. 정자·랜턴이 기존 물웅덩이/금속에 반사되도록 새 Probe | Editor: `GameObject > Rendering > URP Decal Projector`로 새 텍스처·Final 데칼 재질 지정(버전에 따라 Rendering 하위 명칭 확인). Mid Profile을 복제해 `Assets/Final/Final_Profile.asset`에 저장하고 Final Volume에 연결. Bloom 외 Color Adjustments/Vignette를 장면에 맞춰 조절. `GameObject > Light > Reflection Probe`를 새 배치, 영향 범위·중심·Box Projection·베이크와 반사 수신 표면 확인. 기존 PC Feature를 우선 사용하고 공용 파이프라인 임의 변경 금지 |
| 7. 곡선 관람 경로; 모든 대상 배치 후 | 외부 접근 → 봉인석/바닥 데칼 → 공양함/봉인천 → 벤치 크리처 → 젖은 표면 반사·불빛. 새 제어점으로 통로와 지붕 충돌을 피함 | Editor: Splines의 새 경로 생성·제어점 배치, 관람 카메라 연결. 코드: 필요 시 FinalCameraPath.cs에서 속도·시선 보간과 1인칭 전환만 처리. 수동 컨트롤러와 경로가 같은 카메라를 동시에 제어하지 않도록 함. 근거리 조명 reveal의 player 참조가 관람 위치를 따르는지도 검증 |
| 8. 채점 준비·동결 | 이름표·2분 영상·발표자료·최종 참조 확인 | S30 이름표 스크립트 입수 후 대상마다 부착, L 토글과 보고서 항목명 일치. 영상 첫 30초에 이름표로 대상 확인, 이후 관람 경로. 기말 Scene과 모든 의존 에셋/.meta를 검토 후 12/13 23:59 이전 제출. 이 단계의 구현/commit/push는 아직 수행하지 않음 |

작업 의존성은 **기준 장면 → 두 사물 → 조명/곡면 → 데칼·Profile·반사 → 카메라 → 이름표·영상·제출 검증**이다. 구현 후 기법이 실제 Scene에 연결되고 Play·시각 비교까지 끝나야 상태를 갱신한다. 개발 목표는 12/10까지 필수 기능을 완성하고 이후 촬영·자료 준비에 집중하는 것이다.

## 4. 평가·제출 일정

안내 p.3·13–21 기준, 아래 시각은 한국 시간이며 현재 연도는 2026년이다.

| 날짜 | 할 일·제출 조건 |
|---|---|
| 12/10(목) | S29 최종 작업 시간 |
| **12/13(일) 23:59** | 발표자료·장면 영상 사이버캠퍼스 제출, CG_2371068 저장소 GitHub push·장면 확정. **이후 커밋은 채점 미반영** |
| 12/15(화) | S30 최종 발표·갤러리 워크, 의무출석. 충전한 노트북과 미리 연 기말 Unity 장면 준비 |
| 12/16(수) 23:59 | 대면 4개 + 그룹 밖 온라인 3개 코멘트, 구글 폼 제출 |
| 12/17(목) | 작성자 이름을 지운 받은 코멘트 전달 |
| 12/20(일) 23:59 | 받은 코멘트 반영을 담은 `CG_Final_2371068_이름.pdf` 최종 보고서, 사이버캠퍼스 제출 |

- 발표자료: 사이버캠퍼스 양식, 제목·컨셉·스크린샷·각 요구 항목을 장면 어디에 구현했는지. 12/15 발표와 온라인 코멘트에 사용.
- 영상: **약 2분, mp4, 16:9**, 앞 30초는 이름표를 켜고 채점 대상을 하나씩 제시. 이후 이름표를 끄고 자유 장면/곡선 카메라로 소개 가능. 중간 58초 영상은 기말 제출 영상의 대체물이 아니다. Windows 녹화 안내는 Win+Alt+R.
- 이름표(p.14): `[구분] 항목 이름: 내가 만든 것`, 예 `[기말] 코드 메시: 층이 줄어드는 봉인석`. Play 중 L 토글. 보고서 점검표의 항목 이름과 일치시킨다. 현재 S30 폴더/스크립트가 없어 입수 필요.
- Git 제출(p.16): Final Scene과 사용 스크립트·셰이더·재질·텍스처/.meta까지 포함. 기존 Mid를 참조하는 자산도 저장소에서 재현되어야 한다. 원격에서 Assets/Final·Assets/ThirdParty 확인, 제출 시 Changes/Push 상태 점검. 기존 사용자 생성 csproj 변경은 제출 변경과 구분한다.
- 보고서(p.17): 지정 양식에 **1. 개요 / 2. 요구사항 점검표 / 3. 기법 상세 / 4. 받은 코멘트와 반영 / 5. 출처**. 실제 계산과 수업 대비 차이를 설명. 개요는 포트폴리오로 독립 이해 가능하게 쓰고 루트 README에 옮기기를 권장한다. 보고서 양식·발표 양식은 아직 확보하지 않았다.
- 갤러리 워크(p.19): 무작위 5인 대면 그룹, 1인 12분(발표 5분·질문/코멘트 4분·교대 3분). 그룹은 당일 수업 시작 때, 온라인 대상은 사이버캠퍼스 피드백으로 안내.
- 코멘트(p.20): 좋은 점·다듬을 점 각각 기술/요구 항목 1개 이상을 구체적으로 언급. 대면은 질문·들었던 답 한 줄 추가(교수자만 열람). 받은 사람의 유용성 평가를 작성자 점수에 반영.
- 의무출석(p.21): 유레카 출석인정 신청을 받지 않음. 결석하면 기법·완성도·컨셉 합계 **20점은 0점**, 보고서 10점은 평가하며 코멘트는 최저점.

| 평가(p.18) | 배점 | 근거 |
|---|---:|---|
| 기법 반영도 | 10 | 중간·기말 요구 충족; 12/13 장면·영상 |
| 완성도와 디테일 | 6 | 오브젝트·조명·재질의 조화, 요구보다 깊은 구현; 12/13 장면·영상 |
| 컨셉과 기획 | 4 | 일관된 장면 컨셉; 발표자료·보고서 개요 |
| 보고서 | 10 | 양식 충실 3 + 실제 계산과 일치하는 코드 설명 5 + 코멘트·반영 2 |

총 30점. 코멘트는 별도로 총점에 −2.5~+2.5점. 외부 에셋의 자기 제작 허위 표시는 전체 기말 0점.

## 5. Git 준비 상태

2026-12-04 `git fetch --all` 성공 후 확인:

- 현재 **final**, HEAD `063f9d8`. `main` 및 `origin/main`과 동일(0 ahead / 0 behind). 이미 기말 작업에 적절하므로 새 브랜치를 만들지 않았다.
- **final의 upstream은 origin/main**이다. 이름이 같은 원격 `origin/final`의 HEAD는 `d37d440`이며, 로컬 final은 그보다 **3 ahead / 0 behind**다. 따라서 origin/main 대비 미전송 커밋은 없지만 origin/final 대비 커밋 3개는 아직 없다. 제출 대상 확인 전 upstream 변경이나 push를 하지 않는다.
- origin: `https://github.com/EWHA-CG-2026Q3/CG_2371068.git`. 폴더·학번 2371068과 일치하는 수업 조직 저장소 주소다. 실제 최종 제출 브랜치는 안내 PDF에 특정되어 있지 않아 확인 필요.
- 원격 Mid `a57ce57`은 현재 HEAD의 조상이다. `17166a9`(Mid-1), `9073f9d`(Mid-2), `03949c5`(Mid-fin), `a57ce57` 및 merge 이력이 보존되어 있다.
- 시작 시 사용자 변경: 추적 중인 `Assembly-CSharp-Editor.csproj` 수정(8줄 추가), 미추적 `Assets/Mid/Documentation/CG_기말안내.pdf`와 .meta. 둘 다 보존했다.
- 미해결 index conflict 없음. 준비 작업의 문서·정리 변경은 unstaged 상태로 남기며 commit/push/merge/reset하지 않았다.
- `.gitignore`는 Library/Temp/Obj/Build/Builds/Logs/UserSettings와 *.csproj/*.sln을 제외한다. **기존 추적 중인 Assembly-CSharp-Editor.csproj와 CG_2371068.slnx는 예외로 계속 추적된다**. *.slnx 패턴도 없다. 현재 사용자 csproj 변경 보호를 위해 추적 해제나 .gitignore 변경은 하지 않았다. 이후 별도 결정 시 생성 프로젝트 파일 추적 해제 및 *.slnx 추가 검토.
- Assets의 추적 파일 전수 검사에서 필요한 .meta 추적 누락 0, 현재 GUID 중복 0, 고아 .meta 0. Package 참조는 Assets 내부 GUID 부재와 구별해야 한다.
- 추적된 10MiB 이상 파일: 중간 MP4 약 17.47MiB, 중간 unitypackage 약 42.88MiB, S18.unitypackage 약 23.03MiB, S25.unitypackage 약 14.06MiB, ThirdParty.unitypackage 약 40.53MiB, S25 ReflectionProbe EXR 약 14.49MiB, 암석 Normal Map 약 11.46MiB. 수업 원본·실사용 텍스처·베이크 결과는 보존했다. 위 중간 MP4와 unitypackage는 이후 사용자 요청으로 작업 트리에서 삭제했다. Git 이력 정리는 수행하지 않는다.

## 6. 구현 상태와 출처 기록

아래를 구현할 때마다 갱신한다. 별도의 진행 일지를 늘리지 않는다.

| 구현 완료 항목 | 실제 적용 기법·파일·장면 대상 | 수업 대비 바뀐 계산/결과 | 실행·시각 검증 / 남은 일 |
|---|---|---|---|
| 기존 Mid 구현 보존 | Creature 튜브 메시·직접 행렬, 분기 숲, Wisp 운동, 접근 조명·잡음·보행 | 단순 도형이 아닌 가지 생물과 분기 숲, 골반 기준 상체 변형, 독립 타원 운동 | 2026-11-08 기록 요약 보존, 원본 제출물·이미지는 정리 완료; 이번에는 정적 확인. Matrix4x4 인정 확인과 현재 Play 필요 |
| 초기 작업 준비(2026-12-04) | 21쪽 안내 분석, Scene→asset GUID 추적, Git 원격 점검, docs 문서와 루트 AGENTS 정리 | 해당 없음; 신규 기말 기능은 구현하지 않음 | 사용자 변경·Mid·수업 실습 보존. 위 순서로 구현 시작 |
| 기말 신규 구현 | 아직 없음 | 구현 때 수업 원리·새 계산·결과를 명시 | 위 체크리스트와 함께 갱신 |

| 외부/참고 자료 | 현재 사용 위치와 구분 | 확인한 출처 / 남은 확인 |
|---|---|---|
| Pavilion v1.1 (외부 모델·벤치·램프·목재/지붕) | `Assets/ThirdParty/Pavilion`; Mid 환경과 복사 램프 메시. 직접 만든 필수 메시로 주장하지 않음 | 로컬 `Pavilion.pdf`의 IGBlocks 연락처, .meta AssetOrigin의 productId 85680·packageName Pavilion·version 1.1 확인. 원구매/배포 페이지와 라이선스 상세는 미확인 |
| rough-igneous-rock 텍스처 | `Assets/ThirdParty/Textures/rough-igneous-rock-*`; Mid 지면은 albedo/normal 참조, AO 파일은 있으나 현재 그 재질에 연결되지 않음 | 작성자·다운로드 URL·라이선스의 로컬 근거를 찾지 못함. 파일명으로 출처 추정 금지. 기말 재사용 전 확인 |
| 기타 ThirdParty 텍스처와 S23/References 사본 | 수업 실습 보존. Mid의 의존으로 확인한 것과 구별 | Final에 실제 사용할 때 원출처·라이선스 확인. 사본을 임의로 ThirdParty로 이동하면 기존 GUID 참조가 깨질 수 있어 현 상태 유지 |
| 수업 코드 | S03–S04 정점/와인딩, S09–S10 행렬, S19–S20 조명, S22–S23 곡선/패치, S25 데칼·반사 등 | 수업 출처를 기법별로 표시하고 단순 복사를 새 구현으로 계산하지 않음 |
| AI 활용 | 이번 Codex 작업: 안내 PDF·코드·YAML 분석, Git 진단, 정리 후보 판별, FINAL_PLAN/AGENTS/README 작성 및 정리 실행 | 이번 단계에는 AI 생성 이미지·외부 다운로드·기말 기능 구현 없음. 후속 요청에 따라 일반 문서를 docs로 이동하고 과거 Submission 폴더·Preview 이미지를 삭제함. 기존 Mid 코드의 AI 관여 범위와 이전 프롬프트는 현재 증거만으로 확정하지 않음. 최종 보고서 p.17의 5. 출처에 이번 사용 위치·방법 및 이후 활용을 누적 기록 |

다음 확인: 현재 Mid Play와 실제 Quality, Matrix4x4 타입 기준 인정 여부, 외부 암석 텍스처 원출처, 사이버캠퍼스 발표·보고서 양식과 S30 이름표 스크립트, 실제 Git 제출 브랜치. 불명확한 항목을 임의로 충족 처리하지 않는다.


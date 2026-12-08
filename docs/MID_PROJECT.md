# The Silent Pavilion — 침묵의 정자

늦은 밤 숲속 정자에 접근하면 왼쪽 기존 벤치에 앉은 뒤틀린 나무형 크리처가 서서히 드러나는 1인칭 탐색 장면이다. 상체 호흡과 흔들림, 떠다니는 불빛, 낮은 안개와 짧은 화면 잡음으로 불길한 분위기를 만든다.

`Assets/Mid`는 **중간 프로젝트 구현 보존본**이다. 기말 안내 기준, 전체 현황·의존 관계, 기말 체크리스트와 구현 계획은 docs의 [FINAL_PLAN.md](FINAL_PLAN.md)에 통합한다. 지속적인 작업 원칙은 [AGENTS.md](../AGENTS.md)를 따른다. 새 기말 기능은 `Assets/Final`에 구현한다.

## 실행과 Editor 메뉴

- Unity **6000.3.23f1**, URP **17.3.0**, Input System **1.20.0**.
- `Assets/Mid/Scenes/TheSilentPavilion.unity`를 열고 Play. Game 화면을 클릭하면 마우스 고정, WASD/방향키 이동, 마우스 시점, Esc 해제.
- 현재 프로젝트 Build Scene List에는 SampleScene만 등록되어 있어 위 장면을 직접 열어야 한다.
- `Tools > Mid > The Silent Pavilion > 01 Open or Create Scene`: 기존 장면이 있으면 연다. 없으면 새로 생성한다.
- `02 Rebuild Generated Scene`: **Mid 장면과 생성 에셋을 다시 쓴다**. 기존 수정 보존이 필요하면 먼저 다른 이름으로 저장한다. 단순 확인을 위해 실행하지 않는다.
- `03 Validate Scene`, `04 Capture Preview Images`: 장면 검사·미리보기 생성. `05 Apply Lighting and Bench Revision`, `06 Apply Branch Creature and Walking`, `07 Final Audit and Lantern Placement`는 장면/에셋을 수정한다. 저장된 Mid 장면에는 당시 보정이 이미 적용되어 있다.
- `08 Record Submission Video (58 seconds)`: 중간 제출용 임시 카메라·자막으로 다시 녹화한다. 기말의 곡선 카메라나 2분 제출 영상 대체용이 아니다.
- 기존 검사·녹화 도구는 필요 시 `Documentation`/`Submission`에 과거 형식 산출물을 다시 생성한다. 사용 직후 임시 산출물을 정리하고 Git에 추가하지 않는다.

## 직접 구현한 대상과 코드

아래 경로는 `Assets/Mid` 기준이다.

| 대상 | 코드·생성 자산 | 구현 |
|---|---|---|
| 착석 크리처 | `Scripts/Geometry/MidCreatureMesh.cs`, `MidMeshBuilder.cs`, `Prefabs/GeneratedMeshes/Mid_Creature_*.asset` | 반복문으로 곡선 단면 링·삼각형·UV 생성. 비틀림과 능선, 갈라진 몸통·긴 목·가지 손가락·수관 형태 머리. `RecalculateNormals/Tangents` 호출 |
| 직접 행렬 호흡 | `Scripts/Transforms/MidMatrixMath.cs`, `MidCreatureBreathing.cs` | float[4,4] 행렬을 직접 생성·곱셈·정점 변환. `M=T(pivot)·Rz·Rx·S·T(-pivot)`. 상체와 눈에 적용하고 하체 고정. 원본 정점을 매 프레임 사용하고 런타임 복제본만 수정 |
| 뒤틀린 나무 | `Scripts/Geometry/MidTwistedTree.cs` | 크리처와 다른 줄기·분기·뿌리 형태, 고정 seed 숲. 필수 크리처와 구분한 추가 기하 항목 |
| 독립 불빛 | `Scripts/Transforms/MidWispMotion.cs` | 부모 기준 타원 궤도와 수직 운동을 직접 계산. 크리처 호흡과 독립 |
| 보행·발소리 | `Scripts/Player/MidFirstPersonController.cs` | 실제 이동 거리로 보폭 위상 계산, 가감속·작은 시점 흔들림·기울기, 잡음과 저주파로 합성한 발소리 |
| 접근 조명·눈 | `Scripts/Effects/MidAtmosphere.cs` | 거리 기반 보조광, 랜턴 깜빡임, 눈 Emission을 서서히 변화 |
| 접근 잡음 | `Scripts/Effects/MidProximityStatic.cs`, `Shaders/Mid_ScreenStatic.shader` | 5.5m 안쪽에서 약 .16초의 간헐적 잡음·주사선. 입력을 막지 않는 UI 오버레이 |
| 낮은 안개 | `Shaders/Mid_GroundMist.shader` | 월드 좌표 노이즈를 시간에 따라 움직이는 투명 평면. 볼류메트릭 레이마칭은 아님 |

`MidMeshBuilder.AddTube`는 Catmull–Rom 중심 C(t)에 단면 기저 N/B를 두고 `P=C+r(cosθ N+flatten·sinθ B)`를 계산한다. 이전 단면 법선을 새 접평면에 투영해 갑작스러운 프레임 뒤집힘을 줄인다. 경로·단면의 이중 반복과 비틀림·반경 변형으로 수업 기본 도형과 다른 생물·나무를 만든다.

Scene은 개별 오브젝트가 생성 Mesh asset을 직접 참조한다. `Prefabs/Mid_SeatedCreature.prefab`은 별도 제작용 프리팹이며 현재 Scene의 직접 프리팹 인스턴스는 아니다. 미참조로 보인다는 이유만으로 제작용 자산을 삭제하지 않는다.

## 기존 배치와 재질 보존

- 외부 정자/벤치와 램프: `Assets/ThirdParty/Pavilion/Prefabs/Pavilion.prefab`, `Lamp.prefab` 및 원본 FBX·텍스처 재사용. 직접 생성한 필수 메시와 구별한다.
- 별도 의자는 없으며 정자 원본의 왼쪽 벤치를 사용한다. `MidSceneRevision`이 좌판/바닥을 측정해 골반·발 높이와 안쪽을 향하는 자세를 맞춘다.
- `MidLanternPlacement`는 복사한 갓 메시를 정규화하고 지붕 아래에 배치한다. 전구와 실제 Point Light를 같은 위치에 맞추며 줄은 조명 그룹 아래에 둔다. 원본 FBX는 변경하지 않는다.
- `Mat_Mid_OldChairWood`는 현재 버려진 목재에 사용되므로 이름만 보고 지우지 않는다.
- `Shaders/Mid_CreatureBark.shader`는 목재 텍스처 명도와 절차적 홈을 구성하고 URP `UniversalFragmentPBR`에 조명 계산을 맡긴다. 직접 빛 계산 셰이더로 주장하지 않는다.
- `Materials/Mid_NightVolume.asset`: 노출 .95, 대비 7, 채도 -22, Vignette .24, ACES, Bloom .48. 차가운 밤 배경과 따뜻한 랜턴을 유지한다.
- 물웅덩이는 URP Lit의 매끄러운 재질이다. 이 Mid 장면에는 Reflection Probe·평면 반사·SSR 구현이 없다. 먼지는 ParticleSystem이며 VFX Graph가 아니다.
- 크리처는 여러 절차적 가지 표면의 구성이고 리깅/스킨드 메시가 아니다. 투명 안개 평면에는 정렬 한계가 있다.

## 검증 범위와 보존 자료

2026-11-08의 중간 검증 기록에는 실제 Unity 생성·Play·렌더 검사, 벤치 착석·정자 진입·행렬 검산이 있었다. 당시 수치와 적용 상태의 요약은 docs/FINAL_PLAN.md에 보존했다. **2026-12-04 이번 준비 작업은 코드·직렬화 참조 검사와 과거 이미지 확인이며, 현재 Unity 실행·시각적 재검증을 수행하지 않았다.** 실제 키보드·마우스, 발소리 청취, 최종 밝기는 Editor에서 확인해야 한다.

- 사용자 요청에 따라 과거 Submission 폴더 전체(제출 PDF·MP4·unitypackage, 발표 대본, 스크린샷, 제출 문서 생성 도구)와 Documentation/Preview 이미지를 삭제했다.
- 재생성 가능한 배치/검증 로그와 과거 Git 제출 명령·중복 검수 문서는 정리했다. 구현·검사 도구 코드는 유지했다.
- 기말에는 PDF p.5의 Matrix4x4 표기와 현재 float[4,4] 직접 구현의 인정 여부를 확인한다. 과거 PASS 기록만으로 기말 충족을 확정하지 않는다.


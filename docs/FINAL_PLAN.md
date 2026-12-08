# The Silent Pavilion — 기말 구현

기준일 2026-12-08 (한국 시간). 기말 인정 기준과 제출 조건은 [CG_기말안내.pdf](../Assets/Mid/Documentation/CG_기말안내.pdf) 21쪽을 기준으로 한다. 기존 Mid의 구조와 작업 내역은 [MID_PROJECT.md](MID_PROJECT.md)를 참고한다.

## 장면과 조작

[TheSilentPavilion_Final.unity](../Assets/Final/Scenes/TheSilentPavilion_Final.unity)를 열고 Play를 누른다. Game 뷰 클릭 후 WASD와 마우스로 탐색하고 Esc로 커서를 해제한다. T로 관람용 카메라 경로를 시작하거나 취소한다. L로 채점 대상 이름표를 전환한다. PC Quality의 URP 카메라를 기준으로 제작했다.

기말 장면은 밤 숲, 정자, 벤치에 앉은 나무형 크리처를 유지한다. 입구의 목재 가면과 구속틀, 정자를 잠식한 뿌리, 나무 사이에서 깜빡이는 붉은 눈을 따라 시선을 유도한다. 벤치에 가까워지면 호흡 중인 크리처의 고개가 돌아가고 상악과 하악이 크게 벌어지며, 실제 렌더 화면이 간헐적으로 틀어진다.

## 요구사항 점검표

| 보고서·이름표 항목 | PDF 기준 / 장면 및 파일 | 구현과 수업 대비 차이 |
|---|---|---|
| 오브젝트 5종 | p.4, 6. 크리처, 뒤틀린 나무, 불빛, 목재 가면, 목재 구속틀 | 앞의 3종은 Mid 직접 제작을 유지했다. 뿌리는 별도 곡면으로 집계한다. |
| [중간] ① 반복문 메시: 착석한 나무형 크리처 | p.5. Mid의 MidCreatureMesh, MidMeshBuilder, 생성 Mesh, FinalCreature | 곡선 단면의 꼬인 가지와 갈라진 몸통을 유지하고 Final에서 정점에 불규칙한 요철과 얼굴 변형을 추가한다. |
| [중간] ④ 변환: 골반 기준 Matrix4x4 호흡 | p.5. Scripts/Effects/FinalCreature.cs | Unity Matrix4x4의 이동·회전·비균일 크기를 골반 피벗 기준으로 곱한다. 고개는 별도의 목 피벗 행렬과 정점 높이 가중치로 변형한다. |
| [중간] 추가 요소: 분기하는 나무 | p.4–5. MidTwistedTree 및 쓰러진 나무 | 착석 몸통과 다른 줄기·분기·뿌리 반복 메시를 유지한다. |
| [중간] 오브젝트: 떠다니는 불빛 | MidWispMotion 및 기존 조명 | 독립 타원 운동과 수직 진동을 유지한다. |
| [기말] 코드 메시: 비대칭 목재 가면 | p.7. Scripts/Geometry/FinalMask.cs, Meshes/Mask.asset, Materials/CarvedMask.mat, Fine Grained Wood | 비대칭 앞면과 두께를 가지며 기본 36분할에서 6,404삼각형이다. 위치 기반 코·광대·턱 굴곡과 관통하는 눈·입을 코드로 만든다. 면별 정점 분할과 UV, 법선, 접선을 생성하고 Inspector에서 폭·높이·해상도·비대칭을 편집한다. |
| [기말] ProBuilder 메시: 낡은 목재 구속틀 | p.7. Final 장면의 Warped wooden restraint stocks | 기본 상자의 양 끝 면을 각각 두 번 Extrude했다. 바깥 단면을 들고 늘리며 정점을 휘어 하나의 ProBuilder 메시로 저장했다. |
| [기말] ⑤ 조명 1: 이끼와 균열 수피 | p.8. Shaders/FinalBark.shader, Materials/CreatureBark.mat·CarvedMask.mat | Half Lambert의 제곱, 시선 기반 림과 반사벡터 하이라이트를 직접 계산한다. 월드 이끼 마스크, UV 균열과 노멀·AO를 결합한다. |
| [기말] ⑤ 조명 2: 축축한 정자 목재 | p.8. Shaders/FinalRottenWood.shader, Materials/Weathered 재질 | 방향별 확산색과 Half Vector 기반 Blinn-Phong 반사를 직접 계산한다. 월드 위치로 만든 습기·부패 마스크가 반사 지수와 세기에 작용한다. |
| [기말] ⑥ 곡면 메시: 기둥을 잠식하는 뿌리 | p.6–7. Scripts/Geometry/FinalRoots.cs, Meshes/Root.asset | 타원 나선, 독립적인 높이 변화, 점차 좁아지는 다섯 능선 단면으로 곡면을 만든다. S23의 네 모서리 패치 및 Mid의 중심선 접평면 튜브에서 달라진 계산이다. |
| [기말] ⑥ 카메라 경로: 숲에서 벤치까지 (T) | p.8. Scripts/Camera/FinalTour.cs, Player camera | 월드 좌표와 시선 제어점을 Catmull–Rom 보간한다. 위치는 호 길이로 샘플링하고 시선 회전을 제한한다. 평가 대상에서 서서 보며, 끝나거나 취소하면 수동 탐색 상태를 복원한다. |
| [기말] 심화 데칼: 바닥에 끌린 흔적 | p.9. Shaders/FinalStain.shader, Textures/DragStain.png, Materials/StainDecal.mat | 카메라 깊이에서 복원한 월드 위치를 프로젝터 박스에 투영한다. 바닥 법선과 불규칙한 번짐·끌림 무늬로 알파를 제한한다. |
| [기말] 심화 포스트프로세싱: 야간 색보정과 비네트 | p.9. Rendering/Final_Profile.asset | Final 전용 Volume Profile에서 노출, 대비, 채도, 필터, 비네트를 조정한다. |
| [기말] 심화 반사: 물웅덩이와 정자 | p.9. Pavilion and approach reflection, Shaders/FinalPuddle.shader, Textures/PavilionReflection.asset | 정자와 입구를 포함하는 새 Reflection Probe의 박스 범위와 HDR 큐브맵을 기존 물웅덩이 재질이 샘플링한다. |
| 이름표 | p.14. Scripts/Camera/FinalNameTag.cs | 장면의 채점 대상별 이름표를 배치했다. 위 항목명을 최종 보고서에 그대로 사용한다. |

## 공포 연출과 렌더링

- 관람 경로는 Catmull–Rom 구간마다 40점의 누적 호 길이를 기록하고 이동 거리를 곡선 매개변수로 역변환한다. 최고 보행 속도 0.84m/s, 시선 회전 제한 39°/s를 적용했다. 가면·구속틀·데칼·크리처 앞에는 정지 구간을 두고 이동 거리 0.69m마다 발소리와 작은 시점 움직임을 동기화한다. T로 취소하거나 경로가 끝나면 시작할 때의 수동 탐색 위치와 회전을 복원한다.
- 크리처의 시선과 골반 호흡은 Matrix4x4를 유지한다. 상악은 눈 아래에서 거의 고정되고 하악은 턱 관절에서 최대 62° 회전하며 아래로 길게 이동한다. 위아래 나무 치아는 각각 턱의 자식이다. 두 입 가장자리를 잇는 검붉은 막이 늘어나며 중앙 공동은 어둡게 보인다.
- 15쌍의 눈을 실제 나무 메시의 줄기와 갈라진 부분에 맞춰 배치했다. 깊이 검사되는 쿼드는 시선을 따라 방향만 조정하고, 깜빡임과 거리에 따라 고정된 자리에서 알파와 발광이 변한다. FinalWatcher.shader의 프리멀티플라이드 블렌딩과 작은 후광으로 중심의 붉은색을 유지한다.
- Full Screen Pass는 Final Renderer에서 렌더링한 프레임을 다시 샘플링한다. 접근과 턱에 맞춰 RGB 분리, 가로 줄 이동, 그레인이 짧게 나타난다.
- 물웅덩이 재질은 Final 반사 프로브의 위치에서 실제 정자·숲을 여섯 방향으로 캡처한 HDR 큐브맵을 사용한다. 프로브의 박스 범위와 잔물결 법선으로 샘플 방향을 계산하고 시선 각도로 반사 강도를 바꾼다.
- 턱의 첫 열림과 큰 회전에는 각각 삐걱임과 목재 파열음을 3D로 재생한다. 턱·글리치·숲의 기존 음량을 유지했다.

- 정자 입구는 급한 계단 모서리와 높이 0.652m의 마루 경계에서 접지가 끊길 수 있었다. Final 장면에 계단 전체와 마루를 잇는 보이지 않는 경사 및 상단 연결 Collider를 배치했다. CharacterController의 Step Offset 0.35m와 Skin Width 0.035m, 기존 시각 메시와 충돌체는 유지했다.
- Scripts/Camera/FinalFootsteps.cs가 아래 레이캐스트로 마루·계단·경사면을 판별한다. 수동 보행과 T 관람 모두 같은 함수에서 흙길의 MuddyStep1–3 또는 새 합성 목재음 TimberStep1–3을 골라 피치·음량을 달리한다. 일부 발자국에 재사용한 JawCreak_483354 음원을 작게 섞는다.
- 가면 뒷면을 실제 줄기 표면에 맞추고 정지 카메라와 이름표를 함께 조정했다. CarvedMask.mat의 색·림·반사광을 낮췄으며 기존 나뭇결 맵과 수피 조명 계산을 사용한다.

## Final 파일 구조

- `Scenes/` 기말 장면, `Rendering/` URP Renderer와 Volume Profile
- `Scripts/Camera/` 관람 카메라, 발밑 표면별 발소리와 이름표, `Scripts/Effects/` 크리처·턱·붉은 눈, `Scripts/Geometry/` 가면·뿌리
- `Materials/`, `Shaders/`, `Meshes/`, `Textures/`, `Audio/` 재질·셰이더·저장 메시·데칼과 반사 캡처·생성 음원
- `Editor/` 가면 파라미터 수정 시 저장 메시를 갱신하는 Inspector
- 외부 2K 맵은 `Assets/ThirdParty/PolyHaven/<asset id>/`에 둔다.

## 출처와 AI 사용

정자 구조는 IGBlocks Pavilion v1.1의 기존 수업 환경을 사용한다. 로컬 자료는 `Assets/ThirdParty/Pavilion/Pavilion.pdf` 및 AssetOrigin productId 85680이다. 외부 모델은 아래 평가용 코드 메시와 ProBuilder 모델의 제작에 사용하지 않았다.

아래 외부 맵은 모두 Poly Haven 공개 API에서 받은 2K 자료다. Base는 sRGB, Normal은 Unity Normal Map, AO와 Roughness는 선형으로 가져왔다. 지면과 금속의 ARM은 Unity용 Metallic(R)·AO(G)·Smoothness(A)로 재패킹했다. 기존 출처 미확인 암석 지면 텍스처는 Final 장면에서 Mud Forest로 교체했다. [Poly Haven CC0 라이선스](https://polyhaven.com/license)

| 출처 | 제작자 | 적용 지점과 맵 |
|---|---|---|
| [Tree Bark 03](https://polyhaven.com/a/tree_bark_03) | Rob Tuytel | 크리처 수피·턱·뿌리, Base·Normal·AO·Roughness |
| [Bark Brown 02](https://polyhaven.com/a/bark_brown_02) | Rob Tuytel | 숲의 나무·쓰러진 추가 평가 나무, Base·Normal·AO·Roughness |
| [Moss Wood](https://polyhaven.com/a/moss_wood) | Rob Tuytel | 정자 이끼 면과 목재 마스크, Base·Normal·AO·Roughness |
| [Weathered Brown Planks](https://polyhaven.com/a/weathered_brown_planks) | Dimitrios Savva, Rico Cilliers | 정자의 노후 목재 면, Base·Normal·AO·Roughness |
| [Fine Grained Wood](https://polyhaven.com/a/fine_grained_wood) | Rob Tuytel | 비대칭 코드 가면·턱 치아, Base·Normal·AO·Roughness |
| [Medieval Wood](https://polyhaven.com/a/medieval_wood) | Rob Tuytel | ProBuilder 목재 구속틀, Base·Normal·AO·Roughness |
| [Mud Forest](https://polyhaven.com/a/mud_forest) | eye-candy.xyz | 숲 지면, Base·Normal·UnitySurface |
| [Rusty Iron](https://polyhaven.com/a/rusty_iron) | Amal Kumar | 랜턴 금속과 걸이, Base·Normal·UnitySurface |

아래 CC0 원본 네 개는 사용자가 내려받아 제공했다. 원본과 .meta는 Assets/ThirdParty/Freesound/Sources에 보관했다. 장면은 Assets/ThirdParty/Freesound/Clips의 편집본을 사용한다. 효과음은 필요한 구간을 잘라 피크와 전후 페이드를 조정했고, 환경음은 3–51초 구간의 양끝을 겹쳐 이어지는 스테레오 루프로 편집했다. 흙길 발소리는 Final/Audio의 기존 합성 음원을, 목재 발소리는 새 합성 음원과 아래 삐걱임 편집본을 사용한다.

| 사용한 원본 | 제작자와 CC0 원본 페이지 | Unity 장면 클립 |
|---|---|---|
| R27-16-Wood Splinters and Creaks.wav | [craigsmith](https://freesound.org/people/craigsmith/sounds/483354/) | JawCreak_483354 (1.43초) |
| snapped wood | [markdalderup](https://freesound.org/people/markdalderup/sounds/624150/) | TimberSnap_624150 (1.28초) |
| Night ambience in Japanese forest, strong wind, some rain drops on cement | [tcpp](https://freesound.org/people/tcpp/sounds/223960/) | NightForest_223960 (46.3초 스테레오 루프) |
| Glitch sound, static noise | [scenes](https://freesound.org/people/scenes/sounds/414918/) | StaticFlicker_414918 (0.29초) |

참고한 수업 원리는 S03–S04 메시, S09–S10 행렬, S19–S20 직접 조명, S22–S23 곡선·곡면, S25 데칼·반사, S26 ProBuilder, S28 Volume이다. Codex는 C#·HLSL과 메시·합성 WAV 생성, 외부 맵 선택과 적용, Unity 장면 수정과 검증, 실시간 캡처를 이용한 발표자료 구성 및 영상 자막 편집에 사용했다. 최종 보고서의 5. 출처에 이 사용 범위를 기록한다.

## 검증 결과

- Unity 6000.3.23f1, URP 17.3.0의 D3D11 Play 및 렌더에서 관람 경로 21.12m를 약 47초에 통과했다. 정지 포함 발소리 30회, 최고 속도 0.84m/s, 시선 회전 약 39°/s, 카메라 충돌 검사 0건이었다. 수동 탐색 복귀도 확인했다.
- 이전 구현에서 열린 턱·닫힌 턱·글리치·가면 화면을 확인했다. 이번 Play 검사에서는 근접한 눈이 위치를 유지하면서 어두워지고 멀어지면 다시 나타났다. 실제 녹화에서 붉은 중심과 나무 가림을 확인했다.
- 글리치와 물웅덩이 반사는 효과를 켠 프레임과 끈 프레임이 실제로 달랐다. 이름표 컴포넌트 13개와 L 키 켜기·끄기, 외부 맵 30개의 실제 의존성, 누락 스크립트 0건을 확인했다.
- 실제 Unity Play에서 수동 이동 컨트롤러에 네 가지 입구 좌우 위치의 전진·후진 입력을 공급했다. 네 번 모두 출입에 성공했고 샘플 간 최대 높이 변화는 0.036m였다. 흙 9회·목재 44회 발소리 분기를 확인했다. 수정 전에도 테스트한 두 경로는 통과했으며 사용자가 겪은 걸림 자체는 재현하지 못했다. 녹화에는 동일 발소리 처리를 사용하는 T 관람 경로를 포함했다.
- 저장 위치를 바꾼 에셋 41개의 .meta 내용과 GUID를 유지했다. 이전 산출물과 임시 검증 파일은 정리했다.

- 기말 PDF 4–9, 13–15쪽을 Final 장면과 대조했다. 가면 기본값 6,404삼각형과 면별 정점·UV·형태 파라미터 및 Base/Normal/AO, 단일 ProBuilder 메시 22면과 기존 Extrude 작업 기록, 두 조명 셰이더의 지원 여부, 뿌리·데칼·반사와 Bloom 외 Vignette 연결, 이름표 13개를 확인했다. 평가 항목의 최종 인정 여부는 채점에서 결정된다.
- 수정에 앞서 확인한 로컬 final과 GitHub origin/final은 모두 d5b41a6이었다. 이번 수정본은 작업 트리에 보관했다.

## 최종 제출 파일

- [편집 가능한 발표자료](../Submission/Final/CG_Final_2371068_발표자료.pptx)와 [제출용 PDF](../Submission/Final/CG_Final_2371068_발표자료.pdf). 제공된 양식의 안내 페이지를 제외한 6쪽에 실제 Unity Play 캡처를 사용했다. 항목 지도 9번은 벤치 오른쪽 뿌리를 옆에서 촬영하고 화살표로 표시했다.
- [장면 영상](../Submission/Final/CG_Final_2371068_장면영상.mp4). Unity Recorder로 Game View와 게임 사운드를 캡처했다. 1920×1080, 30fps, 스테레오 MP4, 1분 59.97초. 처음 30초에는 이름표를 표시하고 12개 평가 장면의 이름을 읽기 쉬운 자막으로 덧붙였다. 이후 이름표를 끄고 T 관람과 접근 연출을 담았다.
- [보고서용 실제 장면 이미지](../Submission/Final/Screenshots). 최종 보고서는 갤러리 워크의 피드백을 반영하는 일정에 맞춰 작성한다.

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
- 이름표(p.14): `[구분] 항목 이름: 내가 만든 것`, 예 `[기말] 코드 메시: 비대칭 목재 가면`. Play 중 L 토글. 보고서 점검표의 항목 이름과 일치시킨다. 현재 장면에는 같은 형식과 L 토글을 갖춘 FinalNameTag를 적용한다.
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

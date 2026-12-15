# 유니티 블로그 연재 인수인계

이 문서만 읽으면 다른 Claude 계정에서도 "유니티 기초" 연재를 다음 편부터 이어서 쓸 수 있게 정리했어요. 저장소 공통 규칙은 [../CLAUDE.md](../CLAUDE.md)에 있어요.

## 1. 지금 상태 (2026-12-15 기준)

- **강의**: 인프런 "[C#과 유니티로 만드는 MMORPG 게임 개발 시리즈] Part3: 유니티 엔진" (Rookiss), courseId `324817`
- **진도**: README의 Unity 진도표 14단원 중 **3단원(Transform)까지 완료**
  - 3단원은 두 편으로 나눴어요. **3편 = 플레이어 설정, Position, Vector3**, **4편 = Rotation, 입력 매니저, Input Manager와 Input System 비교**
  - 블로그 1편: https://jiny798.github.io/posts/unity-basics-01-setup/ (원고 `_posts/2026-12-14-unity-basics-01-setup.md`)
  - 블로그 2편: https://jiny798.github.io/posts/unity-basics-02-component-manager/ (원고 `_posts/2026-12-14-unity-basics-02-component-manager.md`)
  - 블로그 3편: https://jiny798.github.io/posts/unity-basics-03-position-vector3/ (원고 `_posts/2026-12-15-unity-basics-03-position-vector3.md`)
  - 블로그 4편: https://jiny798.github.io/posts/unity-basics-04-rotation-input-manager/ (원고 `_posts/2026-12-15-unity-basics-04-rotation-input-manager.md`)
  - 실습 코드: `Assets/Scripts/HelloUnity.cs`(1편), `Rotator.cs`, `Managers/Managers.cs`, `Practice/*`(2편), `PlayerController.cs`, `Practice/{MoveLogger,MyVector,VectorPractice,SpaceCheck,Chaser}.cs`, `ScriptTemplates/`(3편), `Managers/InputManager.cs`, `Managers.cs`(입력 매니저 추가), `PlayerController.cs`(구독 + Slerp), `Practice/{RotationPractice,TurnLogger,DelegatePractice,TurnInPlace,InputCompare}.cs`(4편)
- **다음 할 일**: 4단원 "Prefab" 수업 → 블로그 5편
  - 4편 끝에서 "손으로 만든 플레이어와 큐브를 설계도(프리팹)로 저장하고 코드로 찍어 내기"를 예고했어요.
  - 씬의 Player에는 `PlayerController`(입력 매니저 구독 + `Slerp` 버전)만 붙어 있고 Rotation은 0이에요.

### 앞 편에서 다음 편들에 넘긴 약속

글 안에서 "나중에 다룰게요"라고 한 내용이에요. 해당 편에서 꼭 챙겨요. (1편의 "컴포넌트, 매니저, static" 약속은 2편에서 지켰어요.)

| 약속 | 어디서 한 말 | 다룰 곳 |
|---|---|---|
| 프리팹: 손으로 만든 물체를 설계도로 저장하고 코드로 찍어 내기 | 4편 마무리 | **5편** (Prefab 단원) |
| `KeyAction` 구독을 **씬이 바뀔 때 빼기** (사라진 물체의 함수가 남는 문제) | 4편 3-4 경고 상자, 헷갈리기 쉬운 포인트 5 | Scene 단원 |
| 입력 종류가 늘면(마우스 등) `InputManager`도 같이 키우기 | 4편 4-5 | 마우스 입력이 필요한 단원 |
| 세부 매니저(리소스 등)를 늘릴 때도 **일반 C# 클래스**로 만들고 `Managers`가 들고 있게 하기 | 2편 2-2, 4편 3-3 | 매니저를 늘릴 때마다 |
| 캐릭터 모델(에셋 스토어, Package Manager의 My Assets)로 바꿔 끼우기 | 3편 1-1 | Animation 단원 |
| 큐브가 플레이어에 파고드는 문제(부딪히는 처리) | 3편 직접 해 보기 | Collision 단원 |
| `Managers`에 `static` 값이 늘면 `ResetStatics()`에서 같이 비우기 | 2편 4-2 | 매니저를 늘릴 때마다 |
| 씬을 바꾸는 방법, `DontDestroyOnLoad`와 매니저 중복 검사(`Awake`)가 실제로 쓰이는 장면 | 2편 3-3, 3-4 | Scene 단원 |
| Box Collider와 충돌 | 2편 1-2 | Collision 단원 |

3편에서 지킨 약속: Transform 위치와 키보드 이동(2편), `Time.deltaTime`의 뜻(2편 Rotator).
4편에서 지킨 약속: 회전과 움직이는 쪽 바라보기(2편, 3편), Input Manager와 Input System 직접 비교(1편, 2편, 3편), 세부 매니저를 일반 C# 클래스로(2편).

## 2. 연재 방식 ("우리만의 방식")

사용자와 정한 방식이에요.

1. **Claude가 편마다 초안을 써요.** 사용자가 읽고 확인해요.
2. **설치된 최신 버전(Unity 6.7 LTS) 화면과 동작이 기준**이에요. 강의 영상은 예전 버전이라 메뉴, 화면, 기본값이 다를 수 있어요. 다른 곳은 `> **버전 차이: ...**` 상자(`{: .prompt-warning }`)로 짚어 줘요.
3. **강의에 없어도 알면 좋은 내용을 적극적으로 더해요.** 단축키, 자주 하는 실수, Git 관리, 설정 위치, 실무 습관 같은 것들이에요.
4. 강의 내용은 무엇을 다룰지 정하는 데만 참고하고, **설명과 예제 흐름은 직접 새로 써요.** 강의 화면이나 문장을 옮기지 않아요.
5. **모든 화면은 사용자 PC의 Unity에서 직접 찍은 것**만 써요. 출력도 실제로 실행해서 나온 것만 써요.
6. 기능을 배울 때마다 "에디터에서 손으로 하는 법"과 "코드로 하는 법"을 같이 보여 주고, 반복해서 쓸 만한 것은 매니저 코드로 정리해 가요. 마지막에는 그 코드로 작은 RPG를 만들어요. (1편 "이 연재는 이렇게 진행해요"에 적은 약속)

### 강의 범위 확인하기

- 인프런 MCP가 연결되어 있으면 `get_curriculum`(courseId `324817`)으로 단원 목록을, `get_lecture_content`로 수업 요약을 볼 수 있어요. 요약은 **무엇을 다루는지 확인하는 용도**로만 써요.
- MCP가 없으면 사용자에게 이번 단원에서 다룰 범위를 물어봐요.

## 3. 환경

| 항목 | 값 |
|---|---|
| OS | Windows 11 Pro (PowerShell 5.1, Git Bash) |
| Unity Hub | 4.0.3 (`winget install --id Unity.UnityHub --exact`, MSIX 앱) |
| Unity 에디터 | 6.7 LTS `6000.7.0f1`, `C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe` |
| 에디터 모듈 | Windows(기본), WebGL, 문서 (합쳐서 약 15.7GB) |
| 코드 편집기 | Visual Studio 2026 Professional |
| 그 밖의 도구 | Python 3.11 + Pillow, Node 25, gh CLI |
| 블로그 미리보기 | Windows에 Ruby는 없고, **Docker Desktop**의 `ruby:3.4` 컨테이너로 Jekyll을 돌려요 (6-3 참고) |

- **Hub 4에는 명령줄(headless) 설치 기능이 없어요.** 에디터나 모듈 설치는 사용자에게 Hub 화면에서 해 달라고 부탁해요.
- 에디터는 명령줄 실행은 돼요. 예: `Unity.exe -batchmode -quit -projectPath <경로> -executeMethod <클래스.메서드>`

## 4. 실습 프로젝트 `unity/MMORPG-Part3`

- `Unity.exe -batchmode -createProject`로 만든 **빈 Built-In 렌더 파이프라인 프로젝트**예요. (글에서는 독자가 Hub의 빌트인 3D 템플릿으로 만든다고 안내했어요.)
- 패키지: 기본 모듈 + `com.unity.ide.rider`, `com.unity.ide.visualstudio`, `com.unity.inputsystem` 6.7.0(4편)이에요. Unity 6.7은 Input System을 **에디터 안의 내장 패키지**(`Editor/Data/Resources/PackageManager/BuiltInPackages`, lock 파일의 `"source": "builtin"`)로 들고 있어서 내려받지 않아요. **UI 단원 전에 `com.unity.ugui`를 추가**해야 해요. 템플릿으로 만든 독자 프로젝트에는 패키지가 더 많을 수 있어요.
- 입력: 4편부터 `activeInputHandler: 2` (**Both**). 코드는 아직 예전 방식(`Input.GetKey`)이고, `InputCompare`만 새 방식을 써요. New만 고르면 예전 `Input` 클래스가 오류를 내요(메시지는 `Unity.dll`에서 확인). 이 값은 에디터를 닫은 상태에서 `ProjectSettings.asset`을 고쳐 넣었어요 (에디터에서 바꾸면 재시작 창이 떠요).
- 플레이 모드: `EditorSettings.asset`의 `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 1`
  → 에디터 화면에서는 **Edit → Project Settings → Editor → Enter Play Mode Settings → When entering Play Mode = Reload Scene only**
  → 도메인 리로드를 건너뛰므로 **`static` 값이 플레이를 다시 시작해도 남아요.** 싱글톤 편에서 꼭 다뤄요.
- 씬: `Assets/Scenes/SampleScene.unity`
  - Main Camera, Directional Light
  - `HelloObject`: `HelloUnity`, `ManagersTest` (2편)
  - Main Camera는 3편부터 Position `(0, 8, -8)`, Rotation `(45, 0, 0)`
  - `MyCube`: 빈 게임 오브젝트에 Mesh Filter(Cube), Mesh Renderer(Default-Material), Box Collider, `Rotator`를 붙인 것. 3편부터 Position `(4, 0.5, 4)`
  - `Ground`(3편): Plane, Scale `(2, 1, 2)`, 머티리얼 `Materials/Ground`(연두). Plane이라 Mesh Collider가 붙어 있어요
  - `Player`(3편): Capsule, Position `(0, 1, 0)`, 머티리얼 `PlayerBody`(파랑), `PlayerController`(4편: `Managers.Input.KeyAction` 구독, `LookRotation` + `Slerp`, 이동은 `position +=`)
    - 자식 `Visor`: Cube, localPosition `(0, 0.5, 0.4)`, Scale `(0.7, 0.25, 0.3)`, 머티리얼 `Visor`(거의 검정). 바라보는 쪽(+Z) 표시
  - `@Managers`: `Managers` (싱글톤, `DontDestroyOnLoad`, `ResetStatics`, 4편부터 `InputManager`를 들고 `Update`에서 `OnUpdate()`를 불러요)
- 스크립트 폴더: `Scripts/`(재사용 컴포넌트), `Scripts/Managers/`(매니저), `Scripts/Practice/`(글의 실험용. 씬에는 `ManagersTest`만 붙어 있어요)
- `Assets/ScriptTemplates/1-Scripting__MonoBehaviour Script-NewMonoBehaviourScript.cs.txt`(3편): 기본 양식에서 영어 주석 두 줄을 뺀 **프로젝트 전용 새 스크립트 양식**. 새 스크립트는 주석 없이 `Start`, `Update`만 생겨요
- (3편에서 발견) Unity 6.7은 `static` 필드가 있는 타입에 컴파일 경고 **UAL0010/UAL0013**을 띄워요. `Unity.Scripting.LifecycleManagement`의 `[AutoStaticsCleanup]`(타입을 `partial`로) 또는 `[NoAutoStaticsCleanup]`을 붙이라는 내용이에요. `Managers.cs`(`s_instance`), `PlayCounter.cs`(`s_playCount`)에서 떠요. 2편의 `ResetStatics`와 이어지는 내용이라, 매니저를 늘리는 4편이나 별도 팁으로 다룰 만해요. 다루기 전에 실제 동작을 꼭 실험해요. (4편에서도 다루지 않았어요)
- Console의 **Clear on Play**가 켜져 있어요. 플레이를 시작할 때마다 Console이 비워져서, 플레이 여러 번의 출력을 모아야 하면 아래 "출력 모으기"처럼 로그 파일을 봐요.
- `Library`, `Temp`, `Logs`, `UserSettings`, `.sln`, `.csproj`는 `unity/.gitignore`로 빠져요.

## 5. 한 편을 만드는 순서

1. **범위 정하기**: 진도표의 다음 단원 + 앞 편에서 넘긴 약속(1장)을 확인하고, 글의 목차와 찍을 화면 목록을 정해요.
2. **실습**: 프로젝트에 코드와 씬을 실제로 만들어요. 코드는 `Assets/Scripts` 아래에 둬요.
3. **화면 캡처**: 5-1의 자동 캡처로 찍어요.
4. **이미지 가공**: 5-2의 규칙대로 가리고, 자르고, 번호를 붙여요.
5. **글 쓰기**: 6장의 형식대로 써요.
6. **사실 확인**: 메뉴 이름, 버튼 이름, 설정값은 5-3의 방법으로 실제 파일에서 확인해요. 확인 못 한 건 단정하지 않아요.
7. **검사**: 6-3의 검사를 해요.
8. **올리기**: Study 커밋(코드 + README 진도표) → 블로그 커밋(글 + 이미지 + **블로그 README의 연재 표에 새 글 한 줄**) → 사용자 확인 후 푸시 → 배포 성공과 실제 페이지 확인.
9. 이 문서의 1장(지금 상태, 약속 목록)을 갱신해요.

### 5-1. 화면 캡처 (컴퓨터 사용 기능 없이)

이 세션에서는 "컴퓨터 사용(computer use)"을 쓸 수 없어서, **에디터 스크립트로 에디터를 조작하고 PowerShell로 창을 찍는 방식**을 만들었어요. 도구는 `unity/tools/book-capture/`에 있어요.

| 파일 | 역할 |
|---|---|
| `ch02/BookTour.cs` + `ch02/package.json` + `ch02/BookTour.Editor.asmdef` | **2편부터 쓰는 방식.** 임시 로컬 패키지로 넣는 상태 머신 (아래 순서) |
| `ch03/BookTour.cs` | 3편 다시 찍기 버전. **플레이 중 키 입력**(`PressKeys`)과 Run In Background 임시 켜기가 들어 있어요. 키 입력 장면이 있는 편은 이걸 복사해서 시작해요 |
| `ch03/BookTour_first.cs`, `ch03/KeyProbe.cs.txt` | 3편 첫 촬영 버전(설정 장면, 템플릿 실험 포함)과 키 입력 확인용 임시 스크립트 |
| `ch04/BookTour.cs` | **4편 다시 찍기 버전. 키 입력을 `.post`(창 메시지)로 보내서 Unity를 앞으로 꺼내지 않아요.** Inspector Debug 모드 전환, 플레이 중 키 뒤 플레이어 위치 기록도 들어 있어요. 다음 편은 이걸 복사해서 시작해요 |
| `ch04/BookTour_first.cs`, `ch04/KeyProbeTour.cs.txt` | 4편 첫 촬영 버전(Package Manager 창 붙이기, Debug Inspector, 짐벌 락 장면 포함)과 키 전달 방법 실험용 스크립트 |
| `BookTour.cs` | 1편 버전 (`Assets/Editor`에 넣는 방식, 참고용) |
| `capture-on-request.ps1` | `<이름>.req`가 생기면 Unity 창을 `<이름>.png`(PrintWindow, 다른 창에 가려져 있어도 Unity 창 내용만)로 찍는 감시 스크립트. 키 입력은 두 가지예요. **`<이름>.post`**(4편, 내용 예: `W+D 500`): Game 창의 자식 창(`UnityGUIViewWndClass`, 창 기준 `(460, 800)` 아래)에 `WM_KEYDOWN`/`WM_KEYUP`을 직접 보내고 `<이름>.postdone`을 남겨요. **`<이름>.key`**(3편, 예: `W+D 500 @460,800`): Unity를 앞으로 가져와 클릭하고 진짜 키를 보낸 뒤 원래 창과 마우스 위치를 돌려놓아요. Unity가 앞에 못 나오면 **아무것도 누르지 않고** `front=False`를 남겨요. `-Behind`를 주면 Unity가 앞으로 나올 때마다 뒤로 보내요 (`.key`와 같이 쓰면 안 돼요) |
| `ch01_images.py` ~ `ch04_images.py` | 편별 이미지 가공 (가리기, 번호 상자, 잘라 붙이기, 여러 패널 비교, 출발점 표시, webp 저장) |

순서 (2편 방식):

1. 실습 코드의 **버전별 원본**을 저장소 밖 `F:\study\captures\chNN\src\`에 만들어 둬요. (예: `Managers_v1.cs`, `Managers.cs`) `BookTour`가 단계마다 `Assets/...`로 복사해 넣고 `AssetDatabase.Refresh()`로 컴파일시켜요.
2. `ch02/BookTour.cs`를 복사해서 `Dir`, `Src`, 파일 경로 상수와 `Run()`의 단계를 이번 편에 맞게 고쳐요. 세 파일을 프로젝트에 이렇게 넣어요.
   ```text
   MMORPG-Part3/Packages/com.study.booktour/package.json
   MMORPG-Part3/Packages/com.study.booktour/Editor/BookTour.cs
   MMORPG-Part3/Packages/com.study.booktour/Editor/BookTour.Editor.asmdef
   ```
   임베디드 패키지라서 Project 창의 `Assets` 아래에 캡처 도구가 보이지 않아요 (1편처럼 그림에서 지울 필요가 없어요).
3. 시작 신호 파일 `Dir/tour.start`를 만들어요. `BookTour`의 static 생성자가 이 파일을 보면 지우고 바로 시작해요. (`-executeMethod`는 쓰지 않아요.)
4. 에디터가 이 프로젝트를 열고 있으면 먼저 닫아요. 닫을 때는 내가 띄운 프로세스만, `CloseMainWindow()`로 정상 종료해요.
5. Study 폴더에서 감시 스크립트를 **백그라운드로** 띄워요. `-Width 0`이면 창 크기를 건드리지 않아요 (첫 단계의 `LoadWindowLayout`이 창을 최대화해서 1934x1039가 돼요).
   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File unity/tools/book-capture/capture-on-request.ps1 -Dir F:\study\captures\ch03 -Seconds 2400 -Width 0
   ```
6. 에디터를 실행해요.
   ```powershell
   Start-Process "C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe" -ArgumentList '-projectPath','"F:\study\Study\unity\MMORPG-Part3"' -PassThru
   ```
7. `Dir/tour.finished`가 생길 때까지 기다려요. 진행 상황은 `Dir/tour.log`에 쌓여요. 2편은 80단계, 약 5분 걸렸어요.
8. 찍힌 `.png`를 직접 열어 확인해요.
9. 끝나면 에디터를 닫고 **`Packages/com.study.booktour` 폴더를 지우고 `git checkout -- Packages/packages-lock.json`으로 되돌려요.** 커밋 전에 `git status`로 꼭 확인해요.

### 출력 모으기

글의 출력 상자에는 **실제로 찍힌 줄만** 써요. Console 화면은 폭이 좁고 Clear on Play 때문에 지워지니까, 프로젝트의 로그 파일에서 가져와요.

- 위치: `unity/MMORPG-Part3/Logs/Editor.log` (`%LOCALAPPDATA%\Unity\Editor\Editor.log`가 아니라 프로젝트 안에 쌓였어요)
- 예: `grep -n -A1 "Find로\|플레이 " Logs/Editor.log`
- 예외는 로그 파일에 `at 클래스.함수 () [0x...] in 전체경로:줄` 형식으로 남아요. 글에는 Console 형식 `클래스.함수 () (at Assets/...:줄)`로 옮겨요 (줄 번호는 로그에서 확인).

1편, 2편에서 겪은 점:

- `EditorUtility.LoadWindowLayout`을 부르면 창이 최대화돼요. 그 뒤 캡처는 1934x1039였어요.
- 스크립트 파일을 바꾸면 컴파일과 도메인 리로드가 일어나서 **선택(Selection)이 풀려요.** 파일 변경 → 10초 대기 → 선택 → 캡처 순서로 해요.
- `Undo.AddComponent` 3초 뒤 캡처에서는 Inspector가 새 컴포넌트를 아직 그리지 않았어요. 결국 에디터를 다시 열어 그 오브젝트를 선택한 상태(`04-script-template.png`)로 찍은 화면을 썼어요.
- 원본 캡처는 저장소 밖(`F:\study\captures\chNN`)에 두고 **커밋하지 않아요.** 가리기 전의 계정 표시가 들어 있어요.
- Hub 화면은 같은 PrintWindow 방식으로 Hub 창을 찍었어요. 설치 화면, 새 프로젝트 화면처럼 사람이 눌러야 하는 장면은 사용자에게 스크린샷을 부탁하는 게 빨라요.
- 컴퓨터 사용 기능이 켜진 세션이라면 그걸로 메뉴를 열어 둔 장면도 찍을 수 있어요.
- (2편) 에디터가 처음 뜨면서 도메인 리로드가 두 번 일어나 `EditorApplication.delayCall`로 미뤄 둔 시작이 사라졌어요. 그래서 static 생성자에서 **바로** `SessionState`에 단계를 적고 시작해요.
- (2편) 에디터가 떠 있는 상태에서 패키지 파일을 고치면, Unity 창이 포커스를 받아야 다시 불러와요. `(New-Object -ComObject WScript.Shell).AppActivate(<pid>)`로 창을 앞으로 가져오면 돼요.
- (2편) 코드로 `Undo.AddComponent<MeshRenderer>()`를 하면 머티리얼 칸이 비어(분홍색) 있어요. 글감이 됐어요.
- (2편) 플레이 중 Hierarchy를 찍을 때 `EditorGUIUtility.PingObject`로 대상 줄을 펼치면, 그 줄이 노랗게 강조된 채로 찍혀요. 선택 표시처럼 보여서 그대로 썼어요.
- (3편) **플레이 중 키 입력이 안 먹었던 원인은 `runInBackground: 0`이었어요.** 키를 보내는 순간 외에는 Unity가 앞에 없어서 플레이 모드가 멈춰 있었고, Rotator도 Chaser도 안 움직였어요. 투어 시작에 `PlayerSettings.runInBackground = true`로 켜고 끝에 원래 값으로 돌려요. 그래도 `ProjectSettings.asset`이 다시 저장되며 다른 줄이 바뀌니 **끝나면 `git checkout -- ProjectSettings/ProjectSettings.asset`**으로 되돌려요.
- (3편) 키를 보내기 전에 Game 창을 클릭(`@x,y`, 2 by 3 레이아웃에서 창 기준 `(460, 800)`)하고, 키는 가상 키 코드와 스캔 코드를 같이 보내요. 키가 들어가는지는 `KeyProbe`처럼 **저장소 밖 파일**에 적어서 확인해요 (`Debug.Log`로 찍으면 Console 캡처에 섞여요).
- (3편) `AssetDatabase.FindAssets("NewMonoBehaviourScript")`가 `Assets/ScriptTemplates`의 양식 파일까지 찾아서 **지워 버렸어요.** 찾은 경로를 `.cs`로 끝나는지 확인한 뒤 지워요.
- (3편) 이동 결과는 `MoveLogger`(움직이다 멈추면 프레임 수, 시간, 거리를 찍는 연습용 스크립트)로 숫자를 얻었어요. 에디터는 1초에 300~370프레임쯤 돌았어요.
- (4편) **키 입력은 `.post`를 기본으로 써요.** 사용자가 다른 창을 쓰는 중이면 Windows가 다른 프로그램이 앞으로 나오는 걸 막아서 `.key`가 계속 실패했어요(다시 찍기 한 번은 12번 모두 실패). 예전 `.key`는 그래도 클릭과 키를 보내서 **사용자 창에 키가 들어갈 수 있었어요.** 지금은 막아 뒀어요. 사용자는 Unity가 앞으로 나오는 것 자체는 괜찮다고 했어요.
- (4편) `.post`로 보낸 키는 **예전 `Input` 클래스에만** 들어가요. Input System(새 방식)은 못 읽어서 `InputCompare`가 아무것도 안 찍었어요. 새 방식 출력이 필요하면 Unity를 앞에 둔 채 `.key`로 진짜 키를 보내요 (4편의 W 비교 출력은 첫 촬영 때 `.key`로 얻었어요).
- (4편) 에디터 안에서 키를 넣는 방법(`EditorGUIUtility.QueueGameViewInputEvent`, `GameView.SendEvent`, Game 창 포커스 후 넣기)은 **`Input.GetKey`에 안 잡혔어요.** 실험 기록은 `ch04/KeyProbeTour.cs.txt`.
- (4편) 중간에 멈춘 투어는 `runInBackground`를 돌려놓지 못해요. 다음 투어가 그 값을 "원래 값"으로 기억하니, 끝나면 늘 `git checkout -- ProjectSettings/ProjectSettings.asset` 후 필요한 줄(`activeInputHandler: 2`)만 다시 넣어요. 그다음 `Unity.exe -batchmode -quit`로 한 번 열면 `packages-lock.json`에서 임시 패키지 줄이 빠지고 컴파일도 확인돼요.
- (4편) Inspector Debug 모드는 `InspectorWindow`의 `SetMode(InspectorMode.Debug)`(리플렉션), 쿼터니언 칸 펼치기는 `SerializedObject(transform).FindProperty("m_LocalRotation").isExpanded = true`로 했어요.
- (4편) Package Manager는 `UnityEditor.PackageManager.UI.Window.Open("com.unity.inputsystem")`로 열고, `PackageManagerWindow` 타입을 찾아 `GetWindow<T>(typeof(SceneView))`로 Scene 옆에 붙였어요. 목록의 "Packages - Other"에 **촬영용 임시 패키지가 보여서** 이미지 가공에서 그 줄을 잘라 냈어요.
- (4편) 코드로 `eulerAngles = (90, 30, 0)`을 넣으면 Inspector는 같은 회전을 **(90, 0, -30)**으로 보여 줬어요. 짐벌 락 설명에 그대로 썼어요.
- (4편) 초안은 안티그래비티 CLI(`agy -p "...파일을 읽고 검토..." --mode plan --sandbox --add-dir <_posts>`)로 따로 검토받았어요. 우리 초안만 보내고, 지적은 직접 확인한 뒤 반영해요.
- (2편) `Project Settings` 창을 Inspector 옆에 붙여 찍었더니 폭이 좁아 Editor 페이지의 Enter Play Mode Settings가 보이지 않았어요. 설정 화면이 필요하면 창을 넓게 띄워 따로 찍는 방법을 찾아야 해요.

### 5-2. 이미지 규칙

- **계정 표시 가리기 (필수)**
  - 에디터 툴바 왼쪽의 계정 버튼 이니셜: 창 크기와 상관없이 `(111, 59)~(133, 79)` 영역을 `(150, 62)`의 배경색으로 채웠어요 (`mask_account`).
  - Hub 오른쪽 위 프로필 사진: 배경색 `(19, 19, 19)`로 채우고 회색 원을 그렸어요.
- **캡처 도구 흔적 지우기**: Project 창에 `Assets/Editor` 폴더가 보이면 그 줄을 지우고 아래 줄을 당기거나(`remove_editor_folder`), Project 창이 안 나오게 잘라요. (2편부터는 패키지 방식이라 필요 없어요.)
- **번호 상자**: 주황색 `(255, 140, 0)` 둥근 테두리 + 흰 테두리의 번호 원. 번호는 창 이름이나 글자를 가리지 않게 상자 오른쪽 아래(`br`)나 바깥(`right`, `left`, `below`)에 둬요. 글에서 번호 순서대로 설명해요.
- 필요한 부분만 잘라 쓰고, 떨어진 창 두 개는 `hstack`으로 나란히 붙여요. 저장 전/후처럼 비교할 땐 두 패널로 만들어요.
- 저장: `jiny798.github.io/assets/img/posts/unity-basics/N-NN-이름.webp` (quality 90). 큰 전체 화면은 0.85배로 줄였어요.
- 가공 결과는 png로도 저장해서 **직접 열어 확인**해요. 번호가 글자를 가리는지, 가린 곳이 어색한지 봐요.

### 5-3. 사실 확인 방법

메뉴나 버튼 이름을 기억으로 쓰지 말고 실제 파일에서 찾아요. 1편에서 이렇게 확인했어요.

- **에디터 UI 문자열**: `...\Editor\Data\Managed\UnityEngine\UnityEditor.CoreModule.dll` 안에서 UTF-16으로 찾아요.
  ```python
  from pathlib import Path
  root = Path(r"C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Data\Managed\UnityEngine")
  for key in ["Reload Scene only", "Clear on Play"]:
      hit = [f.name for f in root.glob("*.dll") if key.encode("utf-16-le") in f.read_bytes()]
      print(key, hit)
  ```
- **패키지 UI 문자열**: `unity/MMORPG-Part3/Library/PackageCache/<패키지>/` 소스에서 찾아요. (예: Visual Studio 패키지의 `Regenerate project files`)
- **스크립트 템플릿**: `...\Editor\Data\Resources\ScriptTemplates\` (1편의 `MonoBehaviour Script` 기본 코드가 여기 있어요)
- **Hub 한국어 화면 문구**: `C:\Program Files\WindowsApps\UnityTechnologies.UnityHub_4.0.3.65535_x64__2vrhnee42bhxm\app\assets\i18n\ko_kr\*.json` (영어는 `en\`). 폴더 권한 때문에 `cd`는 안 되지만 Python으로 파일을 읽을 수는 있어요.
- **프로젝트 설정값**: `unity/MMORPG-Part3/ProjectSettings/*.asset`
- **단축키 (3편)**: 에디터를 닫고 임시 패키지에 `ShortcutManager.instance.GetAvailableShortcutIds()`와 `GetShortcutBinding(id)`를 파일로 적는 정적 메서드를 넣은 뒤 `Unity.exe -batchmode -projectPath <경로> -executeMethod ShortcutDump.Run -logFile <파일>`로 돌렸어요. 예: `Tools/Toggle Pivot Orientation => X`, `Scene View/Render Mode/Shaded Wireframe => Alt+2`
- **메뉴 항목 (3편)**: 에디터 안에서 `Unsupported.GetSubmenus("GameObject/3D Object")`를 리플렉션으로 불러 실제 메뉴 목록을 로그로 남겼어요 (`ch03/BookTour.cs`의 `LogMenus`)

## 6. 블로그 글 형식

블로그 공통 규칙은 블로그 저장소의 `_tools/ml-blog/HANDOVER.md`에 있어요(머신러닝 연재용으로 만든 문서지만 글쓰기 규칙과 검사 방법은 같아요). **1편 원고를 견본으로 삼아요.**

### 6-1. 파일과 머리말

- 파일: `_posts/YYYY-MM-DD-unity-basics-NN-<영문-슬러그>.md` → 주소 `/posts/unity-basics-NN-<슬러그>/`
- 머리말 예시
  ```yaml
  title: "[유니티 기초 2편] 주제, 부제"
  date: 2026-12-20 15:00:00 +0900   # 푸시 시각보다 이르게 (미래 날짜면 빌드에서 빠져요)
  categories: [게임 개발, 유니티 기초]
  tags: [유니티, Unity6, ...]
  description: 한두 문장 요약
  ```

### 6-2. 글 구조 (1편 기준)

1. `> **이 글에서 배우는 것**` 상자 + `{: .prompt-info }`
2. `## 시작하기 전에`: (1편만) 연재 방식, 준비물, **실습 환경 표**, 이번 편에서 할 일 목록
3. `## 파트 N. 제목` + `### N-n. 소제목`
4. 상자 종류
   - `{: .prompt-tip }`: 더 알면 좋은 팁 (우리만의 추가 내용)
   - `{: .prompt-warning }`: `**버전 차이: ...**`, 헷갈리는 점
   - `{: .prompt-danger }`: 자주 하는 실수, 잃어버리기 쉬운 작업
5. 코드 상자 아래에 `{: file="Assets/Scripts/이름.cs" }`. 바뀌기 전 코드는 `{: file="... (처음 만들었을 때)" }`처럼 구분해요.
6. 그림 바로 아래 줄에 `_캡션_`. 캡션에서 그림의 번호를 `(1)`, `(2)`처럼 불러요.
7. `## 직접 해 보기`: 코드 하나 + `> **더 해 볼 것**` 팁 상자
8. `## 마무리`: `### 핵심 요약`, (있으면) `### 자주 쓰는 단축키`, `### 헷갈리기 쉬운 포인트`, `### 실습 코드` (Study 링크), 다음 편 예고 한 단락

### 6-2-1. 홈과 연재 탭

- 홈의 연재 카드와 **연재** 탭 목차는 블로그 저장소의 `_data/series.yml`과 글의 `categories`로 자동으로 만들어져요. 유니티 글은 `categories: [게임 개발, 유니티 기초]`를 꼭 지켜요.
- 제목은 `[유니티 기초 N편] 주제, 부제` 형식을 지켜요. 연재 탭이 `N편` 부분을 떼어 번호로 보여 줘요. 제목에 `보충`이 들어가면 보충 글로 따로 모여요.
- 화면 구성(홈, 연재 탭, 소개, 스타일)을 바꾼 파일 목록은 블로그 README의 "사이트 구성"에 있어요.

### 6-3. 검사

- **코드 한 줄 74칸 이하** (한글은 2칸). 긴 주석은 줄을 나눠요.
- 금지 문구가 없는지: `이 책`, `책에서`, `강의에서`, `영상에서`
- 그림 경로가 모두 실제 파일인지, 내부 링크가 `/`로 시작하는지
- 굵게 표시 뒤에 바로 조사가 붙는 `**용어(설명)**을` 형태는 이 블로그(kramdown)에서 잘 보여요.
- **실제 테마로 미리보기**: Docker Desktop을 켜고 블로그 저장소에서 아래처럼 띄운 뒤 http://localhost:4000 을 열어요. (Git Bash에서는 `MSYS_NO_PATHCONV=1`을 먼저 설정해요.)
  ```powershell
  docker run -d --name blog-dev -p 127.0.0.1:4000:4000 -v chirpy-bundle:/usr/local/bundle -v "F:/study/jiny798.github.io:/srv/jekyll" -w /srv/jekyll ruby:3.4 bash -c "bundle install && bundle exec jekyll serve --host 0.0.0.0 --force_polling"
  ```
- **CI와 같은 검사**를 푸시 전에 돌려요. 마지막에 `HTML-Proofer finished successfully`가 나와야 해요.
  ```powershell
  docker exec -e JEKYLL_ENV=production -e LANG=C.UTF-8 -e LC_ALL=C.UTF-8 blog-dev bash -c 'bundle exec jekyll b -d /tmp/site && bundle exec htmlproofer /tmp/site --disable-external --ignore-urls "/^http:\/\/127.0.0.1/,/^http:\/\/0.0.0.0/,/^http:\/\/localhost/"'
  ```
- Docker를 쓸 수 없으면 `unity/tools/blog-preview/`로 간이 미리보기(그림, 순서 확인용)를 띄워요.
- 푸시 뒤 Actions의 **Build and Deploy**(htmlproofer 포함) 성공을 확인해요.
  ```powershell
  gh run list --repo jiny798/jiny798.github.io --limit 1
  gh run watch <run-id> --repo jiny798/jiny798.github.io --exit-status
  ```
- 배포 뒤 실제 글 주소와 그림 주소가 200으로 열리는지 확인해요.

## 7. 커밋

- **Study**: 실습 코드, 씬, `.meta`, `ProjectSettings`, `Packages` + README 진도표. 커밋 전에 `git status`로 캡처 도구나 `Library`가 섞이지 않았는지 봐요.
- **블로그**: 글 1개 + 그 편의 이미지. 메시지 예: `유니티 기초 2편 ... 글 추가`
- Study를 먼저 올려요. 글의 "실습 코드" 링크가 Study 폴더를 가리켜서, 순서가 바뀌면 잠깐 404가 나요.

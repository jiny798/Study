# Study 저장소 작업 안내 (Claude용)

이 파일은 Claude Code가 이 저장소를 열면 자동으로 읽어요. 다른 계정이나 다른 PC에서 이어서 작업할 때 필요한 약속을 모아 뒀어요.

## 사용자와 대화하는 법

- **모든 답은 한국어로** 해요. 코드, 명령어, 파일 이름은 그대로 둬요.
- 블로그 글과 문서는 초보자 눈높이의 자연스러운 **해요체**로 써요.

## 저장소 두 개의 역할

| 저장소 | 역할 |
|---|---|
| `Study` (이 저장소) | 강의를 들으며 만든 **실습 코드** |
| [`jiny798.github.io`](https://github.com/jiny798/jiny798.github.io) | 개념 설명과 정리 글 (Jekyll Chirpy 블로그, https://jiny798.github.io) |

- 두 저장소를 **같은 폴더 아래에 나란히** 받아 두고 작업해요. (지금 PC: `F:\study\Study`, `F:\study\jiny798.github.io`)
  ```powershell
  gh repo clone jiny798/jiny798.github.io
  ```
- 코드는 Study에, 설명 글은 블로그에 올려요. 글 끝에는 Study의 실습 코드 링크를 달아요.
- **README.md의 진도표를 꾸준히 갱신해요.** 단원을 끝내면 ⬜를 ✅로 바꾸고 실습 코드와 정리 글 링크를 넣어요.

## Git 규칙

- 저장소마다 **로컬 설정**으로 작성자를 지정해요. 전역 git 설정의 이메일은 이 공개 저장소들에 쓰지 않아요.
  ```powershell
  git config user.name "박진영"
  git config user.email "122027452+jiny798@users.noreply.github.com"
  ```
- 커밋 메시지는 한국어로 짧게 써요.
- 지금 PC에서는 기본 자격 증명 도우미 대신 gh로 푸시해요.
  ```powershell
  git -c credential.helper= -c "credential.helper=!gh auth git-credential" push origin main
  ```
- **블로그(main)에 푸시하기 전에는 사용자에게 확인을 받아요.** 사용자가 "푸시해 줘"처럼 미리 허락한 경우만 바로 올려요.
- 블로그는 푸시하면 GitHub Actions의 **Build and Deploy**가 돌아요. 성공했는지, 실제 페이지가 열리는지 확인해요.

## 개인정보와 저작권

- 사용자 이름, 이메일 같은 개인정보를 외부 서비스 요청에 넣지 않아요.
- 공개되는 스크린샷에서는 **계정 표시(툴바 계정 버튼의 이니셜, 허브 프로필 사진)를 꼭 가려요.**
- 강의 문장, 강의 화면, 강의 자료를 그대로 옮기지 않아요. 설명은 직접 새로 쓰고, 화면은 사용자 PC에서 직접 찍은 것만 써요.
- 글에 "이 책에서", "강의에서" 같은 출처 표현을 쓰지 않아요.

## 지금 진행 중인 학습

| 주제 | 안내 문서 | 상태 |
|---|---|---|
| Unity (MMORPG Part3) 블로그 연재 "유니티 기초" | [unity/HANDOVER.md](unity/HANDOVER.md) | 3편(위치, Vector3) 완료, 4편(회전, 입력 매니저) 차례 |

작업을 시작하기 전에 해당 주제의 안내 문서를 끝까지 읽어요.

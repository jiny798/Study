# Study

강의를 들으며 직접 작성한 실습 코드를 모아 두는 저장소입니다.
개념 설명과 정리 글은 블로그 [jiny798.log](https://jiny798.github.io)에 올립니다.

---

## Unity

<details open>
  <summary> [C#과 유니티로 만드는 MMORPG 게임 개발 시리즈] Part3: 유니티 엔진 (Rookiss) </summary>

- [강의 링크](https://www.inflearn.com/courses/lecture?courseId=324817&unitId=34889)
- 실습 프로젝트: [`unity/MMORPG-Part3`](unity/MMORPG-Part3) · Unity 6.7 LTS (`6000.7.0f1`), 3D Built-In Render Pipeline

| # | 섹션 | 실습 코드 | 정리 글 |
|---|---|---|---|
| 1 | 개론 (환경 설정) | ✅ [HelloUnity.cs](unity/MMORPG-Part3/Assets/Scripts/HelloUnity.cs) | ✅ [1편](https://jiny798.github.io/posts/unity-basics-01-setup/) |
| 2 | 유니티 기초 (Component, Singleton) | ✅ [Managers.cs](unity/MMORPG-Part3/Assets/Scripts/Managers/Managers.cs), [Rotator.cs](unity/MMORPG-Part3/Assets/Scripts/Rotator.cs), [Practice](unity/MMORPG-Part3/Assets/Scripts/Practice) | ✅ [2편](https://jiny798.github.io/posts/unity-basics-02-component-manager/) |
| 3 | Transform | ✅ [PlayerController.cs](unity/MMORPG-Part3/Assets/Scripts/PlayerController.cs), [InputManager.cs](unity/MMORPG-Part3/Assets/Scripts/Managers/InputManager.cs), [Practice](unity/MMORPG-Part3/Assets/Scripts/Practice) | ✅ [3편](https://jiny798.github.io/posts/unity-basics-03-position-vector3/), [4편](https://jiny798.github.io/posts/unity-basics-04-rotation-input-manager/) |
| 4 | Prefab | ⬜ | ⬜ |
| 5 | Collision | ⬜ | ⬜ |
| 6 | Camera | ⬜ | ⬜ |
| 7 | Animation | ⬜ | ⬜ |
| 8 | UI | ⬜ | ⬜ |
| 9 | Scene | ⬜ | ⬜ |
| 10 | Sound | ⬜ | ⬜ |
| 11 | Object Pooling | ⬜ | ⬜ |
| 12 | Coroutine | ⬜ | ⬜ |
| 13 | Data | ⬜ | ⬜ |
| 14 | 미니 RPG | ⬜ | ⬜ |

✅ 끝남 · 🟡 일부 진행 (한 섹션을 여러 편으로 나눠 쓰는 중) · ⬜ 아직

</details>

---

## Java 
<details>
  <summary>  JAVA 고급 1편 정리 (멀티스레드와 동시성) </summary>

  [강의 링크](https://www.inflearn.com/course/%EA%B9%80%EC%98%81%ED%95%9C%EC%9D%98-%EC%8B%A4%EC%A0%84-%EC%9E%90%EB%B0%94-%EA%B3%A0%EA%B8%89-1?srsltid=AfmBOoopFIymb5GXxwQwgaWfnnYMHdJCMjOL2XErc8Qmxg-tsJ6Vm6EB)
  
- [스레드 생성과 실행](https://github.com/jiny798/Study/tree/main/java-ad-first/src/stage2/README.md)
- [스레드 제어와 생명 주기](https://github.com/jiny798/Study/tree/main/java-ad-first/src/stage3/README.md)
- [volatile](https://github.com/jiny798/Study/tree/main/java-ad-first/src/stage4)


</details>



## Spring Study

<details>
  <summary>  인프런 스프링 로드맵 정리 [김영한 스프링 로드맵] </summary>

- [MVC 프레임워크 만들기](https://github.com/jiny798/Study/blob/main/mvc-framework/README.md)
- [데이터 전송 방식 GET(Query-Parameter 방식) , POST(FORM 전송 방식), JSON](https://github.com/jiny798/Study/blob/main/mvc-study/src/main/java/hello/itemservice/subject/request_response/basic/README.md)
- [RequestMappingHandlerAdapter](https://github.com/jiny798/Study/blob/main/mvc-study/src/main/java/hello/itemservice/subject/request_response/spring/README.md)
- [스프링 Validation](https://github.com/jiny798/Study/blob/main/mvc-study/src/main/java/hello/itemservice/subject/validation/README.md)
- [Bean Validation](https://github.com/jiny798/Study/blob/main/mvc-study/src/main/java/hello/itemservice/subject/validation/beanvalidation/README.md)
- [Exception 처리](https://github.com/jiny798/Study/blob/main/mvc-study/src/main/java/hello/itemservice/subject/exception/README.md)

</details>



<br>


---

## Spring Security 6



<details>
  <summary> 인프런 교육 정리 : [스프링 시큐리티 완전 정복] </summary>

#### step1
- [시큐리티 초기화 과정](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step1/README.md)
- [Form인증 + Basic 인증](https://github.com/jiny798/Study/tree/main/security/src/main/java/spring/security/step2/form_basic)
- [Remember Me 인증](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step2/rememberme/README.md)
- [로그아웃](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step2/logout/READNE.md)
- [익명사용자](https://github.com/jiny798/Study/tree/main/security/src/main/java/spring/security/step2/anonymous)
- [ReqeustCache](https://github.com/jiny798/Study/tree/main/security/src/main/java/spring/security/step2/requestcache)

#### step2
- [인증 아키텍처](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step3/README.md)
- [악용 보호](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step7/README.md)
- [인가 구조](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step9/README.md)
  - [메서드 인터셉터](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step9/detail_3_PreAuthorizeAuthorizationManager/methodAuthority.md)

#### step12
- [시큐리티 MVC,Servlet 에서 사용하기](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step11/README.md)
- [Custom DSL](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step12/README.md)
- [Redis 세션 서버](https://github.com/jiny798/Study/blob/main/security/src/main/java/spring/security/step12/redis/README.md)


</details>




---

## JPA Study

---

## Vue Study

<details>
  <summary> Vue2 : Todo App 만들기 </summary>

#### [todo-app (vue2)](https://github.com/jiny798/spring-god/tree/main/vue/vue-todo)

</details>


---

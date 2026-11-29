# 대학 건물 화재 대피 VR 맵 스타터

Unity 6000.3.22f1과 Unity 공식 VR Template 10.0.0의 VR (Basic) 씬을 사용했습니다.
8장과 9장의 Quest Link, OpenXR, XR Origin, XR Interaction Toolkit, Teleportation Area 구성을 따릅니다.
10장의 Meta XR SDK Building Blocks 실습은 별도 프로젝트 방식으로 다룹니다.

## 첫 실행

1. 압축을 풀고 Unity Hub에서 Add → Add project from disk로 CampusEvacuationVR 폴더를 추가합니다.
2. Unity 6000.3.22f1로 열고 첫 패키지 Import가 끝날 때까지 기다립니다.
3. Project 창에서 Assets/Evacuation/CampusEvacuation.unity를 엽니다.
4. Hierarchy에서 Campus Blockout을 펼쳐 강의실, 갈림길, 복도, 출구를 편집합니다.
   Campus Blockout을 선택하고 Scene 뷰에서 F를 누르면 맵 전체를 볼 수 있습니다.

## 씬 배치

강의실 → 연결 복도 → 갈림길에서 서쪽으로 가면 A 출구, 동쪽 코너를 돌면 B 출구입니다.
XR Origin은 강의실 바닥 위에 배치되어 있습니다. 바닥은 총 9개의 Cube로 나뉘며,
각 바닥의 Mesh Collider와 Teleportation Area가 연결되어 있습니다.
초록색 판은 출구와 방향 표지판 자리, 파란색 판은 강의실 피난안내도 자리입니다.

## Quest Link 확인

Quest Link PC 앱에서 헤드셋을 연결하고 Link 세션을 연 뒤 Unity에서 Play를 누릅니다.
OpenXR 문제가 표시되면 Edit → Project Settings → XR Plug-in Management →
OpenXR과 Project Validation에서 Standalone 대상 설정을 확인합니다.
강의실에서 갈림길까지 텔레포트하고, 코너를 돌아 B 출구에 접근할 수 있는지 확인합니다.

## 화재 상황을 붙일 위치

- Smoke A Position에 연기 효과를 배치합니다.
- 경보 상태에서 A Blocker를 켜고 Exit A Corridor와 Exit A Landing의 Teleportation Area
  컴포넌트를 끕니다. 바닥 오브젝트 자체는 활성 상태로 둡니다.
- Checkpoint로 시작하는 빈 오브젝트에 나중에 트리거와 경로 기록 기능을 붙일 수 있습니다.
- 현재는 편집용 맵 스타터입니다. 경보, 연기, 대피 결과 화면은 후속 구현 항목입니다.

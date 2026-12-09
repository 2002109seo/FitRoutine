# 🏋️ FITROUTINE — 개인 맞춤형 운동 루틴 관리 시스템

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/WinForms-5C2D91?style=flat&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/.NET%206-512BD4?style=flat&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/Visual%20Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white"/>
</p>

<p align="center">
  C# WinForms 기반 개인 맞춤형 운동 루틴 관리 프로그램<br/>
  부위별 루틴 구성 · 세트/횟수/중량 기록 · 휴식 타이머 · 운동 기록 저장과 불러오기를 제공합니다.
</p>

---

## 📌 프로젝트 개요

사용자가 가슴·등·어깨·팔·하체 부위별로 오늘의 운동 루틴을 직접 구성하고, 운동 중에는 세트·횟수·중량을 기록하며 휴식 타이머로 쉬는 시간을 관리할 수 있는 데스크톱 프로그램입니다.

운동을 마치면 총 운동 시간, 완료 세트 수, 총 운동 볼륨(중량 × 횟수), 세트당 평균 볼륨을 요약해서 보여 주고, 결과를 텍스트 파일로 저장합니다. 저장한 기록은 다음 운동 때 불러와서 최근 루틴을 그대로 다시 사용할 수 있습니다.

**개인 프로젝트**로 기획, UI 설계, 기능 구현을 모두 혼자 진행했습니다.

---

## ⚙️ 주요 기능

| 기능 | 설명 |
|------|------|
| **루틴 구성** | 가슴·등·어깨·팔·하체 부위를 고르고 종목(벤치프레스, 랫풀다운, 바벨스쿼트 등)을 추가해 루틴 생성 |
| **커스텀 운동** | 기본 종목 외에 원하는 운동을 직접 추가해서 시작 |
| **세트·횟수·중량 기록** | 종목별 세트, 횟수, 중량(KG)을 입력하고 진행 |
| **운동 진행 제어** | 시작 · 일시정지 · 종료 버튼과 타이머로 운동 시간 측정 |
| **빠른 휴식 타이머** | 30초 · 60초 · 90초 휴식 타이머, 종료 시 알림 |
| **운동 결과 요약** | 총 운동 시간, 완료 세트, 총 운동 볼륨, 세트당 평균 볼륨 표시 |
| **기록 저장** | 오늘의 루틴과 결과를 원하는 위치에 텍스트 파일로 저장 |
| **최근 기록 불러오기** | 저장한 기록 파일을 열어 최근 루틴 재사용 |
| **운동 가이드** | 버튼 클릭 시 운동 가이드 영상(YouTube)으로 연결 |

---

## 🔄 화면 흐름

```
[Project (메인)] ──루틴 만들기──▶ [Routine (운동 진행)] ──종료──▶ [Exit (결과 요약 · 저장)]
       │
       └──최근 기록 불러오기──▶ [LoadRecords (기록 파일 열기)]
```

| 화면 | 파일 | 역할 |
|------|------|------|
| 메인 | `Project.cs` | 부위 선택, 루틴 만들기, 휴식 타이머, 운동 가이드, 최근 기록 |
| 운동 진행 | `Routine.cs` | 종목 추가, 세트·횟수·중량 입력, 시작·정지·종료 |
| 결과 | `Exit.cs` | 운동 결과 요약, 파일 저장 |
| 기록 불러오기 | `LoadRecords.cs` | 저장된 기록 파일 읽기 |

---

## 🎬 시연 영상

[![시연 영상](https://img.youtube.com/vi/dpPE7ICHM78/0.jpg)](https://youtu.be/dpPE7ICHM78)

> 클릭하면 영상으로 이동합니다.

---

## 📁 프로젝트 구조

```
FitRoutine/
└── WinForms1/
    ├── Program.cs              # 진입점
    ├── Project.cs/.Designer.cs # 메인 화면 (루틴 만들기 · 휴식 타이머 · 가이드)
    ├── Routine.cs/.Designer.cs # 운동 진행 화면
    ├── Exit.cs/.Designer.cs    # 운동 결과 요약 · 저장
    ├── LoadRecords.cs/...      # 최근 기록 불러오기
    ├── Resources/              # 화면 이미지
    ├── WinForms1.csproj
    └── WinForms1.sln
```

---

## 🛠️ 기술 스택

| 분류 | 기술 |
|------|------|
| **언어** | C# |
| **UI** | Windows Forms |
| **프레임워크** | .NET 6 (net6.0-windows) |
| **데이터 저장** | 텍스트 파일 (File I/O) |
| **IDE** | Visual Studio 2022 |

---

## ▶️ 실행 방법

1. `WinForms1/WinForms1.sln`을 Visual Studio 2022로 엽니다.
2. .NET 6 SDK가 설치되어 있는지 확인합니다.
3. `F5`로 빌드 후 실행합니다.

---

## 👤 담당

| 이름 | 역할 | 담당 |
|------|------|------|
| **장서진** | **개인 프로젝트** | **기획, UI 설계, 루틴 구성 · 운동 진행 · 휴식 타이머 · 결과 요약 · 기록 저장/불러오기 전체 구현** |

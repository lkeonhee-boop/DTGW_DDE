# DTIRGroupware

제주드림타워 그룹웨어 · 전자결재 · 경비(D365 연동) 시스템 — ASP.NET MVC 5 / .NET Framework 4.7.2

| 프로젝트 | 역할 |
|---|---|
| `NGI.Common` | 암호화 헬퍼, Enum, 다국어 리소스 |
| `NGI.Core` | EF6 모델, Repository (그룹웨어 DB / D365 AXDB) |
| `NGI.Web` | PC 웹 (MVC, SignalR) |
| `NGI.Mobile` | 모바일 웹 |

## 처음 받았을 때 설정

비밀값(DB 접속 정보, D365 자격증명, 카드번호 키)은 **git 에서 제외된 별도 파일**에 둡니다.
각 `.example` 파일을 복사해 값을 채우세요.

| 복사 원본 (커밋됨) | 만들 파일 (git 제외) | 참조 위치 |
|---|---|---|
| `NGI.Web/ConnectionStrings.config.example` | `NGI.Web/ConnectionStrings.config` | `Web.config` `<connectionStrings configSource>` |
| `NGI.Web/AppSettings.Secrets.config.example` | `NGI.Web/AppSettings.Secrets.config` | `Web.config` `<appSettings file>` |
| `NGI.Mobile/ConnectionStrings.config.example` | `NGI.Mobile/ConnectionStrings.config` | 〃 |
| `NGI.Mobile/AppSettings.Secrets.config.example` | `NGI.Mobile/AppSettings.Secrets.config` | 〃 |
| `NGI.Core/ConnectionStrings.config.example` | `NGI.Core/ConnectionStrings.config` | `App.config` (디자인 타임 전용) |

- `AppSettings.Secrets.config` 의 키 형식: `D365:{OneBox|TEST|LIVE}:{속성}`, `CardNumKey`(Web 전용)
- 파일이 있으면 게시(Publish) 시 함께 배포됩니다 (`csproj` 에 `Condition="Exists(...)"` 로 포함).
  서버에서 직접 관리하려면 게시 후 서버에 해당 파일만 배치해도 됩니다.
- NuGet 패키지는 `packages/` 에 복원됩니다 (VS 에서 빌드 시 자동 복원).

## 문서
- [docs/D365_연동_분석.md](docs/D365_연동_분석.md) — 결재 → D365 연동 흐름과 개선점
- [docs/보안_점검.md](docs/보안_점검.md) — 정적 보안 점검 결과

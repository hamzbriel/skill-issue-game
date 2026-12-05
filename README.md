# Skill Issue

**Adorably Unfair.** Skill Issue adalah game platformer 2D bergaya pixel art untuk Windows, dibuat dengan C# dan MonoGame DesktopGL sebagai proyek praktikum Grafika Komputer.

Kendalikan BOB melewati lima level penuh jebakan. Pelajari pola tiap jebakan, manfaatkan checkpoint, dan lanjutkan permainan dari progres yang tersimpan. Pada kematian tertentu, THE SYSTEM menerbitkan *Death Receipt* dengan komentar sarkastik.

## Tampilan game

### Menu utama

![Menu utama Skill Issue dengan ilustrasi BOB dan pilihan memulai permainan](screenshots/main-menu.png)

### Gameplay · Trust Issues

![BOB di tepi platform pada level Trust Issues dengan penghitung kematian di layar](screenshots/trust-issues-gameplay.png)

## Menjalankan game

Siapkan Windows dan .NET SDK 10. Dari direktori utama repositori, jalankan perintah berikut di PowerShell.

```powershell
cd SkillIssue-Game
dotnet tool restore
dotnet run --project SkillIssue.csproj
```

## Kontrol

| Aksi | Tombol |
| --- | --- |
| Bergerak | `A` / `D` atau `←` / `→` |
| Melompat | `Spasi`, `W`, atau `↑` |
| Menavigasi menu | `W` / `S` atau `↑` / `↓` |
| Memilih opsi menu | `Enter` atau `Spasi` |
| Menjeda atau melanjutkan permainan | `Esc` |
| Menutup *Death Receipt* | `Tab` |

## Tes otomatis

Dari direktori `SkillIssue-Game`, jalankan suite pengujian dengan perintah berikut.

```powershell
dotnet test tests/SkillIssue.Tests/SkillIssue.Tests.csproj -c Release
```

## Lisensi

[Apache License 2.0](LICENSE)

# Agent Guide — SIMON JP API

Dokumen ini merangkum aturan yang sudah disepakati untuk pengerjaan API SIMON JP.
Ikuti aturan ini saat mengubah spec, menulis kode, atau membuat commit.

## Konteks proyek

- SIMON JP = aplikasi **internal** untuk monitoring jam pelatihan pegawai.
- Sumber skema database: `dev/simon-jp.sql` (dump MariaDB, isi `dev/` di-ignore git).
- Spesifikasi API: root `openapi/simon-jp.yaml` (OpenAPI 3.2.1) dengan fragment
  per domain di `openapi/domains/<domain>/` dan komponen bersama di
  `openapi/shared/`.
- Repo berisi ASP.NET Core (`net11.0`) dengan endpoint CRUD sesuai spec,
  memakai EF Core + Npgsql.
- Database asli memakai PK `bigint`. Backend memakai skema Postgres baru dengan
  PK internal `id bigint generated always as identity`, kolom `uuid` dengan
  hash index (non-unique), dan FK internal `*_id`. Kontrak API tetap memakai
  `uuid` dan `*_uuid`; `id`/`*_id` tidak diekspos. Skema dikelola lewat EF Core
  migrations di `Api/Migrations`, dengan satu migration per tabel.
- Terapkan migration dengan:

  ```bash
  dotnet ef database update --project Api --startup-project Api
  ```

### Struktur kode

- Kode per domain ada di `Api/Domains/<Domain>/` dengan layer flat:
  - `<Domain>.cs` — entity
  - `<Domain>Input.cs` — DTO request + DataAnnotations
  - `<Domain>Repository.cs` — akses EF Core (query, add, remove, save)
  - `<Domain>Service.cs` — aturan bisnis + validasi (termasuk cek FK)
  - `<Domain>Controller.cs` — layer HTTP MVC (`[ApiController]`, route, status code)
  - `<Domain>Configuration.cs` — mapping tabel/kolom EF Core
- Alur request: **Controller → Service → Repository → AppDbContext**.
- Helper lintas domain ada di `Api/Shared/`; `AppDbContext` ada di `Api/Data/`.
- Registrasi repository/service per domain ada di `Api/Shared/DependencyInjection.cs`.
- Namespace mengikuti folder domain: `Api.Domains.<Domain>`.
- Karena nama entity sama dengan nama namespace, referensi lintas domain memakai
  alias/fully-qualified type (mis. `JenisPelatihanEntity` di domain Diklat dan
  tipe entity di `AppDbContext`).
- Controller memakai snake_case untuk JSON (sesuai kontrak); validasi input
  tetap lewat `InputValidation` agar error `422` konsisten.

## Aturan API

### Format & konvensi

- Gunakan **OpenAPI 3.2.1** (versi terbaru) dengan root `openapi/simon-jp.yaml`
  dan fragment per domain. Swagger UI 5.32+ sudah mendukung OpenAPI 3.2.
- Spec sumber harus **valid**. Untuk Swagger Editor (mis. editor.swagger.io),
  bundle dulu karena editor tersebut tidak membaca `$ref` antar-file.
- Field nullable ditulis dengan `type: [string, "null"]`, bukan `nullable: true`
  (keyword itu sudah tidak ada sejak OpenAPI 3.1).
- **Tanpa API versioning** karena internal: server `http://localhost:5005`, jangan
  pakai `/api/v1` atau prefix versi lain.
- **Path singular**, bukan plural: `/bidang`, `/jenis-pelatihan`, `/diklat`, dst.
- **Semua identifier memakai UUID**, bukan `id`:
  - primary key: `uuid` (`type: string`, `format: uuid`)
  - path parameter: `/{uuid}`
  - foreign key: `pegawai_uuid`, `jenis_pelatihan_uuid`
  - jangan ada field `id` atau `*_id` di kontrak API
- **Kolom audit tidak diekspos ke FE**: `created_at` dan `updated_at` tidak boleh
  muncul di response schema maupun input.
- Response list berupa array langsung; `DELETE` mengembalikan `204`.
- Error `404` dan `422` memakai schema `Error` (`message`, opsional `errors`).
- Data pegawai cukup `nip` + `nama`. **CRUD pegawai di-exclude dulu** dari spec.
- `PegawaiRingkas` (uuid, nip, nama) tetap boleh ditempel read-only di record
  pelatihan/diklat/PPM.

### Cakupan saat ini

Sudah ada:

- CRUD master: bidang, jenis pelatihan, pangkat golongan
- CRUD pelatihan: belajar mandiri, coaching, LC, mentoring, seminar, webinar, workshop
- CRUD diklat
- CRUD PPM dan materi PPM

Belum termasuk (jangan ditambahkan tanpa diminta):

- Filter dan pagination
- Autentikasi / otorisasi
- Endpoint rekap/monitoring jam pelatihan
- CRUD pegawai

### Resource & path

| Resource | Path | Tag |
|---|---|---|
| Bidang | `/bidang` | `Master Data / Bidang` |
| Jenis Pelatihan | `/jenis-pelatihan` | `Master Data / Jenis Pelatihan` |
| Pangkat Golongan | `/pangkat-golongan` | `Master Data / Pangkat Golongan` |
| Belajar Mandiri | `/belajar-mandiri` | `Belajar Mandiri` |
| Coaching | `/coaching` | `Coaching` |
| LC | `/lc` | `LC` |
| Mentoring | `/mentoring` | `Mentoring` |
| Seminar | `/seminar` | `Seminar` |
| Webinar | `/webinar` | `Webinar` |
| Workshop | `/workshop` | `Workshop` |
| Diklat | `/diklat` | `Diklat` |
| PPM | `/ppm` | `PPM` |
| Materi PPM | `/materi-ppm` | `Materi PPM` |

Pola tiap resource: `GET` list, `POST` create, `GET /{uuid}`, `PUT /{uuid}`,
`DELETE /{uuid}`.

### Aturan tag / grouping

- **Master Data** memakai sub-group: `Master Data / Bidang`,
  `Master Data / Jenis Pelatihan`, `Master Data / Pangkat Golongan`.
- **Tiap jenis pelatihan adalah resource/tag sendiri**. Jangan digabung menjadi
  satu grup/schema "Kegiatan", walaupun strukturnya sama. Schema juga dipisah:
  `BelajarMandiri`, `Coaching`, `Lc`, `Mentoring`, `Seminar`, `Webinar`,
  `Workshop` (masing-masing punya `*Input`).
- **PPM dan Materi PPM dipisah** menjadi tag sendiri (`PPM`, `Materi PPM`).
  Jangan pakai prefix `PPM / ...` dan jangan digabung dalam satu grup.
- **Jangan memakai kata "kegiatan"** di spec (tag, summary, deskripsi, schema).
- `x-tagGroups` hanya untuk `Master Data` dan `Diklat`. Pelatihan, PPM, dan
  Materi PPM dibiarkan sebagai tag mandiri.

### Aturan data & validasi

- `jenis_pelatihan` hanya dipakai oleh `diklat` (FK `jenis_pelatihan_uuid`);
  resource pelatihan lain tidak punya jenis pelatihan.
- `nip` unik.
- `jumlah_jam` dan `jumlah_jam_pelatihan` minimal `1`.
- Pada diklat, `sampai_tanggal_pelaksanaan` tidak boleh lebih awal dari
  `dari_tanggal_pelaksanaan`.
- Tanggal memakai format ISO `YYYY-MM-DD`.

## Konvensi kerja agent

- **Commit per domain**, bukan per aksi/perubahan kecil. Jangan membuat commit
  terpisah untuk tiap field atau tiap endpoint.
- Perubahan spec yang masih satu domain cukup di-amend ke commit domain tersebut
  selama belum di-push.
- `dev/` adalah scratch space lokal dan di-ignore git. Jangan commit isinya
  (dump SQL, catatan, script lokal).
- Setelah mengubah spec, validasi dengan:

  ```bash
  npx @redocly/cli lint openapi/simon-jp.yaml
  ```

  Target: **0 error**.
- Untuk membuka spec di Swagger Editor, bundle menjadi satu file:

  ```bash
  npx @redocly/cli bundle openapi/simon-jp.yaml -o openapi/simon-jp.bundled.yaml
  ```
- Jangan mengekspos kolom audit dan jangan memakai `id` numerik di kontrak API.

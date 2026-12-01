# Agent Guide — SIMON JP API

Dokumen ini merangkum aturan yang sudah disepakati untuk pengerjaan API SIMON JP.
Ikuti aturan ini saat mengubah spec, menulis kode, atau membuat commit.

## Konteks proyek

- SIMON JP = aplikasi **internal** untuk monitoring jam pelatihan pegawai.
- Sumber skema database: `dev/simon-jp.sql` (dump MariaDB, isi `dev/` di-ignore git).
- Spesifikasi API: root `openapi/simon-jp.yaml` (OpenAPI 3.2.1) dengan fragment
  per domain di `openapi/domains/<domain>/` dan komponen bersama di
  `openapi/shared/`.
- Repo berisi ASP.NET Core (`net11.0`) dengan dua bagian: kontrak API di
  `openapi/` dan implementasi endpoint di `Api/Features/`. Implementasi saat ini
  memakai data **in-memory (mock)** dan belum tersambung ke database. Layer EF
  Core + Npgsql (entity, konfigurasi mapping, migrations) sudah disiapkan untuk
  tahap berikutnya.
- Database asli memakai PK `bigint`. Backend memakai skema Postgres baru dengan
  PK internal `id bigint generated always as identity`, kolom `uuid` dengan
  hash index (non-unique), dan FK internal `*_id`. Kontrak API tetap memakai
  `uuid` dan `*Uuid`; `id`/`*_id` tidak diekspos. Nama kolom database memakai
  snake_case, sedangkan JSON API memakai camelCase. Skema dikelola lewat EF Core
  migrations di `Api/Data/Migrations`, dengan satu migration per tabel.
- Terapkan migration dengan:

  ```bash
  dotnet ef database update --project Api --startup-project Api
  ```

### Struktur kode

Struktur **feature folder** (vertical slice): satu folder per domain berisi semua
layer domain tersebut.

- `Api/Features/<Domain>/` berisi file domain:
  - `<Domain>.cs` — entity EF Core, inherit `Api.Common.BaseEntity`
  - `<Domain>Configuration.cs` — mapping tabel/kolom/index EF Core
  - `<Domain>Controller.cs` — layer HTTP MVC
  - `<Domain>Service.cs` — logika bisnis (opsional, hanya jika memang kompleks)
  - `<Domain>Dto.cs` — `<Domain>Request`, `<Domain>Response`, dan `<Domain>Mapping`
- Nama folder domain tetap **singular**, sama dengan nama entity
  (`Features/Bidang/`, `Features/Diklat/`), walaupun controller/route boleh plural.
- `AppDbContext` ada di `Api/Data/AppDbContext.cs`, dengan design-time factory di
  `Api/Data/AppDbContextFactory.cs` dan migrations di `Api/Data/Migrations/`.
  1 `DbContext` terpusat untuk semua entity.
- Utility lintas domain (mis. `BaseEntity`, `MapColumns()`) ada di `Api/Common/`;
  DTO yang dipakai lintas domain ada di `Api/Common/Dtos/`.
- Namespace mengikuti folder: `Api.Features.<Domain>`, `Api.Data`, `Api.Common`.
- Karena nama entity sama dengan nama namespace, referensi lintas domain memakai
  alias/fully-qualified type (mis. `JenisPelatihanEntity` di domain Diklat dan
  tipe entity di `AppDbContext`).
- `BaseEntity` menyediakan `Id` (`long`, identity, tidak diekspos) dan `Uuid`
  (`Guid`). Jangan mendeklarasikan ulang `Id`/`Uuid` di entity.
- `Program.cs` menyiapkan controller, `AppDbContext` (belum dipakai endpoint),
  seeder mock, dan endpoint probe `/health/db`.
- Endpoint memakai `InMemoryStore<T>` (singleton) dari `Api/Common/`, bukan
  database. `MockSeed` mengisi data pegawai dan jenis pelatihan awal. FK (`*Uuid`)
  divalidasi terhadap store mock dan menghasilkan `422` jika tidak ditemukan.
- Error memakai `ErrorResponse` (`message`, opsional `errors`). Validasi
  DataAnnotations dipetakan ke `422` lewat `InvalidModelStateResponseFactory`.
- Test integrasi ada di `Api.Tests/` (xUnit + `WebApplicationFactory<Program>`).
  Jalankan dengan `dotnet test Api.slnx -c Release`. CI di
  `.github/workflows/ci.yml` ikut menjalankan test dan mengunggah hasil `.trx`.

### DTO & serialisasi

- Entity **tidak** memakai atribut serialisasi (`[JsonIgnore]`, `[JsonPropertyName]`)
  maupun properti tampilan (`[NotMapped] *Uuid`). Entity hanya berisi mapping
  database (`[Column]` atau Fluent API).
- `<Domain>Dto.cs` berisi:
  - `<Domain>Request` — payload create/update. Kalau create dan update bentuknya
    sama, pakai satu tipe; pisah hanya jika aturannya berbeda.
  - `<Domain>Response` — bentuk baca untuk `GET` list dan `GET /{uuid}`. `POST`,
    `PUT`, dan `DELETE` tidak mengembalikan body, jadi tidak butuh response DTO.
  - `<Domain>Mapping` — extension method `ToEntity`, `Apply`, dan `ToResponse`.
    Mapping ditulis manual, tanpa AutoMapper.
- DTO lintas domain (mis. `PegawaiRingkasDto`, `JenisPelatihanRingkasDto`) ada di
  `Api/Common/Dtos/` beserta extension mapping-nya.
- JSON memakai **camelCase** (default serializer ASP.NET Core, mis.
  `pegawaiUuid`, `jumlahJam`). Jangan memasang `JsonNamingPolicy.SnakeCaseLower`
  dan jangan menambahkan `[JsonPropertyName]` per properti.
- snake_case hanya untuk nama kolom database (`MapColumns()` / `[Column]`).
- Request memakai **DataAnnotations** (`[Required]`, `[MaxLength]`, `[Range]`) agar
  validasi menghasilkan 422. Keberadaan FK (`*Uuid`) dicek di service.
- Nama properti DTO memakai PascalCase sesuai makna kontrak: `Bidang`,
  `JenisPelatihan`, `NomorSurat`, dst (bukan nama kolom DB seperti `NamaBidang`).

### Menambah perubahan skema

1. Ubah entity dan/atau `<Domain>Configuration.cs`.
2. Buat migration baru (satu migration per tabel):
   ```bash
   dotnet ef migrations add Create<Table> --project Api --startup-project Api
   ```
3. Terapkan dengan perintah di bagian konteks proyek.
4. Jangan mengedit file di `Api/Data/Migrations` secara manual.

## Aturan API

### Format & konvensi

- Gunakan **OpenAPI 3.2.1** (versi terbaru) dengan root `openapi/simon-jp.yaml`
  dan fragment per domain. Swagger UI 5.32+ sudah mendukung OpenAPI 3.2.
- Spec sumber harus **valid**. Untuk Swagger Editor (mis. editor.swagger.io),
  bundle dulu karena editor tersebut tidak membaca `$ref` antar-file.
- Spec hanya berisi **kontrak API**. Jangan menulis detail implementasi backend
  (skema/kolom database, EF Core, migration, nama file konfigurasi, dsb).
- Field nullable ditulis dengan `type: [string, "null"]`, bukan `nullable: true`
  (keyword itu sudah tidak ada sejak OpenAPI 3.1).
- **Tanpa API versioning** karena internal: server `http://localhost:5005`, jangan
  pakai `/api/v1` atau prefix versi lain.
- **Path singular**, bukan plural: `/bidang`, `/jenis-pelatihan`, `/diklat`, dst.
- **Semua identifier memakai UUID**, bukan `id`:
  - primary key: `uuid` (`type: string`, `format: uuid`)
  - path parameter: `/{uuid}`
  - foreign key: `pegawaiUuid`, `jenisPelatihanUuid`
  - jangan ada field `id` atau `*_id` di kontrak API
- **Kolom audit tidak diekspos ke FE**: `created_at` dan `updated_at` tidak boleh
  muncul di response schema maupun input.
- Response body hanya untuk `GET` list dan `GET /{uuid}` (`200`). `POST`
  mengembalikan `201` + header `Location` tanpa body; `PUT` dan `DELETE`
  mengembalikan `204` tanpa body.
- Error `404` dan `422` memakai schema `Error` (`message`, opsional `errors`).
- Data pegawai cukup `nip` + `nama`. **CRUD pegawai di-exclude dulu** dari spec.
- `PegawaiRingkas` (uuid, nip, nama) tetap boleh ditempel read-only di record
  pelatihan/diklat/PPM.

### Cakupan spec saat ini

Spec sudah mendefinisikan:

- CRUD master: bidang, jenis pelatihan, pangkat golongan
- CRUD pelatihan: belajar mandiri, coaching, LC, mentoring, seminar, webinar, workshop
- CRUD diklat
- CRUD PPM dan materi PPM

Skema database (entity + configuration + migrations) sudah mencakup semua
resource di atas. Implementasi endpoint belum ada.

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

- `jenisPelatihan` hanya dipakai oleh `diklat` (FK `jenisPelatihanUuid`);
  resource pelatihan lain tidak punya jenis pelatihan.
- `nip` unik.
- `jumlahJam` dan `jumlahJamPelatihan` minimal `1`.
- Pada diklat, `sampaiTanggalPelaksanaan` tidak boleh lebih awal dari
  `dariTanggalPelaksanaan`.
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

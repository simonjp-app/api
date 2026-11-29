-- SIMON JP database schema (PostgreSQL).
-- Primary keys use UUID, matching the API contract. Foreign keys point at
-- pegawai_uuid / jenis_pelatihan_uuid instead of the legacy bigint ids.

CREATE TABLE IF NOT EXISTS pegawais (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    nip varchar(255) NOT NULL UNIQUE,
    nama varchar(255) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS bidangs (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    bidang varchar(255) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS jenis_pelatihans (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    jenis_pelatihan varchar(255) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS pangkat_golongans (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    jenjang varchar(255) NOT NULL,
    pangkat varchar(255) NOT NULL,
    golongan varchar(255) NOT NULL,
    ruang varchar(255) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS belajar_mandiris (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS coachings (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS lcs (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS mentorings (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS seminars (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS webinars (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS workshops (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam integer NOT NULL CHECK (jumlah_jam >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS diklats (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    jenis_pelatihan_uuid uuid NOT NULL REFERENCES jenis_pelatihans (uuid),
    nomor_surat varchar(255) NOT NULL,
    materi_pengembangan varchar(255) NOT NULL,
    dari_tanggal_pelaksanaan date NOT NULL,
    sampai_tanggal_pelaksanaan date NOT NULL,
    jumlah_jam_pelatihan integer NOT NULL CHECK (jumlah_jam_pelatihan >= 1),
    filename varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT diklats_tanggal_check CHECK (sampai_tanggal_pelaksanaan >= dari_tanggal_pelaksanaan)
);

CREATE TABLE IF NOT EXISTS ppms (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    pegawai_uuid uuid NOT NULL REFERENCES pegawais (uuid),
    nomor_surat varchar(255) NOT NULL,
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    jumlah_jam_pelatihan integer NOT NULL CHECK (jumlah_jam_pelatihan >= 1),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS materi_ppms (
    uuid uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    nomor_surat varchar(255),
    nama_pemateri varchar(255),
    materi_pengembangan varchar(255) NOT NULL,
    tanggal_pelaksanaan date NOT NULL,
    link_materi varchar(255),
    link_dokumentasi varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS belajar_mandiris_pegawai_uuid_index ON belajar_mandiris (pegawai_uuid);
CREATE INDEX IF NOT EXISTS coachings_pegawai_uuid_index ON coachings (pegawai_uuid);
CREATE INDEX IF NOT EXISTS lcs_pegawai_uuid_index ON lcs (pegawai_uuid);
CREATE INDEX IF NOT EXISTS mentorings_pegawai_uuid_index ON mentorings (pegawai_uuid);
CREATE INDEX IF NOT EXISTS seminars_pegawai_uuid_index ON seminars (pegawai_uuid);
CREATE INDEX IF NOT EXISTS webinars_pegawai_uuid_index ON webinars (pegawai_uuid);
CREATE INDEX IF NOT EXISTS workshops_pegawai_uuid_index ON workshops (pegawai_uuid);
CREATE INDEX IF NOT EXISTS diklats_pegawai_uuid_index ON diklats (pegawai_uuid);
CREATE INDEX IF NOT EXISTS diklats_jenis_pelatihan_uuid_index ON diklats (jenis_pelatihan_uuid);
CREATE INDEX IF NOT EXISTS ppms_pegawai_uuid_index ON ppms (pegawai_uuid);
CREATE INDEX IF NOT EXISTS materi_ppms_tanggal_pelaksanaan_index ON materi_ppms (tanggal_pelaksanaan);

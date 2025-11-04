CREATE DATABASE feedback

CREATE TABLE "usuarios" (
  "id" uuid PRIMARY KEY,
  "nome" varchar(255),
  "sm" bool
);

CREATE TABLE "mensagens" (
  "id" uuid PRIMARY KEY,
  "usuario_id" uuid,
  "conteudo" varchar(1024),
  "aceita" bool,
  "motivo_rejeicao" varchar(512)
);

ALTER TABLE "mensagens" ADD FOREIGN KEY ("usuario_id") REFERENCES "usuarios" ("id");
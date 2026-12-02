using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Toons.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExtensionesDeDiseno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "activo",
                table: "usuarios",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "avatar_url",
                table: "usuarios",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ultimo_acceso",
                table: "usuarios",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "roles",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "puede_administrar",
                table: "roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "puede_moderar",
                table: "roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "puede_publicar",
                table: "roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "clasificacion_edad",
                table: "obras",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "todo_publico");

            migrationBuilder.AddColumn<string>(
                name: "estado",
                table: "obras",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "en_emision");

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_actualizacion",
                table: "obras",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "tipo",
                table: "obras",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "webtoon");

            migrationBuilder.AddColumn<bool>(
                name: "completado",
                table: "lecturas",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ultima_pagina",
                table: "lecturas",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<bool>(
                name: "activo",
                table: "idiomas",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "codigo",
                table: "idiomas",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "etiquetas",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "comentario_padre_id",
                table: "comentarios",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "visible",
                table: "comentarios",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_obras_clasificacion_edad",
                table: "obras",
                sql: "clasificacion_edad IN ('todo_publico', '+13', '+16', '+18')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_obras_estado",
                table: "obras",
                sql: "estado IN ('en_emision', 'finalizada', 'pausada', 'cancelada')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_obras_tipo",
                table: "obras",
                sql: "tipo IN ('manga', 'manhwa', 'manhua', 'webtoon', 'comic')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_lecturas_ultima_pagina",
                table: "lecturas",
                sql: "ultima_pagina >= 1");

            migrationBuilder.CreateIndex(
                name: "ix_idiomas_codigo",
                table: "idiomas",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_comentarios_comentario_padre_id",
                table: "comentarios",
                column: "comentario_padre_id");

            migrationBuilder.AddForeignKey(
                name: "fk_comentarios_comentarios_comentario_padre_id",
                table: "comentarios",
                column: "comentario_padre_id",
                principalTable: "comentarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION fn_obras_actualizacion() RETURNS trigger AS $$
                BEGIN
                    NEW.fecha_actualizacion := now();
                    RETURN NEW;
                END;
                $$ LANGUAGE plpgsql;

                CREATE TRIGGER trg_obras_actualizacion
                BEFORE UPDATE ON obras
                FOR EACH ROW EXECUTE FUNCTION fn_obras_actualizacion();

                CREATE OR REPLACE FUNCTION fn_lecturas_fecha() RETURNS trigger AS $$
                BEGIN
                    NEW.fecha_lectura := now();
                    RETURN NEW;
                END;
                $$ LANGUAGE plpgsql;

                CREATE TRIGGER trg_lecturas_fecha
                BEFORE UPDATE ON lecturas
                FOR EACH ROW EXECUTE FUNCTION fn_lecturas_fecha();

                CREATE OR REPLACE FUNCTION fn_calificaciones_fecha() RETURNS trigger AS $$
                BEGIN
                    NEW.fecha := now();
                    RETURN NEW;
                END;
                $$ LANGUAGE plpgsql;

                CREATE TRIGGER trg_calificaciones_fecha
                BEFORE UPDATE ON calificaciones
                FOR EACH ROW EXECUTE FUNCTION fn_calificaciones_fecha();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS trg_obras_actualizacion ON obras;
                DROP TRIGGER IF EXISTS trg_lecturas_fecha ON lecturas;
                DROP TRIGGER IF EXISTS trg_calificaciones_fecha ON calificaciones;
                DROP FUNCTION IF EXISTS fn_obras_actualizacion();
                DROP FUNCTION IF EXISTS fn_lecturas_fecha();
                DROP FUNCTION IF EXISTS fn_calificaciones_fecha();
                """);

            migrationBuilder.DropForeignKey(
                name: "fk_comentarios_comentarios_comentario_padre_id",
                table: "comentarios");

            migrationBuilder.DropCheckConstraint(
                name: "ck_obras_clasificacion_edad",
                table: "obras");

            migrationBuilder.DropCheckConstraint(
                name: "ck_obras_estado",
                table: "obras");

            migrationBuilder.DropCheckConstraint(
                name: "ck_obras_tipo",
                table: "obras");

            migrationBuilder.DropCheckConstraint(
                name: "ck_lecturas_ultima_pagina",
                table: "lecturas");

            migrationBuilder.DropIndex(
                name: "ix_idiomas_codigo",
                table: "idiomas");

            migrationBuilder.DropIndex(
                name: "ix_comentarios_comentario_padre_id",
                table: "comentarios");

            migrationBuilder.DropColumn(
                name: "activo",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "avatar_url",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "ultimo_acceso",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "puede_administrar",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "puede_moderar",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "puede_publicar",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "clasificacion_edad",
                table: "obras");

            migrationBuilder.DropColumn(
                name: "estado",
                table: "obras");

            migrationBuilder.DropColumn(
                name: "fecha_actualizacion",
                table: "obras");

            migrationBuilder.DropColumn(
                name: "tipo",
                table: "obras");

            migrationBuilder.DropColumn(
                name: "completado",
                table: "lecturas");

            migrationBuilder.DropColumn(
                name: "ultima_pagina",
                table: "lecturas");

            migrationBuilder.DropColumn(
                name: "activo",
                table: "idiomas");

            migrationBuilder.DropColumn(
                name: "codigo",
                table: "idiomas");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "etiquetas");

            migrationBuilder.DropColumn(
                name: "comentario_padre_id",
                table: "comentarios");

            migrationBuilder.DropColumn(
                name: "visible",
                table: "comentarios");
        }
    }
}

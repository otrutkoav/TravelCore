using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TourCore.Infrastructure.Postgres.Persistence;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    [DbContext(typeof(TourCoreDbContext))]
    [Migration("20261125150000_SeedStandardAccommodationDictionaries")]
    public partial class SeedStandardAccommodationDictionaries : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
DO $$
DECLARE
    rule_1ad integer;
    rule_2ad integer;
    rule_3ad integer;
    rule_4ad integer;
    rule_1ad_1ch integer;
    rule_2ad_1ch integer;
    rule_1ad_2ch integer;
    rule_2ad_2ch integer;
    rule_3ad_1ch integer;
BEGIN
    SELECT "Id" INTO rule_1ad FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 1 AND "ChildrenCount" = 0 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_1ad IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (1, 0, FALSE, NOW()) RETURNING "Id" INTO rule_1ad;
    END IF;

    SELECT "Id" INTO rule_2ad FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 2 AND "ChildrenCount" = 0 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_2ad IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (2, 0, FALSE, NOW()) RETURNING "Id" INTO rule_2ad;
    END IF;

    SELECT "Id" INTO rule_3ad FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 3 AND "ChildrenCount" = 0 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_3ad IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (3, 0, FALSE, NOW()) RETURNING "Id" INTO rule_3ad;
    END IF;

    SELECT "Id" INTO rule_4ad FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 4 AND "ChildrenCount" = 0 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_4ad IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (4, 0, FALSE, NOW()) RETURNING "Id" INTO rule_4ad;
    END IF;

    SELECT "Id" INTO rule_1ad_1ch FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 1 AND "ChildrenCount" = 1 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_1ad_1ch IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (1, 1, FALSE, NOW()) RETURNING "Id" INTO rule_1ad_1ch;
    END IF;

    SELECT "Id" INTO rule_2ad_1ch FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 2 AND "ChildrenCount" = 1 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_2ad_1ch IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (2, 1, FALSE, NOW()) RETURNING "Id" INTO rule_2ad_1ch;
    END IF;

    SELECT "Id" INTO rule_1ad_2ch FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 1 AND "ChildrenCount" = 2 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_1ad_2ch IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (1, 2, FALSE, NOW()) RETURNING "Id" INTO rule_1ad_2ch;
    END IF;

    SELECT "Id" INTO rule_2ad_2ch FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 2 AND "ChildrenCount" = 2 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_2ad_2ch IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (2, 2, FALSE, NOW()) RETURNING "Id" INTO rule_2ad_2ch;
    END IF;

    SELECT "Id" INTO rule_3ad_1ch FROM "AccommodationPlacementRules"
    WHERE "AdultsCount" = 3 AND "ChildrenCount" = 1 AND NOT "ChildrenAreInfants" LIMIT 1;
    IF rule_3ad_1ch IS NULL THEN
        INSERT INTO "AccommodationPlacementRules" ("AdultsCount", "ChildrenCount", "ChildrenAreInfants", "CreatedAt")
        VALUES (3, 1, FALSE, NOW()) RETURNING "Id" INTO rule_3ad_1ch;
    END IF;

    INSERT INTO "AccommodationPlacementRuleAgeRanges"
        ("AccommodationPlacementRuleId", "AgeFrom", "AgeTo", "CreatedAt")
    SELECT rule_id, 0, 17, NOW()
    FROM unnest(ARRAY[rule_1ad_1ch, rule_2ad_1ch, rule_3ad_1ch]) AS rule_id
    WHERE NOT EXISTS (
        SELECT 1 FROM "AccommodationPlacementRuleAgeRanges" age
        WHERE age."AccommodationPlacementRuleId" = rule_id);

    INSERT INTO "AccommodationPlacementRuleAgeRanges"
        ("AccommodationPlacementRuleId", "AgeFrom", "AgeTo", "CreatedAt")
    SELECT source.rule_id, 0, 17, NOW()
    FROM (VALUES (rule_1ad_2ch), (rule_2ad_2ch)) AS source(rule_id)
    CROSS JOIN LATERAL generate_series(
        1,
        GREATEST(0, 2 - (SELECT COUNT(*)::integer
                         FROM "AccommodationPlacementRuleAgeRanges" age
                         WHERE age."AccommodationPlacementRuleId" = source.rule_id))) missing_range;

    INSERT INTO "AccommodationTypes"
        ("Code", "Name", "NameEn", "IsMain", "AgeFrom", "AgeTo", "PerRoom", "SortOrder",
         "Description", "MainPlacementRuleId", "ExtraPlacementRuleId", "CreatedAt")
    SELECT seed.*
    FROM (VALUES
        ('1AD', '1 взрослый', '1 adult', TRUE, NULL::smallint, NULL::smallint, 1::smallint, 10, 'Одноместное размещение', rule_1ad, NULL::integer, NOW()),
        ('2AD', '2 взрослых', '2 adults', TRUE, NULL::smallint, NULL::smallint, 1::smallint, 20, 'Двухместное размещение', rule_2ad, NULL::integer, NOW()),
        ('3AD', '3 взрослых', '3 adults', TRUE, NULL::smallint, NULL::smallint, 1::smallint, 30, 'Трёхместное размещение', rule_3ad, NULL::integer, NOW()),
        ('4AD', '4 взрослых', '4 adults', TRUE, NULL::smallint, NULL::smallint, 1::smallint, 40, 'Четырёхместное размещение', rule_4ad, NULL::integer, NOW()),
        ('1AD1CH', '1 взрослый + 1 ребёнок', '1 adult + 1 child', TRUE, 0::smallint, 17::smallint, 1::smallint, 50, NULL::text, rule_1ad_1ch, NULL::integer, NOW()),
        ('2AD1CH', '2 взрослых + 1 ребёнок', '2 adults + 1 child', TRUE, 0::smallint, 17::smallint, 1::smallint, 60, NULL::text, rule_2ad_1ch, NULL::integer, NOW()),
        ('1AD2CH', '1 взрослый + 2 ребёнка', '1 adult + 2 children', TRUE, 0::smallint, 17::smallint, 1::smallint, 70, NULL::text, rule_1ad_2ch, NULL::integer, NOW()),
        ('2AD2CH', '2 взрослых + 2 ребёнка', '2 adults + 2 children', TRUE, 0::smallint, 17::smallint, 1::smallint, 80, NULL::text, rule_2ad_2ch, NULL::integer, NOW()),
        ('3AD1CH', '3 взрослых + 1 ребёнок', '3 adults + 1 child', TRUE, 0::smallint, 17::smallint, 1::smallint, 90, NULL::text, rule_3ad_1ch, NULL::integer, NOW())
    ) AS seed("Code", "Name", "NameEn", "IsMain", "AgeFrom", "AgeTo", "PerRoom", "SortOrder",
              "Description", "MainPlacementRuleId", "ExtraPlacementRuleId", "CreatedAt")
    WHERE NOT EXISTS (SELECT 1 FROM "AccommodationTypes" type WHERE type."Code" = seed."Code");
END $$;
""");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
DELETE FROM "AccommodationTypes"
WHERE "Code" IN ('1AD','2AD','3AD','4AD','1AD1CH','2AD1CH','1AD2CH','2AD2CH','3AD1CH');
""");
        }
    }
}

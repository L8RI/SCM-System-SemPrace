-- 1. FOREIGN KEY CONSTRAINTS
--------------------------------------------------------
--  Ref Constraints for Table CLENOVE_KLUBU
--------------------------------------------------------

  ALTER TABLE "ST72491"."CLENOVE_KLUBU" ADD CONSTRAINT "CLEN_KLUBU_PERSON_FK" FOREIGN KEY ("CLEN_KLUBU_ID")
	  REFERENCES "ST72491"."OSOBY" ("OSOBA_ID") ENABLE;
  ALTER TABLE "ST72491"."CLENOVE_KLUBU" ADD CONSTRAINT "CLEN_KLUBU_TYM_FK" FOREIGN KEY ("TYM_ID")
	  REFERENCES "ST72491"."TYMY" ("TYM_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table OSOBY
--------------------------------------------------------

  ALTER TABLE "ST72491"."OSOBY" ADD CONSTRAINT "PERSON_SPORTOVNI_DISCIPLINA_FK" FOREIGN KEY ("SPORTOVNI_DISCIPLINA_ID")
	  REFERENCES "ST72491"."SPORTOVNI_DISCIPLINY" ("SPORTOVNI_DISCIPLINA_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table SOUTEZE
--------------------------------------------------------

  ALTER TABLE "ST72491"."SOUTEZE" ADD CONSTRAINT "SOUTEZ_PRIZE_FK" FOREIGN KEY ("CENA_ID")
	  REFERENCES "ST72491"."CENY" ("CENA_ID") ENABLE;
  ALTER TABLE "ST72491"."SOUTEZE" ADD CONSTRAINT "SOUTEZ_SPORTOVNI_DISCIPLINA_FK" FOREIGN KEY ("SPORTOVNI_DISCIPLINA_ID")
	  REFERENCES "ST72491"."SPORTOVNI_DISCIPLINY" ("SPORTOVNI_DISCIPLINA_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table TRENERI
--------------------------------------------------------

  ALTER TABLE "ST72491"."TRENERI" ADD CONSTRAINT "TRENER_PERSON_FK" FOREIGN KEY ("TRENER_ID")
	  REFERENCES "ST72491"."OSOBY" ("OSOBA_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table TRENINKY
--------------------------------------------------------

  ALTER TABLE "ST72491"."TRENINKY" ADD CONSTRAINT "TRENINKY_TYPY_TRENINKU_FK" FOREIGN KEY ("TYP_TRENINKU_ID")
	  REFERENCES "ST72491"."TYPY_TRENINKU" ("TYP_TRENINKU_ID") ENABLE;
  ALTER TABLE "ST72491"."TRENINKY" ADD CONSTRAINT "TRENINK_SPORTOVNI_DISCIPLINA_FK" FOREIGN KEY ("SPORTOVNI_DISCIPLINA_ID")
	  REFERENCES "ST72491"."SPORTOVNI_DISCIPLINY" ("SPORTOVNI_DISCIPLINA_ID") ENABLE;
  ALTER TABLE "ST72491"."TRENINKY" ADD CONSTRAINT "TRENINK_TRENER_FK" FOREIGN KEY ("TRENER_ID")
	  REFERENCES "ST72491"."TRENERI" ("TRENER_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table TRENINKY_CLENU_KLUBU
--------------------------------------------------------

  ALTER TABLE "ST72491"."TRENINKY_CLENU_KLUBU" ADD CONSTRAINT "TRENINK_CLEN_KLUBU_CLEN_KLUBU_FK" FOREIGN KEY ("CLEN_KLUBU_ID")
	  REFERENCES "ST72491"."CLENOVE_KLUBU" ("CLEN_KLUBU_ID") ON DELETE CASCADE ENABLE;
  ALTER TABLE "ST72491"."TRENINKY_CLENU_KLUBU" ADD CONSTRAINT "TRENINK_CLEN_KLUBU_TRENINK_FK" FOREIGN KEY ("TRENINK_ID")
	  REFERENCES "ST72491"."TRENINKY" ("TRENINK_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table TYMY
--------------------------------------------------------

  ALTER TABLE "ST72491"."TYMY" ADD CONSTRAINT "TYMY_TRENERI_FK" FOREIGN KEY ("TRENER_ID")
	  REFERENCES "ST72491"."TRENERI" ("TRENER_ID") ENABLE;
  ALTER TABLE "ST72491"."TYMY" ADD CONSTRAINT "TYM_SPONZOR_FK" FOREIGN KEY ("SPONZOR_ID")
	  REFERENCES "ST72491"."SPONZORI" ("SPONZOR_ID") ENABLE;
  ALTER TABLE "ST72491"."TYMY" ADD CONSTRAINT "TYM_SPORTOVNI_DISCIPLINA_FK" FOREIGN KEY ("SPORTOVNI_DISCIPLINA_ID")
	  REFERENCES "ST72491"."SPORTOVNI_DISCIPLINY" ("SPORTOVNI_DISCIPLINA_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table UZIVATELE
--------------------------------------------------------

  ALTER TABLE "ST72491"."UZIVATELE" ADD CONSTRAINT "FK_UZIVATELE_OSOBA" FOREIGN KEY ("OSOBA_ID")
	  REFERENCES "ST72491"."OSOBY" ("OSOBA_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table VYSLEDKY_SOUTEZI
--------------------------------------------------------

  ALTER TABLE "ST72491"."VYSLEDKY_SOUTEZI" ADD CONSTRAINT "VYSLEDEK_SOUTEZ_SOUTEZ_FK" FOREIGN KEY ("SOUTEZ_ID")
	  REFERENCES "ST72491"."SOUTEZE" ("SOUTEZ_ID") ENABLE;
  ALTER TABLE "ST72491"."VYSLEDKY_SOUTEZI" ADD CONSTRAINT "VYSLEDEK_SOUTEZ_TYM_FK" FOREIGN KEY ("TYM_ID")
	  REFERENCES "ST72491"."TYMY" ("TYM_ID") ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table VYSLEDKY_ZAPASU
--------------------------------------------------------

  ALTER TABLE "ST72491"."VYSLEDKY_ZAPASU" ADD CONSTRAINT "VYSLEDEK_ZAPAS_ZAPAS_FK" FOREIGN KEY ("ZAPAS_ID")
	  REFERENCES "ST72491"."ZAPASY" ("ZAPAS_ID") ON DELETE CASCADE ENABLE;
--------------------------------------------------------
--  Ref Constraints for Table ZAPASY
--------------------------------------------------------

  ALTER TABLE "ST72491"."ZAPASY" ADD CONSTRAINT "ZAPASY_SOUTEZE_FK" FOREIGN KEY ("SOUTEZ_ID")
	  REFERENCES "ST72491"."SOUTEZE" ("SOUTEZ_ID") ENABLE;
  ALTER TABLE "ST72491"."ZAPASY" ADD CONSTRAINT "ZAPAS_TYM_FK" FOREIGN KEY ("TYM_ID")
	  REFERENCES "ST72491"."TYMY" ("TYM_ID") ENABLE;

-- 2. VIEWS
--------------------------------------------------------
--  DDL for View PLAYER_TEAM_VIEW
--------------------------------------------------------

  CREATE OR REPLACE FORCE EDITIONABLE VIEW "ST72491"."PLAYER_TEAM_VIEW" ("JMENO", "PRIJMENI", "NAZEV_TYMU") AS 
  SELECT OSOBY.JMENO, OSOBY.PRIJMENI, TYMY.NAZEV_TYMU FROM OSOBY JOIN CLENOVE_KLUBU ON OSOBY.OSOBA_ID = CLENOVE_KLUBU.CLEN_KLUBU_ID JOIN TYMY ON CLENOVE_KLUBU.TYM_ID = TYMY.TYM_ID
;
--------------------------------------------------------
--  DDL for View V_TRENINKY_CLENU_INFO
--------------------------------------------------------

  CREATE OR REPLACE FORCE EDITIONABLE VIEW "ST72491"."V_TRENINKY_CLENU_INFO" ("CLEN_KLUBU_ID", "BODY", "TRENER_JMENO", "TRENER_PRIJMENI", "DATUM_TRENINKU", "TYP_TRENINKU") AS 
  SELECT 
    tck.CLEN_KLUBU_ID,
    tck.BODY AS BODY,
    o.JMENO AS TRENER_JMENO,
    o.PRIJMENI AS TRENER_PRIJMENI,
    t.DATUM AS DATUM_TRENINKU,
    tt.NAZEV AS TYP_TRENINKU
FROM TRENINKY_CLENU_KLUBU tck
JOIN TRENINKY t ON t.TRENINK_ID = tck.TRENINK_ID
JOIN TRENERI tr ON t.TRENER_ID = tr.TRENER_ID
JOIN OSOBY o ON tr.TRENER_ID = o.OSOBA_ID
JOIN TYPY_TRENINKU tt ON t.TYP_TRENINKU_ID = tt.TYP_TRENINKU_ID
;
--------------------------------------------------------
--  DDL for View V_ZEBREK_CLENU
--------------------------------------------------------

  CREATE OR REPLACE FORCE EDITIONABLE VIEW "ST72491"."V_ZEBREK_CLENU" ("CLEN_KLUBU_ID", "CELE_JMENO", "NAZEV_TYMU", "DISCIPLINA", "AKTUALNI_BODY", "POCET_TRENINKU", "PORADI") AS 
  SELECT
    ck.CLEN_KLUBU_ID,
    o.JMENO || ' ' || o.PRIJMENI AS CELE_JMENO,
    NVL(t.NAZEV_TYMU, 'Bez týmu') AS NAZEV_TYMU,
    sd.NAZEV AS DISCIPLINA,
    ck.BODY AS AKTUALNI_BODY,
    COUNT(tc.TRENINK_ID) AS POCET_TRENINKU,
    RANK() OVER (ORDER BY ck.BODY DESC, COUNT(tc.TRENINK_ID) DESC) AS PORADI
FROM CLENOVE_KLUBU ck
JOIN OSOBY o ON o.OSOBA_ID = ck.CLEN_KLUBU_ID
JOIN SPORTOVNI_DISCIPLINY sd ON sd.SPORTOVNI_DISCIPLINA_ID = o.SPORTOVNI_DISCIPLINA_ID
LEFT JOIN TYMY t ON t.TYM_ID = ck.TYM_ID
LEFT JOIN TRENINKY_CLENU_KLUBU tc ON tc.CLEN_KLUBU_ID = ck.CLEN_KLUBU_ID
GROUP BY
    ck.CLEN_KLUBU_ID,
    o.JMENO,
    o.PRIJMENI,
    t.NAZEV_TYMU,
    sd.NAZEV,
    ck.BODY
;

-- 3. TRIGGERS, PROCEDURES & FUNCTIONS
--------------------------------------------------------
--  DDL for Trigger ARC_FKARC_3_CLENOVE_KLUBU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."ARC_FKARC_3_CLENOVE_KLUBU" 
BEFORE INSERT OR UPDATE OF clen_klubu_id 
ON CLENOVE_KLUBU 
FOR EACH ROW 
DECLARE 
    d CHAR (1); 
BEGIN 
    SELECT A.typosoby INTO d 
    FROM OSOBY A 
    WHERE A.osoba_id = :new.clen_klubu_id; 
    IF (d IS NULL OR d <> 'C') THEN 
        raise_application_error(-20223,'FK clen_klubu_person_fk in Table CLENOVE_KLUBU violates Arc constraint on Table OSOBY - discriminator column typosoby doesn''t have value ''C'''); 
    END IF; 
    EXCEPTION 
    WHEN NO_DATA_FOUND THEN 
        NULL; 
    WHEN OTHERS THEN 
        RAISE; 
END; 

/
ALTER TRIGGER "ST72491"."ARC_FKARC_3_CLENOVE_KLUBU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger ARC_FKARC_3_TRENERI
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."ARC_FKARC_3_TRENERI" 
BEFORE INSERT OR UPDATE OF trener_id 
ON TRENERI 
FOR EACH ROW 
DECLARE 
    d CHAR (1); 
BEGIN 
    SELECT A.typosoby INTO d 
    FROM OSOBY A 
    WHERE A.osoba_id = :new.trener_id; 
    IF (d IS NULL OR d <> 'T') THEN 
        raise_application_error(-20223,'FK trener_person_fk in Table TRENERI violates Arc constraint on Table OSOBY - discriminator column typosoby doesn''t have value ''T'''); 
    END IF; 
    EXCEPTION 
    WHEN NO_DATA_FOUND THEN 
        NULL; 
    WHEN OTHERS THEN 
        RAISE; 
END; 

/
ALTER TRIGGER "ST72491"."ARC_FKARC_3_TRENERI" ENABLE;
--------------------------------------------------------
--  DDL for Trigger CHECK_PLAT
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."CHECK_PLAT" 
    BEFORE INSERT OR UPDATE ON TYMY 
    FOR EACH ROW 
BEGIN
    IF :NEW.PLAT < 500 THEN
        RAISE_APPLICATION_ERROR(-20003, 'Hodnota atributu VYSE_ODMEN nemůže být menší než 500.');
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."CHECK_PLAT" ENABLE;
--------------------------------------------------------
--  DDL for Trigger CHECK_SPORTOVNI_DISCIPLINA_TRENER_A_CLEN_KLUBU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."CHECK_SPORTOVNI_DISCIPLINA_TRENER_A_CLEN_KLUBU" 
    BEFORE INSERT OR UPDATE ON TRENINKY 
    FOR EACH ROW 
DECLARE
    v_trener_disciplina NUMBER;
    v_clen_disciplina   NUMBER;
BEGIN
    SELECT OSOBY.SPORTOVNI_DISCIPLINA_ID
    INTO v_trener_disciplina
    FROM TRENERI
    JOIN OSOBY ON TRENERI.TRENER_ID = OSOBY.OSOBA_ID
    WHERE TRENERI.TRENER_ID = :NEW.TRENER_ID;

    SELECT COUNT(*)
    INTO v_clen_disciplina
    FROM CLENOVE_KLUBU
    JOIN OSOBY ON CLENOVE_KLUBU.CLEN_KLUBU_ID = OSOBY.OSOBA_ID
    WHERE OSOBY.SPORTOVNI_DISCIPLINA_ID = :NEW.SPORTOVNI_DISCIPLINA_ID;

    IF :NEW.SPORTOVNI_DISCIPLINA_ID != v_trener_disciplina OR v_clen_disciplina = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Sportovní disciplína tréninku musí odpovídat disciplíně trenéra a člena klubu.');
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."CHECK_SPORTOVNI_DISCIPLINA_TRENER_A_CLEN_KLUBU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger CHECK_SPORTOVNI_DISCIPLINU_TYMU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."CHECK_SPORTOVNI_DISCIPLINU_TYMU" 
    BEFORE INSERT ON VYSLEDKY_SOUTEZI 
    FOR EACH ROW 
DECLARE
    v_team_sport_id NUMBER; 
    v_competition_sport_id NUMBER;
BEGIN
    SELECT SPORTOVNI_DISCIPLINA_ID
    INTO v_team_sport_id
    FROM TYMY
    WHERE TYM_ID = :NEW.TYM_ID;

    SELECT SPORTOVNI_DISCIPLINA_ID
    INTO v_competition_sport_id
    FROM SOUTEZE
    WHERE SOUTEZ_ID = :NEW.SOUTEZ_ID;

    IF v_team_sport_id != v_competition_sport_id THEN
        RAISE_APPLICATION_ERROR(-20001, 'Tým nemůže soutěžit s jiným sportem.');
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."CHECK_SPORTOVNI_DISCIPLINU_TYMU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger CHECK_TRENER_ZKUSENOST
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."CHECK_TRENER_ZKUSENOST" 
    BEFORE INSERT OR UPDATE ON TYMY 
    FOR EACH ROW 
DECLARE
    v_zkusenost NUMBER;
BEGIN
    SELECT ZKUSENOST 
    INTO v_zkusenost 
    FROM TRENERI 
    WHERE TRENER_ID = :NEW.TRENER_ID;

    IF v_zkusenost < 5 THEN
        RAISE_APPLICATION_ERROR(-20003, 'Trenér nesmí být trenérem týmu, pokud má méně než 5 let zkušeností.');
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."CHECK_TRENER_ZKUSENOST" ENABLE;
--------------------------------------------------------
--  DDL for Trigger SPOCITAT_A_ZVYSIT_CENU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."SPOCITAT_A_ZVYSIT_CENU" 
    AFTER INSERT ON VYSLEDKY_SOUTEZI 
    FOR EACH ROW 
DECLARE
    v_sponzor_id NUMBER;       
    v_cena_id NUMBER;         
    v_cena_castka NUMBER;   
    v_konecna_castka NUMBER;     
BEGIN
    SELECT SPONZOR_ID
    INTO v_sponzor_id
    FROM TYMY
    WHERE TYM_ID = :NEW.TYM_ID;

    SELECT CENA_ID
    INTO v_cena_id
    FROM SOUTEZE
    WHERE SOUTEZ_ID = :NEW.SOUTEZ_ID;

    SELECT CASTKA
    INTO v_cena_castka
    FROM CENY
    WHERE CENA_ID = v_cena_id;

    IF :NEW.MISTO = 1 THEN
        v_konecna_castka := v_cena_castka * 0.60; 
    ELSIF :NEW.MISTO = 2 THEN
        v_konecna_castka := v_cena_castka * 0.30;
    ELSIF :NEW.MISTO = 3 THEN
        v_konecna_castka := v_cena_castka * 0.10; 
    ELSE
        v_konecna_castka := 0;  
    END IF;

    IF v_sponzor_id IS NOT NULL THEN
        v_konecna_castka := v_konecna_castka * 1.25;
    END IF;

    UPDATE TYMY
    SET vyse_odmen = vyse_odmen + v_konecna_castka
    WHERE TYM_ID = :NEW.TYM_ID;
END; 

/
ALTER TRIGGER "ST72491"."SPOCITAT_A_ZVYSIT_CENU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_BINARNI_OBSAH
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_BINARNI_OBSAH" 
BEFORE INSERT ON BINARNI_OBSAH
FOR EACH ROW
 WHEN (NEW.binarni_obsah_id IS NULL) BEGIN
    :NEW.binarni_obsah_id := SEQ_BINARNI_OBSAH_ID.NEXTVAL;
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_BINARNI_OBSAH" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_CLEN
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_CLEN" 
BEFORE INSERT ON CLENOVE_KLUBU 
FOR EACH ROW 
 WHEN (NEW.clen_klubu_id IS NULL) BEGIN 
    :NEW.clen_klubu_id := seq_universal_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_CLEN" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_HISTORIE_ZMEN
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_HISTORIE_ZMEN" 
BEFORE INSERT ON HISTORIE_ZMEN
FOR EACH ROW
 WHEN (NEW.historie_zmen_id IS NULL) BEGIN
    :NEW.historie_zmen_id := SEQ_HISTORIE_ZMEN_ID.NEXTVAL;
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_HISTORIE_ZMEN" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_OSOBA
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_OSOBA" 
BEFORE INSERT ON OSOBY 
FOR EACH ROW 
 WHEN (NEW.osoba_id IS NULL) BEGIN 
    :NEW.osoba_id := seq_osoba_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_OSOBA" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_PRIZE
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_PRIZE" 
BEFORE INSERT ON CENY 
FOR EACH ROW 
 WHEN (NEW.cena_id IS NULL) BEGIN 
    :NEW.cena_id := seq_prize_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_PRIZE" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_SOUTEZ
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_SOUTEZ" 
BEFORE INSERT ON SOUTEZE 
FOR EACH ROW 
 WHEN (NEW.soutez_id IS NULL) BEGIN 
    :NEW.soutez_id := seq_soutez_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_SOUTEZ" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_SPONZOR
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_SPONZOR" 
BEFORE INSERT ON SPONZORI 
FOR EACH ROW 
 WHEN (NEW.sponzor_id IS NULL) BEGIN 
    :NEW.sponzor_id := seq_sponzor_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_SPONZOR" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_SPORTOVNI_DISCIPLINA
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_SPORTOVNI_DISCIPLINA" 
BEFORE INSERT ON SPORTOVNI_DISCIPLINY 
FOR EACH ROW 
 WHEN (NEW.sportovni_disciplina_id IS NULL) BEGIN 
    :NEW.sportovni_disciplina_id := seq_sportovni_disciplina_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_SPORTOVNI_DISCIPLINA" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_TRENER
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_TRENER" 
BEFORE INSERT ON TRENERI 
FOR EACH ROW 
 WHEN (NEW.trener_id IS NULL) BEGIN 
    :NEW.trener_id := seq_universal_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_TRENER" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_TRENINK
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_TRENINK" 
BEFORE INSERT ON TRENINKY 
FOR EACH ROW 
 WHEN (NEW.trenink_id IS NULL) BEGIN 
    :NEW.trenink_id := seq_trenink_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_TRENINK" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_TYM
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_TYM" 
BEFORE INSERT ON TYMY 
FOR EACH ROW 
 WHEN (NEW.tym_id IS NULL) BEGIN 
    :NEW.tym_id := seq_tym_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_TYM" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_TYPY_TRENINKU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_TYPY_TRENINKU" 
BEFORE INSERT ON TYPY_TRENINKU
FOR EACH ROW
 WHEN (NEW.typ_treninku_id IS NULL) BEGIN
    :NEW.typ_treninku_id := seq_typ_treninku_id.NEXTVAL;
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_TYPY_TRENINKU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_UZIVATEL
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_UZIVATEL" 
BEFORE INSERT ON UZIVATELE
FOR EACH ROW
 WHEN (NEW.uzivatel_id IS NULL) BEGIN
    :NEW.uzivatel_id := seq_uzivatel_id.NEXTVAL;
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_UZIVATEL" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_BEFORE_INSERT_ZAPAS
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_BEFORE_INSERT_ZAPAS" 
BEFORE INSERT ON ZAPASY 
FOR EACH ROW 
 WHEN (NEW.zapas_id IS NULL) BEGIN 
    :NEW.zapas_id := seq_zapas_id.NEXTVAL; 
END;

/
ALTER TRIGGER "ST72491"."TRG_BEFORE_INSERT_ZAPAS" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_CHECK_DATUM_NAROZENI_BEFORE_INSERT
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_CHECK_DATUM_NAROZENI_BEFORE_INSERT" 
    BEFORE INSERT OR UPDATE ON CLENOVE_KLUBU 
    FOR EACH ROW 
DECLARE
    v_dob DATE;
    v_let NUMBER;
BEGIN
    SELECT DATUM_NAROZENI 
    INTO v_dob 
    FROM OSOBY 
    WHERE OSOBA_ID = :NEW.CLEN_KLUBU_ID;

    v_let := TRUNC(MONTHS_BETWEEN(SYSDATE, v_dob) / 12);

    IF :NEW.TYM_ID IS NOT NULL AND v_let < 16 THEN
        RAISE_APPLICATION_ERROR(-20002, 'Člen týmu nesmí být mladší 16 let.');
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."TRG_CHECK_DATUM_NAROZENI_BEFORE_INSERT" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_CLEN_KLUBU_TYM_NULL
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_CLEN_KLUBU_TYM_NULL" 
BEFORE INSERT OR UPDATE ON CLENOVE_KLUBU
FOR EACH ROW
BEGIN
    IF :NEW.TYM_ID IS NOT NULL AND :NEW.TYM_ID <= 0 THEN
        :NEW.TYM_ID := NULL;
    END IF;
END;

/
ALTER TRIGGER "ST72491"."TRG_CLEN_KLUBU_TYM_NULL" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_CENY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_CENY" 
AFTER INSERT OR UPDATE OR DELETE ON CENY
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"CENA_ID": ' || :NEW.CENA_ID || ', ' ||
            '"CASTKA": ' || :NEW.CASTKA || ', ' ||
            '"TROFEJ_FLAG": ' || :NEW.TROFEJ_FLAG ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"CENA_ID": ' || :OLD.CENA_ID || ', ' ||
            '"CASTKA": ' || :OLD.CASTKA || ', ' ||
            '"TROFEJ_FLAG": ' || :OLD.TROFEJ_FLAG ||
            '}';

        v_nove :=
            '{' ||
            '"CENA_ID": ' || :NEW.CENA_ID || ', ' ||
            '"CASTKA": ' || :NEW.CASTKA || ', ' ||
            '"TROFEJ_FLAG": ' || :NEW.TROFEJ_FLAG ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"CENA_ID": ' || :OLD.CENA_ID || ', ' ||
            '"CASTKA": ' || :OLD.CASTKA || ', ' ||
            '"TROFEJ_FLAG": ' || :OLD.TROFEJ_FLAG ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'CENY',
        v_operace,
        SYSDATE,
        NVL(
        SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
        SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;
/
ALTER TRIGGER "ST72491"."TRG_HIST_CENY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_CLENOVE_KLUBU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_CLENOVE_KLUBU" 
AFTER INSERT OR UPDATE OR DELETE ON CLENOVE_KLUBU
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"CLEN_KLUBU_ID": ' || :NEW.CLEN_KLUBU_ID || ', ' ||
            '"DATUM_REGISTRACE": "' || TO_CHAR(:NEW.DATUM_REGISTRACE, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || NVL(TO_CHAR(:NEW.TYM_ID), 'null') || ', ' ||
            '"BODY": ' || :NEW.BODY ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"CLEN_KLUBU_ID": ' || :OLD.CLEN_KLUBU_ID || ', ' ||
            '"DATUM_REGISTRACE": "' || TO_CHAR(:OLD.DATUM_REGISTRACE, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || NVL(TO_CHAR(:OLD.TYM_ID), 'null') || ', ' ||
            '"BODY": ' || :OLD.BODY ||
            '}';

        v_nove :=
            '{' ||
            '"CLEN_KLUBU_ID": ' || :NEW.CLEN_KLUBU_ID || ', ' ||
            '"DATUM_REGISTRACE": "' || TO_CHAR(:NEW.DATUM_REGISTRACE, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || NVL(TO_CHAR(:NEW.TYM_ID), 'null') || ', ' ||
            '"BODY": ' || :NEW.BODY ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"CLEN_KLUBU_ID": ' || :OLD.CLEN_KLUBU_ID || ', ' ||
            '"DATUM_REGISTRACE": "' || TO_CHAR(:OLD.DATUM_REGISTRACE, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || NVL(TO_CHAR(:OLD.TYM_ID), 'null') || ', ' ||
            '"BODY": ' || :OLD.BODY ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'CLENOVE_KLUBU',
        v_operace,
        SYSDATE,
        NVL(
        SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
        SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;
/
ALTER TRIGGER "ST72491"."TRG_HIST_CLENOVE_KLUBU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_OSOBY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_OSOBY" 
AFTER INSERT OR UPDATE OR DELETE ON OSOBY
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"OSOBA_ID": ' || :NEW.OSOBA_ID || ', ' ||
            '"JMENO": "' || :NEW.JMENO || '", ' ||
            '"PRIJMENI": "' || :NEW.PRIJMENI || '", ' ||
            '"DATUM_NAROZENI": "' || TO_CHAR(:NEW.DATUM_NAROZENI, 'YYYY-MM-DD') || '", ' ||
            '"MAIL": "' || :NEW.MAIL || '", ' ||
            '"TYPOSOBY": "' || :NEW.TYPOSOBY || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"OSOBA_ID": ' || :OLD.OSOBA_ID || ', ' ||
            '"JMENO": "' || :OLD.JMENO || '", ' ||
            '"PRIJMENI": "' || :OLD.PRIJMENI || '", ' ||
            '"DATUM_NAROZENI": "' || TO_CHAR(:OLD.DATUM_NAROZENI, 'YYYY-MM-DD') || '", ' ||
            '"MAIL": "' || :OLD.MAIL || '", ' ||
            '"TYPOSOBY": "' || :OLD.TYPOSOBY || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID ||
            '}';

        v_nove :=
            '{' ||
            '"OSOBA_ID": ' || :NEW.OSOBA_ID || ', ' ||
            '"JMENO": "' || :NEW.JMENO || '", ' ||
            '"PRIJMENI": "' || :NEW.PRIJMENI || '", ' ||
            '"DATUM_NAROZENI": "' || TO_CHAR(:NEW.DATUM_NAROZENI, 'YYYY-MM-DD') || '", ' ||
            '"MAIL": "' || :NEW.MAIL || '", ' ||
            '"TYPOSOBY": "' || :NEW.TYPOSOBY || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"OSOBA_ID": ' || :OLD.OSOBA_ID || ', ' ||
            '"JMENO": "' || :OLD.JMENO || '", ' ||
            '"PRIJMENI": "' || :OLD.PRIJMENI || '", ' ||
            '"DATUM_NAROZENI": "' || TO_CHAR(:OLD.DATUM_NAROZENI, 'YYYY-MM-DD') || '", ' ||
            '"MAIL": "' || :OLD.MAIL || '", ' ||
            '"TYPOSOBY": "' || :OLD.TYPOSOBY || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'OSOBY',
        v_operace,
        SYSDATE,
        NVL(
        SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
        SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_OSOBY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_SOUTEZE
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_SOUTEZE" 
AFTER INSERT OR UPDATE OR DELETE ON SOUTEZE
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"SOUTEZ_ID": ' || :NEW.SOUTEZ_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '", ' ||
            '"CENA_ID": ' || :NEW.CENA_ID || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"SOUTEZ_ID": ' || :OLD.SOUTEZ_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '", ' ||
            '"CENA_ID": ' || :OLD.CENA_ID || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID ||
            '}';

        v_nove :=
            '{' ||
            '"SOUTEZ_ID": ' || :NEW.SOUTEZ_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '", ' ||
            '"CENA_ID": ' || :NEW.CENA_ID || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"SOUTEZ_ID": ' || :OLD.SOUTEZ_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '", ' ||
            '"CENA_ID": ' || :OLD.CENA_ID || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'SOUTEZE',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_SOUTEZE" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_SPONZORI
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_SPONZORI" 
AFTER INSERT OR UPDATE OR DELETE ON SPONZORI
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"SPONZOR_ID": ' || :NEW.SPONZOR_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '"' ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"SPONZOR_ID": ' || :OLD.SPONZOR_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '"' ||
            '}';

        v_nove :=
            '{' ||
            '"SPONZOR_ID": ' || :NEW.SPONZOR_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '"' ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"SPONZOR_ID": ' || :OLD.SPONZOR_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '"' ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'SPONZORI',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_SPONZORI" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_SPORTOVNI_DISCIPLINY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_SPORTOVNI_DISCIPLINY" 
AFTER INSERT OR UPDATE OR DELETE ON SPORTOVNI_DISCIPLINY
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '"' ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '"' ||
            '}';

        v_nove :=
            '{' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '"' ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '"' ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'SPORTOVNI_DISCIPLINY',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_SPORTOVNI_DISCIPLINY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_TRENERI
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_TRENERI" 
AFTER INSERT OR UPDATE OR DELETE ON TRENERI
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"TRENER_ID": ' || :NEW.TRENER_ID || ', ' ||
            '"ZKUSENOST": ' || :NEW.ZKUSENOST ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"TRENER_ID": ' || :OLD.TRENER_ID || ', ' ||
            '"ZKUSENOST": ' || :OLD.ZKUSENOST ||
            '}';

        v_nove :=
            '{' ||
            '"TRENER_ID": ' || :NEW.TRENER_ID || ', ' ||
            '"ZKUSENOST": ' || :NEW.ZKUSENOST ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"TRENER_ID": ' || :OLD.TRENER_ID || ', ' ||
            '"ZKUSENOST": ' || :OLD.ZKUSENOST ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'TRENERI',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_TRENERI" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_TRENINKY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_TRENINKY" 
AFTER INSERT OR UPDATE OR DELETE ON TRENINKY
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"TRENINK_ID": ' || :NEW.TRENINK_ID || ', ' ||
            '"TRENER_ID": ' || :NEW.TRENER_ID || ', ' ||
            '"DATUM": "' || TO_CHAR(:NEW.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"TYP_TRENINKU_ID": ' || :NEW.TYP_TRENINKU_ID ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"TRENINK_ID": ' || :OLD.TRENINK_ID || ', ' ||
            '"TRENER_ID": ' || :OLD.TRENER_ID || ', ' ||
            '"DATUM": "' || TO_CHAR(:OLD.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"TYP_TRENINKU_ID": ' || :OLD.TYP_TRENINKU_ID ||
            '}';

        v_nove :=
            '{' ||
            '"TRENINK_ID": ' || :NEW.TRENINK_ID || ', ' ||
            '"TRENER_ID": ' || :NEW.TRENER_ID || ', ' ||
            '"DATUM": "' || TO_CHAR(:NEW.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"TYP_TRENINKU_ID": ' || :NEW.TYP_TRENINKU_ID ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"TRENINK_ID": ' || :OLD.TRENINK_ID || ', ' ||
            '"TRENER_ID": ' || :OLD.TRENER_ID || ', ' ||
            '"DATUM": "' || TO_CHAR(:OLD.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"TYP_TRENINKU_ID": ' || :OLD.TYP_TRENINKU_ID ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'TRENINKY',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_TRENINKY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_TRENINKY_CLENU_KLUBU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_TRENINKY_CLENU_KLUBU" 
AFTER INSERT OR UPDATE OR DELETE ON TRENINKY_CLENU_KLUBU
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"TRENINK_ID": ' || :NEW.TRENINK_ID || ', ' ||
            '"CLEN_KLUBU_ID": ' || :NEW.CLEN_KLUBU_ID || ', ' ||
            '"BODY": ' || NVL(:NEW.BODY, 0) ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"TRENINK_ID": ' || :OLD.TRENINK_ID || ', ' ||
            '"CLEN_KLUBU_ID": ' || :OLD.CLEN_KLUBU_ID || ', ' ||
            '"BODY": ' || NVL(:OLD.BODY, 0) ||
            '}';

        v_nove :=
            '{' ||
            '"TRENINK_ID": ' || :NEW.TRENINK_ID || ', ' ||
            '"CLEN_KLUBU_ID": ' || :NEW.CLEN_KLUBU_ID || ', ' ||
            '"BODY": ' || NVL(:NEW.BODY, 0) ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"TRENINK_ID": ' || :OLD.TRENINK_ID || ', ' ||
            '"CLEN_KLUBU_ID": ' || :OLD.CLEN_KLUBU_ID || ', ' ||
            '"BODY": ' || NVL(:OLD.BODY, 0) ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'TRENINKY_CLENU_KLUBU',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_TRENINKY_CLENU_KLUBU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_TYMY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_TYMY" 
AFTER INSERT OR UPDATE OR DELETE ON TYMY
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"TYM_ID": ' || :NEW.TYM_ID || ', ' ||
            '"NAZEV_TYMU": "' || :NEW.NAZEV_TYMU || '", ' ||
            '"POCET_HRACU": ' || :NEW.POCET_HRACU || ', ' ||
            '"PLAT": ' || :NEW.PLAT || ', ' ||
            '"POCET_TROFEJU": ' || :NEW.POCET_TROFEJU || ', ' ||
            '"VYSE_ODMEN": ' || :NEW.VYSE_ODMEN || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"SPONZOR_ID": ' || NVL(TO_CHAR(:NEW.SPONZOR_ID), 'null') || ', ' ||
            '"TRENER_ID": ' || :NEW.TRENER_ID ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"TYM_ID": ' || :OLD.TYM_ID || ', ' ||
            '"NAZEV_TYMU": "' || :OLD.NAZEV_TYMU || '", ' ||
            '"POCET_HRACU": ' || :OLD.POCET_HRACU || ', ' ||
            '"PLAT": ' || :OLD.PLAT || ', ' ||
            '"POCET_TROFEJU": ' || :OLD.POCET_TROFEJU || ', ' ||
            '"VYSE_ODMEN": ' || :OLD.VYSE_ODMEN || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"SPONZOR_ID": ' || NVL(TO_CHAR(:OLD.SPONZOR_ID), 'null') || ', ' ||
            '"TRENER_ID": ' || :OLD.TRENER_ID ||
            '}';

        v_nove :=
            '{' ||
            '"TYM_ID": ' || :NEW.TYM_ID || ', ' ||
            '"NAZEV_TYMU": "' || :NEW.NAZEV_TYMU || '", ' ||
            '"POCET_HRACU": ' || :NEW.POCET_HRACU || ', ' ||
            '"PLAT": ' || :NEW.PLAT || ', ' ||
            '"POCET_TROFEJU": ' || :NEW.POCET_TROFEJU || ', ' ||
            '"VYSE_ODMEN": ' || :NEW.VYSE_ODMEN || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :NEW.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"SPONZOR_ID": ' || NVL(TO_CHAR(:NEW.SPONZOR_ID), 'null') || ', ' ||
            '"TRENER_ID": ' || :NEW.TRENER_ID ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"TYM_ID": ' || :OLD.TYM_ID || ', ' ||
            '"NAZEV_TYMU": "' || :OLD.NAZEV_TYMU || '", ' ||
            '"POCET_HRACU": ' || :OLD.POCET_HRACU || ', ' ||
            '"PLAT": ' || :OLD.PLAT || ', ' ||
            '"POCET_TROFEJU": ' || :OLD.POCET_TROFEJU || ', ' ||
            '"VYSE_ODMEN": ' || :OLD.VYSE_ODMEN || ', ' ||
            '"SPORTOVNI_DISCIPLINA_ID": ' || :OLD.SPORTOVNI_DISCIPLINA_ID || ', ' ||
            '"SPONZOR_ID": ' || NVL(TO_CHAR(:OLD.SPONZOR_ID), 'null') || ', ' ||
            '"TRENER_ID": ' || :OLD.TRENER_ID ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'TYMY',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_TYMY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_TYPY_TRENINKU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_TYPY_TRENINKU" 
AFTER INSERT OR UPDATE OR DELETE ON TYPY_TRENINKU
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"TYP_TRENINKU_ID": ' || :NEW.TYP_TRENINKU_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '"' ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"TYP_TRENINKU_ID": ' || :OLD.TYP_TRENINKU_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '"' ||
            '}';

        v_nove :=
            '{' ||
            '"TYP_TRENINKU_ID": ' || :NEW.TYP_TRENINKU_ID || ', ' ||
            '"NAZEV": "' || :NEW.NAZEV || '"' ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"TYP_TRENINKU_ID": ' || :OLD.TYP_TRENINKU_ID || ', ' ||
            '"NAZEV": "' || :OLD.NAZEV || '"' ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'TYPY_TRENINKU',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_TYPY_TRENINKU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_UZIVATELE
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_UZIVATELE" 
AFTER INSERT OR UPDATE OR DELETE ON UZIVATELE
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';

        v_nove :=
            '{' ||
            '"UZIVATEL_ID": ' || :NEW.UZIVATEL_ID || ', ' ||
            '"PRIHLASOVACI_JMENO": "' || :NEW.PRIHLASOVACI_JMENO || '", ' ||
            '"HASHOVANE_HESLO": "' || :NEW.HASHOVANE_HESLO || '", ' ||
            '"SALT_HESLO": "' || :NEW.SALT_HESLO || '", ' ||
            '"ROLE": "' || :NEW.ROLE || '", ' ||
            '"OSOBA_ID": ' || NVL(TO_CHAR(:NEW.OSOBA_ID), 'null') ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';

        v_stare :=
            '{' ||
            '"UZIVATEL_ID": ' || :OLD.UZIVATEL_ID || ', ' ||
            '"PRIHLASOVACI_JMENO": "' || :OLD.PRIHLASOVACI_JMENO || '", ' ||
            '"HASHOVANE_HESLO": "' || :OLD.HASHOVANE_HESLO || '", ' ||
            '"SALT_HESLO": "' || :OLD.SALT_HESLO || '", ' ||
            '"ROLE": "' || :OLD.ROLE || '", ' ||
            '"OSOBA_ID": ' || NVL(TO_CHAR(:OLD.OSOBA_ID), 'null') ||
            '}';

        v_nove :=
            '{' ||
            '"UZIVATEL_ID": ' || :NEW.UZIVATEL_ID || ', ' ||
            '"PRIHLASOVACI_JMENO": "' || :NEW.PRIHLASOVACI_JMENO || '", ' ||
            '"HASHOVANE_HESLO": "' || :NEW.HASHOVANE_HESLO || '", ' ||
            '"SALT_HESLO": "' || :NEW.SALT_HESLO || '", ' ||
            '"ROLE": "' || :NEW.ROLE || '", ' ||
            '"OSOBA_ID": ' || NVL(TO_CHAR(:NEW.OSOBA_ID), 'null') ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';

        v_stare :=
            '{' ||
            '"UZIVATEL_ID": ' || :OLD.UZIVATEL_ID || ', ' ||
            '"PRIHLASOVACI_JMENO": "' || :OLD.PRIHLASOVACI_JMENO || '", ' ||
            '"HASHOVANE_HESLO": "' || :OLD.HASHOVANE_HESLO || '", ' ||
            '"SALT_HESLO": "' || :OLD.SALT_HESLO || '", ' ||
            '"ROLE": "' || :OLD.ROLE || '", ' ||
            '"OSOBA_ID": ' || NVL(TO_CHAR(:OLD.OSOBA_ID), 'null') ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'UZIVATELE',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_UZIVATELE" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_VYSLEDKY_SOUTEZI
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_VYSLEDKY_SOUTEZI" 
AFTER INSERT OR UPDATE OR DELETE ON VYSLEDKY_SOUTEZI
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';
        v_nove :=
            '{' ||
            '"SOUTEZ_ID": ' || :NEW.SOUTEZ_ID || ', ' ||
            '"TYM_ID": ' || :NEW.TYM_ID || ', ' ||
            '"MISTO": ' || :NEW.MISTO ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';
        v_stare :=
            '{' ||
            '"SOUTEZ_ID": ' || :OLD.SOUTEZ_ID || ', ' ||
            '"TYM_ID": ' || :OLD.TYM_ID || ', ' ||
            '"MISTO": ' || :OLD.MISTO ||
            '}';
        v_nove :=
            '{' ||
            '"SOUTEZ_ID": ' || :NEW.SOUTEZ_ID || ', ' ||
            '"TYM_ID": ' || :NEW.TYM_ID || ', ' ||
            '"MISTO": ' || :NEW.MISTO ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';
        v_stare :=
            '{' ||
            '"SOUTEZ_ID": ' || :OLD.SOUTEZ_ID || ', ' ||
            '"TYM_ID": ' || :OLD.TYM_ID || ', ' ||
            '"MISTO": ' || :OLD.MISTO ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'VYSLEDKY_SOUTEZI',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_VYSLEDKY_SOUTEZI" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_VYSLEDKY_ZAPASU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_VYSLEDKY_ZAPASU" 
AFTER INSERT OR UPDATE OR DELETE ON VYSLEDKY_ZAPASU
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';
        v_nove :=
            '{' ||
            '"ZAPAS_ID": ' || :NEW.ZAPAS_ID || ', ' ||
            '"KONECNY_VYSLEDEK": "' || :NEW.KONECNY_VYSLEDEK || '", ' ||
            '"SKORE_TYM1": "' || NVL(:NEW.SKORE_TYM1,'null') || '", ' ||
            '"SKORE_TYM2": "' || NVL(:NEW.SKORE_TYM2,'null') || '"' ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';
        v_stare :=
            '{' ||
            '"ZAPAS_ID": ' || :OLD.ZAPAS_ID || ', ' ||
            '"KONECNY_VYSLEDEK": "' || :OLD.KONECNY_VYSLEDEK || '", ' ||
            '"SKORE_TYM1": "' || NVL(:OLD.SKORE_TYM1,'null') || '", ' ||
            '"SKORE_TYM2": "' || NVL(:OLD.SKORE_TYM2,'null') || '"' ||
            '}';
        v_nove :=
            '{' ||
            '"ZAPAS_ID": ' || :NEW.ZAPAS_ID || ', ' ||
            '"KONECNY_VYSLEDEK": "' || :NEW.KONECNY_VYSLEDEK || '", ' ||
            '"SKORE_TYM1": "' || NVL(:NEW.SKORE_TYM1,'null') || '", ' ||
            '"SKORE_TYM2": "' || NVL(:NEW.SKORE_TYM2,'null') || '"' ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';
        v_stare :=
            '{' ||
            '"ZAPAS_ID": ' || :OLD.ZAPAS_ID || ', ' ||
            '"KONECNY_VYSLEDEK": "' || :OLD.KONECNY_VYSLEDEK || '", ' ||
            '"SKORE_TYM1": "' || NVL(:OLD.SKORE_TYM1,'null') || '", ' ||
            '"SKORE_TYM2": "' || NVL(:OLD.SKORE_TYM2,'null') || '"' ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'VYSLEDKY_ZAPASU',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_VYSLEDKY_ZAPASU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger TRG_HIST_ZAPASY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."TRG_HIST_ZAPASY" 
AFTER INSERT OR UPDATE OR DELETE ON ZAPASY
FOR EACH ROW
DECLARE
    v_operace HISTORIE_ZMEN.OPERACE%TYPE;
    v_stare   CLOB;
    v_nove    CLOB;
BEGIN
    IF INSERTING THEN
        v_operace := 'INSERT';
        v_nove :=
            '{' ||
            '"ZAPAS_ID": ' || :NEW.ZAPAS_ID || ', ' ||
            '"SOUPER": "' || :NEW.SOUPER || '", ' ||
            '"DATUM": "' || TO_CHAR(:NEW.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || :NEW.TYM_ID || ', ' ||
            '"SOUTEZ_ID": ' || :NEW.SOUTEZ_ID ||
            '}';

    ELSIF UPDATING THEN
        v_operace := 'UPDATE';
        v_stare :=
            '{' ||
            '"ZAPAS_ID": ' || :OLD.ZAPAS_ID || ', ' ||
            '"SOUPER": "' || :OLD.SOUPER || '", ' ||
            '"DATUM": "' || TO_CHAR(:OLD.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || :OLD.TYM_ID || ', ' ||
            '"SOUTEZ_ID": ' || :OLD.SOUTEZ_ID ||
            '}';
        v_nove :=
            '{' ||
            '"ZAPAS_ID": ' || :NEW.ZAPAS_ID || ', ' ||
            '"SOUPER": "' || :NEW.SOUPER || '", ' ||
            '"DATUM": "' || TO_CHAR(:NEW.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || :NEW.TYM_ID || ', ' ||
            '"SOUTEZ_ID": ' || :NEW.SOUTEZ_ID ||
            '}';

    ELSIF DELETING THEN
        v_operace := 'DELETE';
        v_stare :=
            '{' ||
            '"ZAPAS_ID": ' || :OLD.ZAPAS_ID || ', ' ||
            '"SOUPER": "' || :OLD.SOUPER || '", ' ||
            '"DATUM": "' || TO_CHAR(:OLD.DATUM, 'YYYY-MM-DD') || '", ' ||
            '"TYM_ID": ' || :OLD.TYM_ID || ', ' ||
            '"SOUTEZ_ID": ' || :OLD.SOUTEZ_ID ||
            '}';
    END IF;

    INSERT INTO HISTORIE_ZMEN
    (
        TABULKA,
        OPERACE,
        DATUM,
        UZIVATEL,
        STARE_HODNOTY,
        NOVE_HODNOTY
    )
    VALUES
    (
        'ZAPASY',
        v_operace,
        SYSDATE,
        NVL(
            SYS_CONTEXT('USERENV','CLIENT_IDENTIFIER'),
            SYS_CONTEXT('USERENV','SESSION_USER')
        ),
        v_stare,
        v_nove
    );
END;

/
ALTER TRIGGER "ST72491"."TRG_HIST_ZAPASY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger UPDATE_CLEN_KLUBU_BODY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."UPDATE_CLEN_KLUBU_BODY" 
    AFTER INSERT OR UPDATE ON TRENINKY_CLENU_KLUBU 
    FOR EACH ROW 
BEGIN
    IF UPDATING THEN
        IF :OLD.BODY IS NOT NULL AND :NEW.BODY IS NOT NULL THEN
            UPDATE CLENOVE_KLUBU
            SET BODY = NVL(BODY, 0) - :OLD.BODY + :NEW.BODY
            WHERE CLEN_KLUBU_ID = :NEW.CLEN_KLUBU_ID;
        END IF;
    END IF;
    IF INSERTING THEN
        IF :NEW.BODY IS NOT NULL THEN
            UPDATE CLENOVE_KLUBU
            SET BODY = NVL(BODY, 0) + :NEW.BODY
            WHERE CLEN_KLUBU_ID = :NEW.CLEN_KLUBU_ID;
        END IF;
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."UPDATE_CLEN_KLUBU_BODY" ENABLE;
--------------------------------------------------------
--  DDL for Trigger UPDATE_POCET_HRACU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."UPDATE_POCET_HRACU" 
    AFTER UPDATE ON CLENOVE_KLUBU 
    FOR EACH ROW 
BEGIN
    IF :OLD.Tym_ID IS NULL AND :NEW.Tym_ID IS NOT NULL THEN
        UPDATE Tymy
        SET Pocet_Hracu = Pocet_Hracu + 1
        WHERE Tym_ID = :NEW.Tym_ID;
    ELSIF :OLD.Tym_ID IS NOT NULL AND :NEW.Tym_ID IS NULL THEN
        UPDATE Tymy
        SET Pocet_Hracu = Pocet_Hracu - 1
        WHERE Tym_ID = :OLD.Tym_ID;
    ELSIF :OLD.Tym_ID != :NEW.Tym_ID THEN
        UPDATE Tymy
        SET Pocet_Hracu = Pocet_Hracu - 1
        WHERE Tym_ID = :OLD.Tym_ID;

        UPDATE Tymy
        SET Pocet_Hracu = Pocet_Hracu + 1
        WHERE Tym_ID = :NEW.Tym_ID;
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."UPDATE_POCET_HRACU" ENABLE;
--------------------------------------------------------
--  DDL for Trigger UPDATE_TYM_POCET_TROFEJU_AFTER_INSERT
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."UPDATE_TYM_POCET_TROFEJU_AFTER_INSERT" 
    AFTER INSERT ON VYSLEDKY_SOUTEZI 
    FOR EACH ROW 
DECLARE
    v_team_id NUMBER;
    v_trofej_flag NUMBER(1);
BEGIN
    SELECT trofej_flag 
    INTO v_trofej_flag 
    FROM ceny 
    WHERE cena_id = (SELECT cena_id FROM souteze WHERE soutez_id = :NEW.soutez_id);
    IF v_trofej_flag = 1 AND :NEW.misto = 1 THEN
        v_team_id := :NEW.tym_id;
        UPDATE TYMY
        SET POCET_TROFEJU = POCET_TROFEJU + 1
        WHERE TYM_ID = v_team_id;
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."UPDATE_TYM_POCET_TROFEJU_AFTER_INSERT" ENABLE;
--------------------------------------------------------
--  DDL for Trigger ZVYSIT_PLAT_PO_TROFEJI
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."ZVYSIT_PLAT_PO_TROFEJI" 
    AFTER INSERT ON VYSLEDKY_SOUTEZI 
    FOR EACH ROW 
DECLARE
    v_trofej_flag NUMBER(1);
BEGIN
    SELECT trofej_flag 
    INTO v_trofej_flag 
    FROM ceny 
    WHERE cena_id = (SELECT cena_id FROM souteze WHERE soutez_id = :NEW.soutez_id);

    IF v_trofej_flag = 1 AND :NEW.misto = 1 THEN
        UPDATE TYMY
        SET PLAT = PLAT + 500
        WHERE TYM_ID = :NEW.TYM_ID;
    END IF;
END; 

/
ALTER TRIGGER "ST72491"."ZVYSIT_PLAT_PO_TROFEJI" ENABLE;
--------------------------------------------------------
--  DDL for Trigger ZVYSIT_POCET_HRACU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE TRIGGER "ST72491"."ZVYSIT_POCET_HRACU" 
    AFTER INSERT ON CLENOVE_KLUBU 
    FOR EACH ROW 
     WHEN ( NEW.Tym_ID IS NOT NULL ) BEGIN
    UPDATE Tymy
    SET Pocet_Hracu = Pocet_Hracu + 1
    WHERE Tym_ID = :NEW.Tym_ID;
END; 

/
ALTER TRIGGER "ST72491"."ZVYSIT_POCET_HRACU" ENABLE;
--------------------------------------------------------
--  DDL for Procedure ADD_CENA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."ADD_CENA" (
    p_castka      IN NUMBER,
    p_trofej_flag IN NUMBER
) AS
BEGIN
    INSERT INTO CENY(CASTKA, TROFEJ_FLAG)
    VALUES (p_castka, p_trofej_flag);
END;

/
--------------------------------------------------------
--  DDL for Procedure ADD_CLEN
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."ADD_CLEN" (
    p_osoba_id         IN NUMBER,
    p_datum_registrace  IN DATE,
    p_tym_id           IN NUMBER,
    p_body             IN NUMBER
) AS
BEGIN
    INSERT INTO CLENOVE_KLUBU(CLEN_KLUBU_ID, DATUM_REGISTRACE, TYM_ID, BODY)
    VALUES (p_osoba_id, p_datum_registrace, p_tym_id, p_body);
END;

/
--------------------------------------------------------
--  DDL for Procedure ADD_UZIVATEL
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."ADD_UZIVATEL" (
    p_login IN VARCHAR2,
    p_hash IN VARCHAR2,
    p_salt IN VARCHAR2,
    p_role IN VARCHAR2 DEFAULT 'NEOVERENY'
)
IS
BEGIN
    INSERT INTO UZIVATELE (PRIHLASOVACI_JMENO, HASHOVANE_HESLO, SALT_HESLO, ROLE)
    VALUES (p_login, p_hash, p_salt, p_role);
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_CENA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_CENA" (
    p_id IN NUMBER
) AS
BEGIN
    DELETE FROM CENY
    WHERE CENA_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_CLEN
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_CLEN" (
    p_osoba_id IN NUMBER
) AS
BEGIN
    DELETE FROM CLENOVE_KLUBU
    WHERE CLEN_KLUBU_ID = p_osoba_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_OSOBA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_OSOBA" (
    p_osoba_id IN OSOBY.OSOBA_ID%TYPE
) AS
BEGIN
    UPDATE OSOBY
    SET AKTIVNI = 0
    WHERE OSOBA_ID = p_osoba_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_SOUTEZ
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_SOUTEZ" (
    p_soutez_id IN SOUTEZE.SOUTEZ_ID%TYPE
) AS
BEGIN
    DELETE FROM SOUTEZE
    WHERE SOUTEZ_ID = p_soutez_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_SPONZOR
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_SPONZOR" (
    p_sponzor_id IN SPONZORI.SPONZOR_ID%TYPE
) AS
BEGIN
    DELETE FROM SPONZORI
    WHERE SPONZOR_ID = p_sponzor_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_SPORTOVNI_DISCIPLINA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_SPORTOVNI_DISCIPLINA" (
    p_id IN SPORTOVNI_DISCIPLINY.SPORTOVNI_DISCIPLINA_ID%TYPE
) AS
BEGIN
    DELETE FROM SPORTOVNI_DISCIPLINY
    WHERE SPORTOVNI_DISCIPLINA_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_TRENER
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_TRENER" (
    p_id IN TRENERI.TRENER_ID%TYPE
) AS
BEGIN
    DELETE FROM TRENERI
    WHERE TRENER_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_TRENINK
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_TRENINK" (
    p_trenink_id IN TRENINKY.TRENINK_ID%TYPE
) AS
BEGIN
    DELETE FROM TRENINKY
    WHERE TRENINK_ID = p_trenink_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_TRENINK_CLENU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_TRENINK_CLENU" (
    p_trenink_id IN TRENINKY_CLENU_KLUBU.TRENINK_ID%TYPE,
    p_clen_id    IN TRENINKY_CLENU_KLUBU.CLEN_KLUBU_ID%TYPE
) AS
BEGIN
    DELETE FROM TRENINKY_CLENU_KLUBU
    WHERE TRENINK_ID = p_trenink_id AND CLEN_KLUBU_ID = p_clen_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_TYM
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_TYM" (
    p_tym_id IN TYMY.TYM_ID%TYPE
) AS
BEGIN
    UPDATE TYMY
    SET AKTIVNI = 0
    WHERE TYM_ID = p_tym_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_TYP_TRENINKU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_TYP_TRENINKU" (
    p_id IN TYPY_TRENINKU.TYP_TRENINKU_ID%TYPE
) AS
BEGIN
    DELETE FROM TYPY_TRENINKU
    WHERE TYP_TRENINKU_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_UZIVATEL
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_UZIVATEL" (
    p_id IN NUMBER
)
IS
BEGIN
    DELETE FROM UZIVATELE
    WHERE UZIVATEL_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_VYSLEDEK_SOUTEZE
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_VYSLEDEK_SOUTEZE" (
    p_soutez_id IN VYSLEDKY_SOUTEZI.SOUTEZ_ID%TYPE,
    p_tym_id   IN VYSLEDKY_SOUTEZI.TYM_ID%TYPE
) AS
BEGIN
    DELETE FROM VYSLEDKY_SOUTEZI
    WHERE SOUTEZ_ID = p_soutez_id
      AND TYM_ID = p_tym_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_VYSLEDEK_ZAPASU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_VYSLEDEK_ZAPASU" (
    p_zapas_id IN VYSLEDKY_ZAPASU.ZAPAS_ID%TYPE
) AS
BEGIN
    DELETE FROM VYSLEDKY_ZAPASU WHERE ZAPAS_ID = p_zapas_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure DELETE_ZAPAS
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."DELETE_ZAPAS" (
    p_id IN ZAPASY.ZAPAS_ID%TYPE
) AS
BEGIN
    DELETE FROM ZAPASY WHERE ZAPAS_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETCLENOVEKLUBUZTYMU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETCLENOVEKLUBUZTYMU" 
(
    p_tym_id IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
    SELECT 
            ck.CLEN_KLUBU_ID,
            ck.DATUM_REGISTRACE,
            ck.TYM_ID,
            ck.BODY,
            o.JMENO,
            o.PRIJMENI,
            o.DATUM_NAROZENI,
            o.MAIL,
            o.SPORTOVNI_DISCIPLINA_ID 
    FROM CLENOVE_KLUBU ck
    JOIN TYMY t ON ck.TYM_ID = t.TYM_ID
    JOIN OSOBY o ON ck.CLEN_KLUBU_ID = o.OSOBA_ID
    WHERE t.TYM_ID = p_tym_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETCLENOVEPROTRENINK
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETCLENOVEPROTRENINK" 
(
    p_trenink_id IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
        SELECT 
            c.CLEN_KLUBU_ID,
            c.DATUM_REGISTRACE,
            c.TYM_ID,
            c.BODY,
            o.JMENO,
            o.PRIJMENI,
            o.DATUM_NAROZENI,
            o.MAIL,
            o.SPORTOVNI_DISCIPLINA_ID
        FROM CLENOVE_KLUBU c
        JOIN OSOBY o ON o.OSOBA_ID = c.CLEN_KLUBU_ID
        JOIN TRENINKY_CLENU_KLUBU tck ON tck.CLEN_KLUBU_ID = c.CLEN_KLUBU_ID
        WHERE tck.TRENINK_ID = p_trenink_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETSOUTEZNIZAPASY
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETSOUTEZNIZAPASY" 
(
    p_soutez_id IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
    SELECT 
            ZAPAS_ID,
            SOUPER,
            DATUM,
            TYM_ID,
            SOUTEZ_ID
    FROM ZAPASY WHERE SOUTEZ_ID = p_soutez_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETTRENINKYFORCLEN
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETTRENINKYFORCLEN" (
    p_clen_id IN NUMBER,
    p_cursor  OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
        SELECT t.TRENINK_ID,
               t.DATUM,
               t.TYP_TRENINKU_ID,
               t.SPORTOVNI_DISCIPLINA_ID,
               t.TRENER_ID
        FROM TRENINKY t
        JOIN TRENINKY_CLENU_KLUBU tc
             ON tc.TRENINK_ID = t.TRENINK_ID
        WHERE tc.CLEN_KLUBU_ID = p_clen_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETTRENINKYFORCLENKLUBU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETTRENINKYFORCLENKLUBU" (
    p_clen_id IN number,
    p_cursor OUT SYS_REFCURSOR
)
AS
BEGIN
    OPEN p_cursor FOR
    SELECT TRENINK_ID,
    CLEN_KLUBU_ID,
    BODY
        FROM TRENINKY_CLENU_KLUBU
    WHERE CLEN_KLUBU_ID = p_clen_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETTRENINKYFORTRENER
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETTRENINKYFORTRENER" (
    p_trener_id IN NUMBER,
    p_cursor    OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
        SELECT t.TRENINK_ID,
               t.DATUM,
               t.TYP_TRENINKU_ID,
               t.SPORTOVNI_DISCIPLINA_ID,
               t.TRENER_ID
        FROM TRENINKY t
        WHERE t.TRENER_ID = p_trener_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETVYSLEDKYSOUTEZI
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETVYSLEDKYSOUTEZI" 
(
    p_soutez_id IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
    SELECT SOUTEZ_ID, TYM_ID, MISTO FROM VYSLEDKY_SOUTEZI
    WHERE SOUTEZ_ID = p_soutez_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure GETZAPASYTYMU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."GETZAPASYTYMU" 
(
    p_tym_id IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
    SELECT 
            ZAPAS_ID,
            SOUPER,
            DATUM,
            TYM_ID,
            SOUTEZ_ID
    FROM ZAPASY WHERE TYM_ID = p_tym_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_OSOBA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_OSOBA" (
    p_jmeno                 IN OSOBY.JMENO%TYPE,
    p_prijmeni              IN OSOBY.PRIJMENI%TYPE,
    p_datum_narozeni        IN OSOBY.DATUM_NAROZENI%TYPE,
    p_mail                  IN OSOBY.MAIL%TYPE,
    p_typosoby              IN OSOBY.TYPOSOBY%TYPE,
    p_sportovni_disciplina  IN OSOBY.SPORTOVNI_DISCIPLINA_ID%TYPE
) AS
BEGIN
    INSERT INTO OSOBY (JMENO, PRIJMENI, DATUM_NAROZENI, MAIL, TYPOSOBY, SPORTOVNI_DISCIPLINA_ID)
    VALUES (p_jmeno, p_prijmeni, p_datum_narozeni, p_mail, p_typosoby, p_sportovni_disciplina);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_SOUTEZ
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_SOUTEZ" (
    p_nazev               IN SOUTEZE.NAZEV%TYPE,
    p_cena_id             IN SOUTEZE.CENA_ID%TYPE,
    p_disciplina_id       IN SOUTEZE.SPORTOVNI_DISCIPLINA_ID%TYPE
) AS
BEGIN
    INSERT INTO SOUTEZE (NAZEV, CENA_ID, SPORTOVNI_DISCIPLINA_ID)
    VALUES (p_nazev, p_cena_id, p_disciplina_id);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_SPONZOR
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_SPONZOR" (
    p_nazev IN SPONZORI.NAZEV%TYPE
) AS
BEGIN
    INSERT INTO SPONZORI (NAZEV)
    VALUES (p_nazev);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_SPORTOVNI_DISCIPLINA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_SPORTOVNI_DISCIPLINA" (
    p_nazev IN SPORTOVNI_DISCIPLINY.NAZEV%TYPE
) AS
BEGIN
    INSERT INTO SPORTOVNI_DISCIPLINY (NAZEV)
    VALUES (p_nazev);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_TRENER
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_TRENER" (
    p_id         IN TRENERI.TRENER_ID%TYPE,
    p_zkusenost  IN TRENERI.ZKUSENOST%TYPE
) AS
BEGIN
    INSERT INTO TRENERI (TRENER_ID, ZKUSENOST)
    VALUES (p_id, p_zkusenost);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_TRENINK
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_TRENINK" (
    p_trener_id        IN TRENINKY.TRENER_ID%TYPE,
    p_datum            IN TRENINKY.DATUM%TYPE,
    p_disciplina_id    IN TRENINKY.SPORTOVNI_DISCIPLINA_ID%TYPE,
    p_typ_treninku_id  IN TRENINKY.TYP_TRENINKU_ID%TYPE
) AS
BEGIN
    INSERT INTO TRENINKY (TRENER_ID, DATUM, SPORTOVNI_DISCIPLINA_ID, TYP_TRENINKU_ID)
    VALUES (p_trener_id, p_datum, p_disciplina_id, p_typ_treninku_id);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_TRENINK_CLENU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_TRENINK_CLENU" (
    p_trenink_id IN TRENINKY_CLENU_KLUBU.TRENINK_ID%TYPE,
    p_clen_id    IN TRENINKY_CLENU_KLUBU.CLEN_KLUBU_ID%TYPE,
    p_body       IN TRENINKY_CLENU_KLUBU.BODY%TYPE
) AS
BEGIN
    INSERT INTO TRENINKY_CLENU_KLUBU (TRENINK_ID, CLEN_KLUBU_ID, BODY)
    VALUES (p_trenink_id, p_clen_id, p_body);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_TYM
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_TYM" (
    p_nazev_tymu             IN TYMY.NAZEV_TYMU%TYPE,
    p_pocet_hracu            IN TYMY.POCET_HRACU%TYPE,
    p_plat                   IN TYMY.PLAT%TYPE,
    p_pocet_trofeju          IN TYMY.POCET_TROFEJU%TYPE,
    p_vyse_odmen             IN TYMY.VYSE_ODMEN%TYPE,
    p_sportovni_disciplina_id IN TYMY.SPORTOVNI_DISCIPLINA_ID%TYPE,
    p_sponzor_id             IN TYMY.SPONZOR_ID%TYPE,
    p_trener_id              IN TYMY.TRENER_ID%TYPE
) AS
BEGIN
    INSERT INTO TYMY (NAZEV_TYMU, POCET_HRACU, PLAT, POCET_TROFEJU, VYSE_ODMEN, SPORTOVNI_DISCIPLINA_ID, SPONZOR_ID, TRENER_ID)
    VALUES (p_nazev_tymu, p_pocet_hracu, p_plat, p_pocet_trofeju, p_vyse_odmen, p_sportovni_disciplina_id, p_sponzor_id, p_trener_id);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_TYP_TRENINKU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_TYP_TRENINKU" (
    p_nazev IN TYPY_TRENINKU.NAZEV%TYPE
) AS
BEGIN
    INSERT INTO TYPY_TRENINKU (NAZEV)
    VALUES (p_nazev);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_VYSLEDEK_SOUTEZE
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_VYSLEDEK_SOUTEZE" (
    p_soutez_id IN VYSLEDKY_SOUTEZI.SOUTEZ_ID%TYPE,
    p_tym_id   IN VYSLEDKY_SOUTEZI.TYM_ID%TYPE,
    p_misto    IN VYSLEDKY_SOUTEZI.MISTO%TYPE
) AS
BEGIN
    INSERT INTO VYSLEDKY_SOUTEZI (SOUTEZ_ID, TYM_ID, MISTO)
    VALUES (p_soutez_id, p_tym_id, p_misto);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_VYSLEDEK_ZAPASU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_VYSLEDEK_ZAPASU" (
    p_zapas_id IN VYSLEDKY_ZAPASU.ZAPAS_ID%TYPE,
    p_konecny_vysledek IN VYSLEDKY_ZAPASU.KONECNY_VYSLEDEK%TYPE,
    p_skore_tym1 IN VYSLEDKY_ZAPASU.SKORE_TYM1%TYPE,
    p_skore_tym2 IN VYSLEDKY_ZAPASU.SKORE_TYM2%TYPE
) AS
BEGIN
    INSERT INTO VYSLEDKY_ZAPASU (ZAPAS_ID, KONECNY_VYSLEDEK, SKORE_TYM1, SKORE_TYM2)
    VALUES (p_zapas_id, p_konecny_vysledek, p_skore_tym1, p_skore_tym2);
END;

/
--------------------------------------------------------
--  DDL for Procedure INSERT_ZAPAS
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."INSERT_ZAPAS" (
    p_souper IN ZAPASY.SOUPER%TYPE,
    p_datum IN ZAPASY.DATUM%TYPE,
    p_tym_id IN ZAPASY.TYM_ID%TYPE,
    p_soutez_id IN ZAPASY.SOUTEZ_ID%TYPE
) AS
BEGIN
    INSERT INTO ZAPASY (SOUPER, DATUM, TYM_ID, SOUTEZ_ID)
    VALUES (p_souper, p_datum, p_tym_id, p_soutez_id);
END;

/
--------------------------------------------------------
--  DDL for Procedure PR_GENEROVAT_ROZPIS_ZAPASU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."PR_GENEROVAT_ROZPIS_ZAPASU" (
    p_soutez_id     IN NUMBER,
    p_prvni_datum   IN DATE,
    p_interval_dny  IN NUMBER,
    p_vytvoreno     OUT NUMBER
)
IS
    v_soutez_disc  NUMBER;
    v_datum        DATE := p_prvni_datum;
    v_existuje     NUMBER;
    v_uzivatel     VARCHAR2(100);
BEGIN
    p_vytvoreno := 0;
    v_uzivatel := NVL(SYS_CONTEXT('USERENV', 'CLIENT_IDENTIFIER'), USER);

    SELECT SPORTOVNI_DISCIPLINA_ID INTO v_soutez_disc FROM SOUTEZE WHERE SOUTEZ_ID = p_soutez_id;

    FOR t1 IN (
        SELECT TYM_ID, NAZEV_TYMU
        FROM TYMY
        WHERE SPORTOVNI_DISCIPLINA_ID = v_soutez_disc
        ORDER BY TYM_ID
    ) LOOP
        FOR t2 IN (
            SELECT TYM_ID, NAZEV_TYMU
            FROM TYMY
            WHERE SPORTOVNI_DISCIPLINA_ID = v_soutez_disc
              AND TYM_ID > t1.TYM_ID
            ORDER BY TYM_ID
        ) LOOP
            SELECT COUNT(*)
            INTO v_existuje
            FROM ZAPASY
            WHERE SOUTEZ_ID = p_soutez_id
              AND TYM_ID = t1.TYM_ID
              AND SOUPER = t2.NAZEV_TYMU;

            IF v_existuje = 0 THEN
                INSERT INTO ZAPASY (SOUPER, DATUM, TYM_ID, SOUTEZ_ID)
                VALUES (t2.NAZEV_TYMU, v_datum, t1.TYM_ID, p_soutez_id);

                p_vytvoreno := p_vytvoreno + 1;
                v_datum := v_datum + GREATEST(1, NVL(p_interval_dny, 7));
            END IF;
        END LOOP;
    END LOOP;

    INSERT INTO HISTORIE_ZMEN (TABULKA, OPERACE, DATUM, UZIVATEL, STARE_HODNOTY, NOVE_HODNOTY)
    VALUES (
        'ZAPASY',
        'BATCH_ROZPIS',
        SYSDATE,
        v_uzivatel,
        'SOUTEZ_ID=' || p_soutez_id,
        'Vygenerováno zápasů: ' || p_vytvoreno
    );
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        RAISE_APPLICATION_ERROR(-20006, 'Soutěž nebyla nalezena.');
END PR_GENEROVAT_ROZPIS_ZAPASU;

/
--------------------------------------------------------
--  DDL for Procedure PR_HROMADNA_REGISTRACE_NA_TRENINK
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."PR_HROMADNA_REGISTRACE_NA_TRENINK" (
    p_trenink_id   IN NUMBER,
    p_tym_id       IN NUMBER,
    p_vychozi_body IN NUMBER,
    p_zapsano      OUT NUMBER
)
IS
    v_trenink_disc NUMBER;
    v_tym_disc     NUMBER;
    v_uzivatel     VARCHAR2(100);
BEGIN
    p_zapsano := 0;
    v_uzivatel := NVL(SYS_CONTEXT('USERENV', 'CLIENT_IDENTIFIER'), USER);

    SELECT SPORTOVNI_DISCIPLINA_ID INTO v_trenink_disc FROM TRENINKY WHERE TRENINK_ID = p_trenink_id;
    SELECT SPORTOVNI_DISCIPLINA_ID INTO v_tym_disc FROM TYMY WHERE TYM_ID = p_tym_id;

    IF v_trenink_disc <> v_tym_disc THEN
        RAISE_APPLICATION_ERROR(-20004, 'Disciplína týmu se neshoduje s disciplínou tréninku.');
    END IF;

    FOR rec IN (
        SELECT ck.CLEN_KLUBU_ID
        FROM CLENOVE_KLUBU ck
        WHERE ck.TYM_ID = p_tym_id
          AND NOT EXISTS (
              SELECT 1
              FROM TRENINKY_CLENU_KLUBU tc
              WHERE tc.TRENINK_ID = p_trenink_id
                AND tc.CLEN_KLUBU_ID = ck.CLEN_KLUBU_ID
          )
    ) LOOP
        INSERT INTO TRENINKY_CLENU_KLUBU (TRENINK_ID, CLEN_KLUBU_ID, BODY)
        VALUES (p_trenink_id, rec.CLEN_KLUBU_ID, p_vychozi_body);

        UPDATE CLENOVE_KLUBU
        SET BODY = NVL(BODY, 0) + p_vychozi_body
        WHERE CLEN_KLUBU_ID = rec.CLEN_KLUBU_ID;

        p_zapsano := p_zapsano + 1;
    END LOOP;

    INSERT INTO HISTORIE_ZMEN (TABULKA, OPERACE, DATUM, UZIVATEL, STARE_HODNOTY, NOVE_HODNOTY)
    VALUES (
        'TRENINKY_CLENU',
        'BATCH_REGISTRACE',
        SYSDATE,
        v_uzivatel,
        'TRENINK_ID=' || p_trenink_id || ', TYM_ID=' || p_tym_id,
        'Zapsáno hráčů: ' || p_zapsano || ', body: ' || p_vychozi_body
    );
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        RAISE_APPLICATION_ERROR(-20005, 'Trénink nebo tým nebyl nalezen.');
END PR_HROMADNA_REGISTRACE_NA_TRENINK;

/
--------------------------------------------------------
--  DDL for Procedure PR_PREPOCET_BONUSU_ZA_OBDOBI
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."PR_PREPOCET_BONUSU_ZA_OBDOBI" (
    p_datum_od      IN DATE,
    p_datum_do      IN DATE,
    p_min_treninku  IN NUMBER,
    p_aktualizovano OUT NUMBER
)
IS
    v_bonus     NUMBER;
    v_uzivatel  VARCHAR2(100);
BEGIN
    p_aktualizovano := 0;
    v_uzivatel := NVL(SYS_CONTEXT('USERENV', 'CLIENT_IDENTIFIER'), USER);

    IF p_datum_od > p_datum_do THEN
        RAISE_APPLICATION_ERROR(-20001, 'Počáteční datum nesmí být větší než koncové datum.');
    END IF;

    FOR rec IN (
        SELECT
            tc.CLEN_KLUBU_ID,
            COUNT(*) AS POCET_TRENINKU
        FROM TRENINKY_CLENU_KLUBU tc
        JOIN TRENINKY tr ON tr.TRENINK_ID = tc.TRENINK_ID
        WHERE tr.DATUM BETWEEN p_datum_od AND p_datum_do
        GROUP BY tc.CLEN_KLUBU_ID
        HAVING COUNT(*) >= p_min_treninku
    ) LOOP
        v_bonus := 10 + (rec.POCET_TRENINKU - p_min_treninku) * 5;

        UPDATE CLENOVE_KLUBU
        SET BODY = NVL(BODY, 0) + v_bonus
        WHERE CLEN_KLUBU_ID = rec.CLEN_KLUBU_ID;

        p_aktualizovano := p_aktualizovano + SQL%ROWCOUNT;
    END LOOP;

    INSERT INTO HISTORIE_ZMEN (TABULKA, OPERACE, DATUM, UZIVATEL, STARE_HODNOTY, NOVE_HODNOTY)
    VALUES (
        'CLENOVE_KLUBU',
        'BATCH_BONUS',
        SYSDATE,
        v_uzivatel,
        'Období: ' || TO_CHAR(p_datum_od, 'DD.MM.YYYY') || ' - ' || TO_CHAR(p_datum_do, 'DD.MM.YYYY'),
        'Aktualizováno členů: ' || p_aktualizovano || ', min. tréninků: ' || p_min_treninku
    );
END PR_PREPOCET_BONUSU_ZA_OBDOBI;

/
--------------------------------------------------------
--  DDL for Procedure PR_PRESTUP_HRACE
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."PR_PRESTUP_HRACE" (
    p_clen_id     IN NUMBER,
    p_novy_tym_id IN NUMBER,
    p_vysledek    OUT VARCHAR2
)
IS
    v_stary_tym_id      NUMBER;
    v_hrac_disciplina   NUMBER;
    v_tym_disciplina    NUMBER;
    v_uzivatel          VARCHAR2(100);
BEGIN
    v_uzivatel := NVL(SYS_CONTEXT('USERENV', 'CLIENT_IDENTIFIER'), USER);

    SELECT ck.TYM_ID, o.SPORTOVNI_DISCIPLINA_ID
    INTO v_stary_tym_id, v_hrac_disciplina
    FROM CLENOVE_KLUBU ck
    JOIN OSOBY o ON o.OSOBA_ID = ck.CLEN_KLUBU_ID
    WHERE ck.CLEN_KLUBU_ID = p_clen_id;

    SELECT SPORTOVNI_DISCIPLINA_ID
    INTO v_tym_disciplina
    FROM TYMY
    WHERE TYM_ID = p_novy_tym_id;

    IF v_hrac_disciplina <> v_tym_disciplina THEN
        RAISE_APPLICATION_ERROR(-20002, 'Disciplína hráče se neshoduje s disciplínou cílového týmu.');
    END IF;

    IF v_stary_tym_id = p_novy_tym_id THEN
        p_vysledek := 'Hráč je již členem vybraného týmu.';
        RETURN;
    END IF;

    IF v_stary_tym_id IS NOT NULL THEN
        UPDATE TYMY
        SET POCET_HRACU = GREATEST(0, POCET_HRACU - 1)
        WHERE TYM_ID = v_stary_tym_id;
    END IF;

    UPDATE TYMY
    SET POCET_HRACU = POCET_HRACU + 1
    WHERE TYM_ID = p_novy_tym_id;

    UPDATE CLENOVE_KLUBU
    SET TYM_ID = p_novy_tym_id
    WHERE CLEN_KLUBU_ID = p_clen_id;

    INSERT INTO HISTORIE_ZMEN (TABULKA, OPERACE, DATUM, UZIVATEL, STARE_HODNOTY, NOVE_HODNOTY)
    VALUES (
        'CLENOVE_KLUBU',
        'PRESTUP',
        SYSDATE,
        v_uzivatel,
        'CLEN_ID=' || p_clen_id || ', TYM_ID=' || NVL(TO_CHAR(v_stary_tym_id), 'NULL'),
        'CLEN_ID=' || p_clen_id || ', TYM_ID=' || p_novy_tym_id
    );

    p_vysledek := 'Přestup hráče úspěšně proveden.';
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        RAISE_APPLICATION_ERROR(-20003, 'Hráč nebo cílový tým nebyl nalezen.');
END PR_PRESTUP_HRACE;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_CENA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_CENA" (
    p_id          IN NUMBER,
    p_castka      IN NUMBER,
    p_trofej_flag IN NUMBER
) AS
BEGIN
    UPDATE CENY
    SET CASTKA = p_castka,
        TROFEJ_FLAG = p_trofej_flag
    WHERE CENA_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_CLEN
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_CLEN" (
    p_osoba_id         IN NUMBER,
    p_datum_registrace  IN DATE,
    p_tym_id           IN NUMBER,
    p_body             IN NUMBER
) AS
BEGIN
    UPDATE CLENOVE_KLUBU
    SET DATUM_REGISTRACE = p_datum_registrace,
        TYM_ID = p_tym_id,
        BODY = p_body
    WHERE CLEN_KLUBU_ID = p_osoba_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_OSOBA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_OSOBA" (
    p_osoba_id             IN OSOBY.OSOBA_ID%TYPE,
    p_jmeno                 IN OSOBY.JMENO%TYPE,
    p_prijmeni              IN OSOBY.PRIJMENI%TYPE,
    p_datum_narozeni        IN OSOBY.DATUM_NAROZENI%TYPE,
    p_mail                  IN OSOBY.MAIL%TYPE,
    p_typosoby              IN OSOBY.TYPOSOBY%TYPE,
    p_sportovni_disciplina  IN OSOBY.SPORTOVNI_DISCIPLINA_ID%TYPE
) AS
BEGIN
    UPDATE OSOBY
    SET JMENO = p_jmeno,
        PRIJMENI = p_prijmeni,
        DATUM_NAROZENI = p_datum_narozeni,
        MAIL = p_mail,
        TYPOSOBY = p_typosoby,
        SPORTOVNI_DISCIPLINA_ID = p_sportovni_disciplina
    WHERE OSOBA_ID = p_osoba_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_SOUTEZ
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_SOUTEZ" (
    p_soutez_id           IN SOUTEZE.SOUTEZ_ID%TYPE,
    p_nazev               IN SOUTEZE.NAZEV%TYPE,
    p_cena_id             IN SOUTEZE.CENA_ID%TYPE,
    p_disciplina_id       IN SOUTEZE.SPORTOVNI_DISCIPLINA_ID%TYPE
) AS
BEGIN
    UPDATE SOUTEZE
    SET NAZEV = p_nazev,
        CENA_ID = p_cena_id,
        SPORTOVNI_DISCIPLINA_ID = p_disciplina_id
    WHERE SOUTEZ_ID = p_soutez_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_SPONZOR
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_SPONZOR" (
    p_sponzor_id IN SPONZORI.SPONZOR_ID%TYPE,
    p_nazev      IN SPONZORI.NAZEV%TYPE
) AS
BEGIN
    UPDATE SPONZORI
    SET NAZEV = p_nazev
    WHERE SPONZOR_ID = p_sponzor_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_SPORTOVNI_DISCIPLINA
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_SPORTOVNI_DISCIPLINA" (
    p_id   IN SPORTOVNI_DISCIPLINY.SPORTOVNI_DISCIPLINA_ID%TYPE,
    p_nazev IN SPORTOVNI_DISCIPLINY.NAZEV%TYPE
) AS
BEGIN
    UPDATE SPORTOVNI_DISCIPLINY
    SET NAZEV = p_nazev
    WHERE SPORTOVNI_DISCIPLINA_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_TRENER
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_TRENER" (
    p_id         IN TRENERI.TRENER_ID%TYPE,
    p_zkusenost  IN TRENERI.ZKUSENOST%TYPE
) AS
BEGIN
    UPDATE TRENERI
    SET ZKUSENOST = p_zkusenost
    WHERE TRENER_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_TRENINK
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_TRENINK" (
    p_trenink_id       IN TRENINKY.TRENINK_ID%TYPE,
    p_trener_id        IN TRENINKY.TRENER_ID%TYPE,
    p_datum            IN TRENINKY.DATUM%TYPE,
    p_disciplina_id    IN TRENINKY.SPORTOVNI_DISCIPLINA_ID%TYPE,
    p_typ_treninku_id  IN TRENINKY.TYP_TRENINKU_ID%TYPE
) AS
BEGIN
    UPDATE TRENINKY
    SET TRENER_ID = p_trener_id,
        DATUM = p_datum,
        SPORTOVNI_DISCIPLINA_ID = p_disciplina_id,
        TYP_TRENINKU_ID = p_typ_treninku_id
    WHERE TRENINK_ID = p_trenink_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_TRENINK_CLENU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_TRENINK_CLENU" (
    p_trenink_id IN TRENINKY_CLENU_KLUBU.TRENINK_ID%TYPE,
    p_clen_id    IN TRENINKY_CLENU_KLUBU.CLEN_KLUBU_ID%TYPE,
    p_body       IN TRENINKY_CLENU_KLUBU.BODY%TYPE
) AS
BEGIN
    UPDATE TRENINKY_CLENU_KLUBU
    SET BODY = p_body
    WHERE TRENINK_ID = p_trenink_id AND CLEN_KLUBU_ID = p_clen_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_TYM
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_TYM" (
    p_tym_id                 IN TYMY.TYM_ID%TYPE,
    p_nazev_tymu             IN TYMY.NAZEV_TYMU%TYPE,
    p_pocet_hracu            IN TYMY.POCET_HRACU%TYPE,
    p_plat                   IN TYMY.PLAT%TYPE,
    p_pocet_trofeju          IN TYMY.POCET_TROFEJU%TYPE,
    p_vyse_odmen             IN TYMY.VYSE_ODMEN%TYPE,
    p_sportovni_disciplina_id IN TYMY.SPORTOVNI_DISCIPLINA_ID%TYPE,
    p_sponzor_id             IN TYMY.SPONZOR_ID%TYPE,
    p_trener_id              IN TYMY.TRENER_ID%TYPE
) AS
BEGIN
    UPDATE TYMY
    SET NAZEV_TYMU = p_nazev_tymu,
        POCET_HRACU = p_pocet_hracu,
        PLAT = p_plat,
        POCET_TROFEJU = p_pocet_trofeju,
        VYSE_ODMEN = p_vyse_odmen,
        SPORTOVNI_DISCIPLINA_ID = p_sportovni_disciplina_id,
        SPONZOR_ID = p_sponzor_id,
        TRENER_ID = p_trener_id
    WHERE TYM_ID = p_tym_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_TYP_TRENINKU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_TYP_TRENINKU" (
    p_id   IN TYPY_TRENINKU.TYP_TRENINKU_ID%TYPE,
    p_nazev IN TYPY_TRENINKU.NAZEV%TYPE
) AS
BEGIN
    UPDATE TYPY_TRENINKU
    SET NAZEV = p_nazev
    WHERE TYP_TRENINKU_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_UZIVATEL
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_UZIVATEL" (
    p_id        IN NUMBER,
    p_login     IN VARCHAR2,
    p_hash      IN VARCHAR2,
    p_salt      IN VARCHAR2,
    p_role      IN VARCHAR2,
    p_osoba_id  IN NUMBER
)
IS
BEGIN
    UPDATE UZIVATELE
    SET PRIHLASOVACI_JMENO = p_login,
        HASHOVANE_HESLO   = p_hash,
        SALT_HESLO        = p_salt,
        ROLE              = p_role,
        OSOBA_ID          = p_osoba_id
    WHERE UZIVATEL_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_VYSLEDEK_SOUTEZE
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_VYSLEDEK_SOUTEZE" (
    p_soutez_id IN VYSLEDKY_SOUTEZI.SOUTEZ_ID%TYPE,
    p_tym_id   IN VYSLEDKY_SOUTEZI.TYM_ID%TYPE,
    p_misto    IN VYSLEDKY_SOUTEZI.MISTO%TYPE
) AS
BEGIN
    UPDATE VYSLEDKY_SOUTEZI
    SET MISTO = p_misto
    WHERE SOUTEZ_ID = p_soutez_id
      AND TYM_ID = p_tym_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_VYSLEDEK_ZAPASU
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_VYSLEDEK_ZAPASU" (
    p_zapas_id IN VYSLEDKY_ZAPASU.ZAPAS_ID%TYPE,
    p_konecny_vysledek IN VYSLEDKY_ZAPASU.KONECNY_VYSLEDEK%TYPE,
    p_skore_tym1 IN VYSLEDKY_ZAPASU.SKORE_TYM1%TYPE,
    p_skore_tym2 IN VYSLEDKY_ZAPASU.SKORE_TYM2%TYPE
) AS
BEGIN
    UPDATE VYSLEDKY_ZAPASU
    SET KONECNY_VYSLEDEK = p_konecny_vysledek,
        SKORE_TYM1 = p_skore_tym1,
        SKORE_TYM2 = p_skore_tym2
    WHERE ZAPAS_ID = p_zapas_id;
END;

/
--------------------------------------------------------
--  DDL for Procedure UPDATE_ZAPAS
--------------------------------------------------------
set define off;

  CREATE OR REPLACE EDITIONABLE PROCEDURE "ST72491"."UPDATE_ZAPAS" (
    p_id IN ZAPASY.ZAPAS_ID%TYPE,
    p_souper IN ZAPASY.SOUPER%TYPE,
    p_datum IN ZAPASY.DATUM%TYPE,
    p_tym_id IN ZAPASY.TYM_ID%TYPE,
    p_soutez_id IN ZAPASY.SOUTEZ_ID%TYPE
) AS
BEGIN
    UPDATE ZAPASY
    SET SOUPER = p_souper,
        DATUM = p_datum,
        TYM_ID = p_tym_id,
        SOUTEZ_ID = p_soutez_id
    WHERE ZAPAS_ID = p_id;
END;

/
--------------------------------------------------------
--  DDL for Function FN_DOPORUCENE_TRENINKY
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE FUNCTION "ST72491"."FN_DOPORUCENE_TRENINKY" (
    p_clen_id IN NUMBER
) RETURN SYS_REFCURSOR
IS
    v_cursor SYS_REFCURSOR;
BEGIN
    OPEN v_cursor FOR
        SELECT
            tr.TRENINK_ID,
            tr.DATUM,
            tt.NAZEV AS TYP_TRENINKU,
            sd.NAZEV AS DISCIPLINA,
            o_tr.JMENO || ' ' || o_tr.PRIJMENI AS TRENER,
            t.ZKUSENOST AS ZKUSENOST_TRENERA
        FROM CLENOVE_KLUBU ck
        JOIN OSOBY o_cl ON o_cl.OSOBA_ID = ck.CLEN_KLUBU_ID
        JOIN TRENINKY tr ON tr.SPORTOVNI_DISCIPLINA_ID = o_cl.SPORTOVNI_DISCIPLINA_ID
        JOIN TYPY_TRENINKU tt ON tt.TYP_TRENINKU_ID = tr.TYP_TRENINKU_ID
        JOIN SPORTOVNI_DISCIPLINY sd ON sd.SPORTOVNI_DISCIPLINA_ID = tr.SPORTOVNI_DISCIPLINA_ID
        JOIN TRENERI t ON t.TRENER_ID = tr.TRENER_ID
        JOIN OSOBY o_tr ON o_tr.OSOBA_ID = t.TRENER_ID
        WHERE ck.CLEN_KLUBU_ID = p_clen_id
          AND tr.DATUM > SYSDATE
          AND NOT EXISTS (
              SELECT 1
              FROM TRENINKY_CLENU_KLUBU tc
              WHERE tc.TRENINK_ID = tr.TRENINK_ID
                AND tc.CLEN_KLUBU_ID = ck.CLEN_KLUBU_ID
          )
        ORDER BY tr.DATUM ASC, t.ZKUSENOST DESC;

    RETURN v_cursor;
END FN_DOPORUCENE_TRENINKY;

/
--------------------------------------------------------
--  DDL for Function FN_SOUHRN_AKTIVITY_CLENA
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE FUNCTION "ST72491"."FN_SOUHRN_AKTIVITY_CLENA" (
    p_clen_id IN NUMBER
) RETURN VARCHAR2
IS
    v_vek            NUMBER;
    v_pocet_30d      NUMBER := 0;
    v_kategorie      VARCHAR2(30);
    v_typy_treninku  VARCHAR2(500);
BEGIN
    SELECT TRUNC(MONTHS_BETWEEN(SYSDATE, o.DATUM_NAROZENI) / 12)
    INTO v_vek
    FROM CLENOVE_KLUBU ck
    JOIN OSOBY o ON o.OSOBA_ID = ck.CLEN_KLUBU_ID
    WHERE ck.CLEN_KLUBU_ID = p_clen_id;

    SELECT COUNT(*)
    INTO v_pocet_30d
    FROM TRENINKY_CLENU_KLUBU tc
    JOIN TRENINKY tr ON tr.TRENINK_ID = tc.TRENINK_ID
    WHERE tc.CLEN_KLUBU_ID = p_clen_id
      AND tr.DATUM >= SYSDATE - 30
      AND tr.DATUM <= SYSDATE;

    v_kategorie := CASE
        WHEN v_pocet_30d >= 8 THEN 'Vysoká'
        WHEN v_pocet_30d >= 3 THEN 'Střední'
        ELSE 'Nízká'
    END;

    SELECT NVL(LISTAGG(nazev, ', ') WITHIN GROUP (ORDER BY nazev), 'Žádné')
    INTO v_typy_treninku
    FROM (
        SELECT DISTINCT tt.NAZEV AS nazev
        FROM TRENINKY_CLENU_KLUBU tc
        JOIN TRENINKY tr ON tr.TRENINK_ID = tc.TRENINK_ID
        JOIN TYPY_TRENINKU tt ON tt.TYP_TRENINKU_ID = tr.TYP_TRENINKU_ID
        WHERE tc.CLEN_KLUBU_ID = p_clen_id
    );

    RETURN 'Věk: ' || v_vek || ' let | Aktivita (30 dnů): ' || v_kategorie ||
           ' (' || v_pocet_30d || ' tréninků) | Typy: ' || v_typy_treninku;
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        RETURN 'Člen nenalezen';
END FN_SOUHRN_AKTIVITY_CLENA;

/
--------------------------------------------------------
--  DDL for Function FN_USPESNOST_TYMU
--------------------------------------------------------

  CREATE OR REPLACE EDITIONABLE FUNCTION "ST72491"."FN_USPESNOST_TYMU" (
    p_tym_id IN NUMBER
) RETURN NUMBER
IS
    v_celkem NUMBER := 0;
    v_vyhry  NUMBER := 0;
BEGIN
    SELECT
        COUNT(vz.ZAPAS_ID),
        NVL(SUM(CASE WHEN UPPER(vz.KONECNY_VYSLEDEK) = 'VYHRA' THEN 1 ELSE 0 END), 0)
    INTO v_celkem, v_vyhry
    FROM ZAPASY z
    JOIN VYSLEDKY_ZAPASU vz ON vz.ZAPAS_ID = z.ZAPAS_ID
    WHERE z.TYM_ID = p_tym_id
      AND UPPER(vz.KONECNY_VYSLEDEK) <> 'ZRUSENO';

    IF v_celkem = 0 THEN
        RETURN 0;
    END IF;

    RETURN ROUND((v_vyhry / v_celkem) * 100, 2);
EXCEPTION
    WHEN NO_DATA_FOUND THEN
        RETURN 0;
END FN_USPESNOST_TYMU;

/

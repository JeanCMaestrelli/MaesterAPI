ALTER TABLE Cadastros
ADD COLUMN Respondido BOOLEAN NOT NULL DEFAULT FALSE;

UPDATE Cadastros
SET Respondido = (DataResposta IS NOT NULL);

